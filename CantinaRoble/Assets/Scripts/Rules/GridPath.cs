using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cantina.Rules
{
    /// <summary>
    /// Camino hasta un punto del salon para el movimiento por toque o clic. Rejilla de celdas de 20 px (en pixeles del canvas),
    /// A* en 8 direcciones y alisado con linea de vision. Que se pueda pisar lo decide quien llama (colisiones del salon).
    /// </summary>
    public static class GridPath
    {
        // Cola de prioridad minima (Unity no trae System.Collections.Generic.PriorityQueue)
        sealed class MinHeap
        {
            readonly List<(float key, int value)> items = new List<(float, int)>();
            public int Count => items.Count;

            public void Enqueue(int value, float key)
            {
                items.Add((key, value));
                int i = items.Count - 1;
                while (i > 0)
                {
                    int parent = (i - 1) / 2;
                    if (items[parent].key <= items[i].key) break;
                    (items[parent], items[i]) = (items[i], items[parent]);
                    i = parent;
                }
            }

            public int Dequeue()
            {
                var top = items[0].value;
                var last = items[items.Count - 1];
                items.RemoveAt(items.Count - 1);
                if (items.Count > 0)
                {
                    items[0] = last;
                    int i = 0;
                    while (true)
                    {
                        int l = 2 * i + 1, r = l + 1, m = i;
                        if (l < items.Count && items[l].key < items[m].key) m = l;
                        if (r < items.Count && items[r].key < items[m].key) m = r;
                        if (m == i) break;
                        (items[m], items[i]) = (items[i], items[m]);
                        i = m;
                    }
                }
                return top;
            }
        }

        public const float DefaultCell = 20f;

        /// <summary>
        /// Puntos a seguir desde <paramref name="start"/> hasta <paramref name="goal"/> (sin incluir el inicio).
        /// Si el destino no se puede pisar, termina en el punto pisable mas cercano. Null si no hay camino.
        /// </summary>
        public static List<Vector2> Find(Vector2 start, Vector2 goal, Func<Vector2, bool> walkable, float width, float height, float cell = DefaultCell)
        {
            int cols = Mathf.CeilToInt(width / cell), rows = Mathf.CeilToInt(height / cell), n = cols * rows;
            var cache = new sbyte[n];                                   // 0 sin calcular, 1 pisable, -1 no
            Vector2 Center(int i) => new Vector2((i % cols + 0.5f) * cell, (i / cols + 0.5f) * cell);
            bool Ok(int i)
            {
                if (i < 0 || i >= n) return false;
                if (cache[i] == 0) cache[i] = (sbyte)(walkable(Center(i)) ? 1 : -1);
                return cache[i] > 0;
            }
            int CellOf(Vector2 p) => Mathf.Clamp((int)(p.y / cell), 0, rows - 1) * cols + Mathf.Clamp((int)(p.x / cell), 0, cols - 1);
            int Nearest(Vector2 p)
            {
                int best = -1; float bestD = float.MaxValue;
                int c = CellOf(p);
                if (Ok(c)) return c;
                for (int i = 0; i < n; i++)
                {
                    float d = (Center(i) - p).sqrMagnitude;
                    if (d < bestD && Ok(i)) { bestD = d; best = i; }
                }
                return best;
            }

            int s = Nearest(start), g = Nearest(goal);
            if (s < 0 || g < 0) return null;

            // A*
            var cost = new float[n];
            var from = new int[n];
            for (int i = 0; i < n; i++) { cost[i] = float.MaxValue; from[i] = -1; }
            var open = new MinHeap();
            cost[s] = 0f;
            open.Enqueue(s, 0f);
            var done = new bool[n];
            while (open.Count > 0)
            {
                int cur = open.Dequeue();
                if (done[cur]) continue;
                done[cur] = true;
                if (cur == g) break;
                int cx = cur % cols, cy = cur / cols;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        int nx = cx + dx, ny = cy + dy;
                        if (nx < 0 || ny < 0 || nx >= cols || ny >= rows) continue;
                        int ni = ny * cols + nx;
                        if (!Ok(ni)) continue;
                        if (dx != 0 && dy != 0 && (!Ok(cy * cols + nx) || !Ok(ny * cols + cx))) continue;   // sin cortar esquinas
                        float step = dx != 0 && dy != 0 ? 1.4142f : 1f;
                        float c = cost[cur] + step;
                        if (c >= cost[ni]) continue;
                        cost[ni] = c;
                        from[ni] = cur;
                        var a = Center(ni) - Center(g);
                        open.Enqueue(ni, c + (Mathf.Abs(a.x) + Mathf.Abs(a.y)) / cell);
                    }
            }
            if (!done[g]) return null;

            var cells = new List<int>();
            for (int i = g; i >= 0; i = from[i]) cells.Add(i);
            cells.Reverse();

            var pts = new List<Vector2> { start };
            for (int i = 1; i < cells.Count; i++) pts.Add(Center(cells[i]));
            pts.Add(walkable(goal) ? goal : Center(g));

            bool Clear(Vector2 a, Vector2 b)
            {
                float len = Vector2.Distance(a, b);
                for (float t = 6f; t < len; t += 6f)
                    if (!walkable(Vector2.Lerp(a, b, t / len))) return false;
                return walkable(b);
            }

            var path = new List<Vector2>();
            int cur2 = 0;
            while (cur2 < pts.Count - 1)
            {
                int j = pts.Count - 1;
                while (j > cur2 + 1 && !Clear(pts[cur2], pts[j])) j--;
                path.Add(pts[j]);
                cur2 = j;
            }
            return path;
        }
    }
}

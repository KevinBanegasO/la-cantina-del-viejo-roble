using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Cantina.EditorTools
{
    /// <summary>
    /// Menu Cantina > Arte: elige una hoja de sprites (PNG o JPG con fondo de color liso, p. ej. magenta), quita el fondo,
    /// separa cada pieza y la guarda en Assets/Resources/Art/ con el nombre de docs/ARTE.md.
    /// Las piezas se asignan en orden de lectura (de arriba abajo y de izquierda a derecha), asi que la hoja debe
    /// tener las piezas en el mismo orden que las listas de abajo (el mismo del prompt en docs/ARTE.md).
    /// </summary>
    public static class SpriteSheetSlicer
    {
        const string OutDir = "Assets/Resources/Art";

        static readonly string[] Clients =
            { "cliente_abuela", "cliente_lenador", "cliente_bardo", "cliente_enano", "cliente_mercader", "cliente_bruja", "cliente_pirata", "jugador" };
        static readonly string[] Furniture =
            { "barra", "mesa", "silla", "taburete", "basura", "vaso_mezclador", "chimenea", "gato" };
        static readonly string[] Chairs = { "silla_espalda", "silla_lado" };
        static readonly string[] Bottles =
            { "botella_beer", "botella_liquor", "botella_soda", "botella_lemon", "botella_ice", "botella_mint", "botella_honey" };

        [MenuItem("Cantina/Arte/Recortar hoja de clientes y tabernero")]
        static void SliceClients() => Slice("clientes y tabernero", Clients);

        [MenuItem("Cantina/Arte/Recortar hoja de clientes y tabernero DE ESPALDA")]
        static void SliceClientsBack() => Slice("clientes de espalda", Clients.Select(n => n + "_espalda").ToArray());

        [MenuItem("Cantina/Arte/Recortar hoja de clientes y tabernero DE LADO (mirando a la derecha)")]
        static void SliceClientsSide() => Slice("clientes de lado", Clients.Select(n => n + "_lado").ToArray());

        [MenuItem("Cantina/Arte/Recortar hoja de mobiliario")]
        static void SliceFurniture() => Slice("mobiliario", Furniture);

        [MenuItem("Cantina/Arte/Recortar hoja de sillas (espalda y lado)")]
        static void SliceChairs() => Slice("sillas", Chairs);

        [MenuItem("Cantina/Arte/Recortar hoja de botellas")]
        static void SliceBottles() => Slice("botellas", Bottles);

        [MenuItem("Cantina/Arte/Importar fondo del salon")]
        static void ImportBackground()
        {
            string file = EditorUtility.OpenFilePanel("Fondo del salon (5:3)", "", "png,jpg,jpeg");
            if (string.IsNullOrEmpty(file)) return;
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!tex.LoadImage(File.ReadAllBytes(file))) { Debug.LogError("[Cantina] Arte: no se pudo leer " + file); return; }
            Directory.CreateDirectory(OutDir);
            File.WriteAllBytes(OutDir + "/salon_fondo.png", tex.EncodeToPNG());
            float ratio = (float)tex.width / tex.height;
            Object.DestroyImmediate(tex);
            AssetDatabase.Refresh();
            Debug.Log($"[Cantina] Arte: fondo guardado en {OutDir}/salon_fondo.png (relacion {ratio:0.00}; la ideal es 1,67)");
        }

        class Box
        {
            public int x0, y0, x1, y1, count;
            public float CenterY => (y0 + y1) / 2f;
            public int Height => y1 - y0 + 1;
        }

        static void Slice(string label, string[] names)
        {
            string file = EditorUtility.OpenFilePanel("Hoja de " + label, "", "png,jpg,jpeg");
            if (string.IsNullOrEmpty(file)) return;

            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!tex.LoadImage(File.ReadAllBytes(file))) { Debug.LogError("[Cantina] Arte: no se pudo leer " + file); return; }
            int w = tex.width, h = tex.height;
            var px = tex.GetPixels32();

            RemoveBackground(px, w, h);
            var boxes = FindPieces(px, w, h);
            if (boxes.Count == 0) { Debug.LogError("[Cantina] Arte: no se encontro ninguna pieza. ¿Tiene la hoja un fondo de color liso?"); Object.DestroyImmediate(tex); return; }

            if (boxes.Count != names.Length)
                Debug.LogWarning($"[Cantina] Arte: se esperaban {names.Length} piezas en la hoja de {label} y se encontraron {boxes.Count}. " +
                                 "Revisa que esten separadas y en el orden de docs/ARTE.md; se guardan las primeras en ese orden.");

            int n = Mathf.Min(boxes.Count, names.Length);
            var existing = names.Take(n).Where(nm => File.Exists($"{OutDir}/{nm}.png")).ToList();
            if (existing.Count > 0 && !EditorUtility.DisplayDialog("Sobrescribir arte",
                    $"Ya existen {existing.Count} archivos en {OutDir} ({string.Join(", ", existing.Take(4))}...). ¿Sobrescribirlos?", "Sobrescribir", "Cancelar"))
            {
                Object.DestroyImmediate(tex);
                return;
            }

            Directory.CreateDirectory(OutDir);
            const int pad = 4;
            var log = new List<string>();
            for (int i = 0; i < n; i++)
            {
                var b = boxes[i];
                int x0 = Mathf.Max(0, b.x0 - pad), y0 = Mathf.Max(0, b.y0 - pad);
                int x1 = Mathf.Min(w - 1, b.x1 + pad), y1 = Mathf.Min(h - 1, b.y1 + pad);
                int bw = x1 - x0 + 1, bh = y1 - y0 + 1;
                var crop = new Color32[bw * bh];
                for (int y = 0; y < bh; y++)
                    System.Array.Copy(px, (y0 + y) * w + x0, crop, y * bw, bw);
                var piece = new Texture2D(bw, bh, TextureFormat.RGBA32, false);
                piece.SetPixels32(crop);
                File.WriteAllBytes($"{OutDir}/{names[i]}.png", piece.EncodeToPNG());
                Object.DestroyImmediate(piece);
                log.Add($"{names[i]} ({bw}x{bh})");
            }
            Object.DestroyImmediate(tex);
            AssetDatabase.Refresh();
            Debug.Log($"[Cantina] Arte: hoja de {label} recortada en {n} piezas: {string.Join(", ", log)}");
        }

        /// <summary>
        /// Quita el color de fondo (la media de las 4 esquinas) con borde suave y recupera el color real de los bordes.
        /// Los pixeles pegados al fondo (2 px) se tratan con umbrales mas estrictos: el suavizado del generador mezcla el contorno
        /// oscuro con el magenta, y sin esto quedaba un halo rosa alrededor de las piezas.
        /// </summary>
        static void RemoveBackground(Color32[] px, int w, int h)
        {
            Color32 c0 = px[0], c1 = px[w - 1], c2 = px[(h - 1) * w], c3 = px[h * w - 1];
            float kr = (c0.r + c1.r + c2.r + c3.r) / 1020f;
            float kg = (c0.g + c1.g + c2.g + c3.g) / 1020f;
            float kb = (c0.b + c1.b + c2.b + c3.b) / 1020f;
            const float lo = 0.22f, hi = 0.45f;            // distancia de color: por debajo es fondo, por encima es pieza
            const float edgeLo = 0.30f, edgeHi = 0.95f;    // en el borde: una mezcla de hasta ~70 % de fondo ya cuenta como transparente en parte

            int n = px.Length;
            var dist = new float[n];
            var near = new bool[n];                        // pixel a menos de 2 px del fondo
            for (int i = 0; i < n; i++)
            {
                float dr = px[i].r / 255f - kr, dg = px[i].g / 255f - kg, db = px[i].b / 255f - kb;
                dist[i] = Mathf.Sqrt(dr * dr + dg * dg + db * db);
            }

            var bg = new bool[n];
            for (int i = 0; i < n; i++) bg[i] = dist[i] <= lo;
            var ring = (bool[])bg.Clone();
            for (int pass = 0; pass < 2; pass++)           // dilatar el fondo 2 pixeles
            {
                var next = (bool[])ring.Clone();
                for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    if (!ring[y * w + x]) continue;
                    for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx, ny = y + dy;
                        if (nx >= 0 && ny >= 0 && nx < w && ny < h) next[ny * w + nx] = true;
                    }
                }
                ring = next;
            }
            for (int i = 0; i < n; i++) near[i] = ring[i] && !bg[i];

            for (int i = 0; i < n; i++)
            {
                if (bg[i]) { px[i] = new Color32(0, 0, 0, 0); continue; }
                float r = px[i].r / 255f, g = px[i].g / 255f, b = px[i].b / 255f;
                float a = near[i]
                    ? Mathf.Clamp01((dist[i] - edgeLo) / (edgeHi - edgeLo))
                    : Mathf.Clamp01((dist[i] - lo) / (hi - lo));
                if (a <= 0.02f) { px[i] = new Color32(0, 0, 0, 0); continue; }
                if (a < 1f)                                // borde: quita el reflejo del fondo
                {
                    r = Mathf.Clamp01((r - kr * (1f - a)) / a);
                    g = Mathf.Clamp01((g - kg * (1f - a)) / a);
                    b = Mathf.Clamp01((b - kb * (1f - a)) / a);
                }
                px[i] = new Color32((byte)(r * 255f), (byte)(g * 255f), (byte)(b * 255f), (byte)(a * 255f));
            }
        }

        /// <summary>Piezas = grupos de pixeles opacos conectados; los fragmentos cercanos se funden. Orden de lectura.</summary>
        static List<Box> FindPieces(Color32[] px, int w, int h)
        {
            var seen = new bool[px.Length];
            var boxes = new List<Box>();
            var stack = new Stack<int>();
            int speck = Mathf.Max(20, w * h / 20000);

            for (int start = 0; start < px.Length; start++)
            {
                if (seen[start] || px[start].a < 40) continue;
                var box = new Box { x0 = w, y0 = h, x1 = 0, y1 = 0 };
                seen[start] = true;
                stack.Push(start);
                while (stack.Count > 0)
                {
                    int p = stack.Pop();
                    int x = p % w, y = p / w;
                    box.count++;
                    if (x < box.x0) box.x0 = x;
                    if (x > box.x1) box.x1 = x;
                    if (y < box.y0) box.y0 = y;
                    if (y > box.y1) box.y1 = y;
                    for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx, ny = y + dy;
                        if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                        int q = ny * w + nx;
                        if (seen[q] || px[q].a < 40) continue;
                        seen[q] = true;
                        stack.Push(q);
                    }
                }
                if (box.count >= speck) boxes.Add(box);
            }

            // Fundir fragmentos (un sombrero separado del cuerpo, una pluma...) cuyas cajas casi se tocan
            int gap = Mathf.Max(6, Mathf.RoundToInt(Mathf.Min(w, h) * 0.012f));
            bool merged = true;
            while (merged)
            {
                merged = false;
                for (int i = 0; i < boxes.Count && !merged; i++)
                for (int j = i + 1; j < boxes.Count && !merged; j++)
                {
                    var a = boxes[i]; var b = boxes[j];
                    if (a.x0 - gap > b.x1 || b.x0 - gap > a.x1 || a.y0 - gap > b.y1 || b.y0 - gap > a.y1) continue;
                    a.x0 = Mathf.Min(a.x0, b.x0); a.x1 = Mathf.Max(a.x1, b.x1);
                    a.y0 = Mathf.Min(a.y0, b.y0); a.y1 = Mathf.Max(a.y1, b.y1);
                    a.count += b.count;
                    boxes.RemoveAt(j);
                    merged = true;
                }
            }

            int minPixels = Mathf.Max(200, w * h / 4000);
            boxes = boxes.Where(b => b.count >= minPixels).ToList();
            if (boxes.Count == 0) return boxes;

            // Orden de lectura: la imagen tiene y=0 abajo, asi que "arriba" es la y mayor
            float rowTolerance = boxes.OrderBy(b => b.Height).ElementAt(boxes.Count / 2).Height * 0.6f;
            var byTop = boxes.OrderByDescending(b => b.CenterY).ToList();
            var ordered = new List<Box>();
            var row = new List<Box>();
            float rowY = 0f;
            foreach (var b in byTop)
            {
                if (row.Count > 0 && rowY - b.CenterY > rowTolerance)
                {
                    ordered.AddRange(row.OrderBy(r => r.x0));
                    row.Clear();
                }
                if (row.Count == 0) rowY = b.CenterY;
                row.Add(b);
            }
            ordered.AddRange(row.OrderBy(r => r.x0));
            return ordered;
        }
    }
}

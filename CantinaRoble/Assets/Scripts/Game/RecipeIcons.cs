using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Cantina.Data;

namespace Cantina.Game
{
    /// <summary>
    /// Icono de cada mezcla, dibujado por codigo (los emojis de los datos no se dibujan con la fuente de Unity):
    /// un vaso, o una jarra si lleva cerveza, con contorno de tinta, con una franja de color por ingrediente y un adorno por cada
    /// ingrediente especial (espuma, hielo, burbujas, limon, menta, miel). Dos mezclas distintas nunca se ven igual.
    /// </summary>
    public static class RecipeIcons
    {
        const int N = 128;                         // lado de la textura; el dibujo se hace en un espacio de 64 x 64
        const int Super = 3;                       // 3x3 muestras por pixel para suavizar los bordes

        static readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
        static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

        public static Texture2D GetTexture(RecipeDef r)
        {
            if (textures.TryGetValue(r.id, out var t) && t != null) return t;
            t = Build(r);
            textures[r.id] = t;
            return t;
        }

        /// <summary>Sprite de 1 x 1 unidad, listo para ponerlo en la escena y escalarlo.</summary>
        public static Sprite GetSprite(RecipeDef r)
        {
            if (sprites.TryGetValue(r.id, out var s) && s != null) return s;
            s = Sprite.Create(GetTexture(r), new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), N);
            sprites[r.id] = s;
            return s;
        }

        static Texture2D Build(RecipeDef r)
        {
            var cols = r.ingredients.Select(id => GameDatabase.GetIngredient(id)).Select(i => i != null ? i.Color : Color.gray).ToList();
            bool Has(string id) => r.ingredients.Contains(id);
            bool mug = Has("beer");

            var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "Icono_" + r.id };
            var px = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float r0 = 0, g0 = 0, b0 = 0, a0 = 0;
                    for (int sy = 0; sy < Super; sy++)
                        for (int sx = 0; sx < Super; sx++)
                        {
                            float k = 64f / N;
                            var c = Icon((x + (sx + 0.5f) / Super) * k, (y + (sy + 0.5f) / Super) * k, cols, mug, Has("lemon"), Has("mint"), Has("ice"), Has("soda"), Has("honey"));
                            r0 += c.r * c.a; g0 += c.g * c.a; b0 += c.b * c.a; a0 += c.a;
                        }
                    int n = Super * Super;
                    px[y * N + x] = a0 <= 0f ? Color.clear : new Color(r0 / a0, g0 / a0, b0 / a0, a0 / n);
                }
            tex.SetPixels(Ink(px, 4.2f));
            tex.Apply();
            return tex;
        }

        // Pone 'src' encima de 'dst' (alfa normal, sin premultiplicar)
        static Color Over(Color dst, Color src)
        {
            float a = src.a + dst.a * (1f - src.a);
            if (a <= 0f) return Color.clear;
            return new Color((src.r * src.a + dst.r * dst.a * (1f - src.a)) / a,
                             (src.g * src.a + dst.g * dst.a * (1f - src.a)) / a,
                             (src.b * src.a + dst.b * dst.a * (1f - src.a)) / a, a);
        }

        static bool InEllipse(float x, float y, float cx, float cy, float rx, float ry, float deg)
        {
            float rad = -deg * Mathf.Deg2Rad;
            float dx = x - cx, dy = y - cy;
            float u = dx * Mathf.Cos(rad) - dy * Mathf.Sin(rad);
            float v = dx * Mathf.Sin(rad) + dy * Mathf.Cos(rad);
            return (u * u) / (rx * rx) + (v * v) / (ry * ry) <= 1f;
        }

        // El vaso ocupa casi todo el icono; el contorno de tinta se anade despues, sobre el dibujo entero
        static Color Icon(float x, float y, List<Color> cols, bool mug, bool lemon, bool mint, bool ice, bool soda, bool honey)
            => Glass((x - 32f) / 0.9f + 33f, (y - 31f) / 0.9f + 32f, cols, mug, lemon, mint, ice, soda, honey);

        // Contorno grueso como el de los personajes: tinta alrededor de todo lo pintado
        static Color[] Ink(Color[] src, float radius)
        {
            var ink = new Color(0.17f, 0.08f, 0.04f);
            var dst = new Color[src.Length];
            int r = Mathf.CeilToInt(radius);
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float a = 0f;
                    for (int dy = -r; dy <= r; dy++)
                        for (int dx = -r; dx <= r; dx++)
                        {
                            int px = x + dx, py = y + dy;
                            if (px < 0 || py < 0 || px >= N || py >= N) continue;
                            float reach = Mathf.Clamp01(radius + 0.5f - Mathf.Sqrt(dx * dx + dy * dy));
                            a = Mathf.Max(a, Mathf.Min(1f, src[py * N + px].a * 1.6f) * reach);
                        }
                    dst[y * N + x] = Over(new Color(ink.r, ink.g, ink.b, a), src[y * N + x]);
                }
            return dst;
        }

        static Color Glass(float x, float y, List<Color> cols, bool mug, bool lemon, bool mint, bool ice, bool soda, bool honey)
        {
            var px = Color.clear;
            const float yb = 6f, yt = 50f;
            float cx = mug ? 29f : 32f;
            float hw = mug ? 14f : Mathf.Lerp(15f, 20f, Mathf.Clamp01((y - yb) / (yt - yb)));   // el vaso se ensancha hacia arriba
            float dx = Mathf.Abs(x - cx);
            bool inBody = y >= yb && y <= yt && dx <= hw;
            float edge = Mathf.Min(hw - dx, Mathf.Min(y - yb, yt - y));                        // distancia al borde del cristal
            bool outline = inBody && (hw - dx < 2.4f || y - yb < 2.6f);

            // Asa de la jarra
            bool handle = mug && x > cx + hw - 1f && InEllipse(x, y, cx + hw + 4f, 28f, 11f, 13f, 0f) && !InEllipse(x, y, cx + hw + 4f, 28f, 6.5f, 8.5f, 0f);

            if (inBody) px = Over(px, new Color(0.86f, 0.94f, 1f, 1f));                         // interior del cristal

            // Liquido: una franja por ingrediente, de abajo hacia arriba
            float liqBottom = yb + 2.6f, liqTop = mug ? 44f : 42f;
            bool inLiquid = inBody && !outline && y >= liqBottom && y <= liqTop;
            if (inLiquid)
            {
                float t = (y - liqBottom) / (liqTop - liqBottom);
                int idx = Mathf.Clamp((int)(t * cols.Count), 0, cols.Count - 1);
                var c = cols[idx];
                float shade = 0.82f + 0.18f * t;
                px = Over(px, new Color(c.r * shade, c.g * shade, c.b * shade, 0.96f));
                if (mug && y > liqTop - 4.5f) px = Over(px, new Color(1f, 0.97f, 0.85f, 1f));   // espuma
                if (soda)
                {
                    foreach (var b in new[] { new Vector3(26f, 17f, 2.2f), new Vector3(37f, 25f, 2f), new Vector3(30f, 33f, 1.6f), new Vector3(36f, 14f, 1.4f) })
                        if ((x - b.x) * (x - b.x) + (y - b.y) * (y - b.y) <= b.z * b.z) px = Over(px, new Color(1f, 1f, 1f, 0.7f));
                }
                if (ice)
                {
                    bool cube1 = x >= 24f && x <= 32f && y >= 28f && y <= 36f;
                    bool cube2 = x >= 34f && x <= 41f && y >= 19f && y <= 26f;
                    if (cube1 || cube2) px = Over(px, new Color(0.92f, 0.98f, 1f, 0.55f));
                }
            }

            if (outline || handle) px = Over(px, new Color(0.92f, 0.96f, 1f, 0.95f));
            if (inBody && !outline && edge > 3f && x >= cx - hw + 4f && x <= cx - hw + 6.5f && y >= 14f && y <= 40f)
                px = Over(px, new Color(1f, 1f, 1f, 0.3f));                                      // reflejo del cristal

            // Adornos en el borde
            if (lemon)
            {
                float lx = x - 47f, ly = y - 50f;
                float d = Mathf.Sqrt(lx * lx + ly * ly);
                if (d <= 8f)
                {
                    float ang = Mathf.Atan2(ly, lx);
                    bool spoke = d > 1.5f && Mathf.Abs(Mathf.Sin(ang * 3f)) < 0.13f;
                    var c = d > 6.3f || spoke ? new Color(0.98f, 0.78f, 0.08f, 1f) : new Color(1f, 0.93f, 0.5f, 1f);
                    px = Over(px, c);
                }
            }
            if (mint)
            {
                if (InEllipse(x, y, 22f, 54f, 6.5f, 3.4f, 35f) || InEllipse(x, y, 29f, 58f, 6.5f, 3.4f, -30f))
                    px = Over(px, new Color(0.2f, 0.72f, 0.32f, 1f));
            }
            if (honey)
            {
                bool blob = InEllipse(x, y, 20f, 50f, 5.5f, 3.6f, 0f);
                bool drip = x >= 18.5f && x <= 21.5f && y >= 40f && y <= 50f;
                if (blob || drip) px = Over(px, new Color(0.88f, 0.48f, 0.06f, 1f));
            }
            return px;
        }
    }
}

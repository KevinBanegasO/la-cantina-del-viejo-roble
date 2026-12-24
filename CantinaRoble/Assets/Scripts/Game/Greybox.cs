using UnityEngine;
using Cantina.Data;

namespace Cantina.Game
{
    /// <summary>
    /// Formas simples para el prototipo en grises (fase 3): rectangulos, circulos y texto sin arte.
    /// Las posiciones se pasan en unidades de mundo; usa CanvasSpace.ToWorld para convertir desde pixeles web.
    /// </summary>
    public static class Greybox
    {
        static Sprite square, disc, soft;
        static Material unlit;
        static bool unlitSearched;
        static Font font, titleFont;

        static Sprite Square()
        {
            if (square != null) return square;
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            var px = new Color32[16];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 255);
            tex.SetPixels32(px);
            tex.Apply();
            square = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f); // 1 unidad de lado
            return square;
        }

        static Sprite Disc()
        {
            if (disc != null) return disc;
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            var px = new Color32[n * n];
            float c = (n - 1) / 2f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float a = Mathf.Clamp01(c + 0.5f - d);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply();
            disc = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n); // 1 unidad de diametro
            return disc;
        }

        // Circulo con borde difuso (brillo): opaco en el centro y transparente en el borde
        static Sprite Soft()
        {
            if (soft != null) return soft;
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            float c = (n - 1) / 2f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / (n / 2f);
                    float a = Mathf.Clamp01(1f - d);
                    a *= a;
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply();
            soft = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
            return soft;
        }

        // En URP 2D el material "Sprite-Unlit" no depende de luces 2D; si no se encuentra se deja el de por defecto.
        public static Material Unlit()
        {
            if (!unlitSearched)
            {
                unlitSearched = true;
                var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                if (shader != null) unlit = new Material(shader);
            }
            return unlit;
        }

        static Font DefaultFont()
        {
            if (font == null) font = Resources.Load<Font>("Fonts/Inter-SemiBold");
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return font;
        }

        /// <summary>Letra de titulos y avisos (Bangers); la de leer es Inter.</summary>
        static Font TitleFont()
        {
            if (titleFont == null) titleFont = Resources.Load<Font>("Fonts/Bangers");
            return titleFont != null ? titleFont : DefaultFont();
        }

        public static void UseTitleFont(TextMesh tm)
        {
            tm.font = TitleFont();
            tm.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
        }

        /// <summary>Ancho y alto del texto en unidades de mundo, medidos con la fuente (el TextMesh no los da hasta dibujarse).</summary>
        public static Vector2 Measure(TextMesh tm)
        {
            var f = tm.font;
            string s = tm.text ?? "";
            f.RequestCharactersInTexture(s, tm.fontSize, FontStyle.Normal);
            float scale = tm.characterSize * 0.1f, max = 0f, w = 0f;
            int lines = 1;
            foreach (char ch in s)
            {
                if (ch == '\n') { max = Mathf.Max(max, w); w = 0f; lines++; continue; }
                if (f.GetCharacterInfo(ch, out var info, tm.fontSize, FontStyle.Normal)) w += info.advance;
            }
            return new Vector2(Mathf.Max(max, w) * scale, lines * tm.fontSize * 1.12f * tm.lineSpacing * scale);
        }

        /// <summary>Texto con contorno de tinta (copias desplazadas detras), como el trazo de los personajes. Devuelve las copias.</summary>
        public static TextMesh[] Outline(TextMesh tm, Color ink, float width)
        {
            var copies = new TextMesh[8];
            int order = tm.GetComponent<MeshRenderer>().sortingOrder;
            for (int i = 0; i < copies.Length; i++)
            {
                float a = i * Mathf.PI / 4f;
                var c = Label("Contorno", tm.transform, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * width, tm.text, ink, order - 1, tm.characterSize);
                c.font = tm.font;
                c.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
                copies[i] = c;
            }
            return copies;
        }

        static SpriteRenderer Make(string name, Transform parent, Sprite sprite, Vector2 localPos, Vector2 size, Color color, int order)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = order;
            var mat = Unlit();
            if (mat != null) sr.sharedMaterial = mat;
            return sr;
        }

        public static SpriteRenderer Rect(string name, Transform parent, Vector2 localPos, Vector2 size, Color color, int order)
            => Make(name, parent, Square(), localPos, size, color, order);

        public static SpriteRenderer Circle(string name, Transform parent, Vector2 localPos, float diameter, Color color, int order)
            => Make(name, parent, Disc(), localPos, new Vector2(diameter, diameter), color, order);

        public static SpriteRenderer Glow(string name, Transform parent, Vector2 localPos, float diameter, Color color, int order)
            => Make(name, parent, Soft(), localPos, new Vector2(diameter, diameter), color, order);

        public static TextMesh Label(string name, Transform parent, Vector2 localPos, string text, Color color, int order, float characterSize = 0.04f)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var tm = go.AddComponent<TextMesh>();
            tm.font = DefaultFont();
            tm.fontSize = 48;
            tm.characterSize = characterSize;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = color;
            tm.text = text;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = tm.font.material;
            mr.sortingOrder = order;
            return tm;
        }

        /// <summary>Texto que sube y se desvanece (equivale a addFloatingText de la web). Posicion en pixeles del canvas web.</summary>
        public static void Float(string text, Vector2 canvasPos, Color color)
        {
            Announcer.Say(text);
            var tm = Label("Flotante", null, CanvasSpace.ToWorld(canvasPos.x, canvasPos.y), text, color, 100, 0.044f);
            UseTitleFont(tm);
            // Que no se salga del salon por los lados
            float half = Measure(tm).x / 2f + 0.08f, side = CanvasSpace.Width / CanvasSpace.PixelsPerUnit / 2f;
            var p = tm.transform.position;
            p.x = half < side ? Mathf.Clamp(p.x, -side + half, side - half) : 0f;
            tm.transform.position = p;
            tm.gameObject.AddComponent<FloatingText>().Init(tm, color, Outline(tm, new Color(0.17f, 0.08f, 0.04f), 0.016f));
        }
    }

    public class FloatingText : MonoBehaviour
    {
        const float Life = 1.3f;
        TextMesh tm;
        TextMesh[] outline;
        Color color, ink;
        float t;

        public void Init(TextMesh mesh, Color c, TextMesh[] copies) { tm = mesh; color = c; outline = copies; ink = copies.Length > 0 ? copies[0].color : Color.black; }

        void Update()
        {
            t += Time.deltaTime;
            if (!GameSession.Settings.calm) transform.position += Vector3.up * (0.45f * Time.deltaTime);   // sin subir si se reduce el movimiento
            var c = color;
            c.a = Mathf.Clamp01(1f - (t / Life - 0.4f) / 0.6f);
            tm.color = c;
            var k = ink; k.a = c.a * c.a;                                  // el contorno se va antes para no ensuciar
            foreach (var o in outline) o.color = k;
            if (!GameSession.Settings.calm)
            {
                float s = t < 0.2f ? Mathf.Lerp(0.5f, 1.16f, t / 0.2f) : Mathf.Lerp(1.16f, 1f, (t - 0.2f) / 0.14f);   // entra con un bote
                transform.localScale = new Vector3(s, s, 1f);
            }
            if (t >= Life) Destroy(gameObject);
        }
    }
}

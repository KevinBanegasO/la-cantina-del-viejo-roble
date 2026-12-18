using UnityEngine;

namespace Cantina.Game
{
    /// <summary>
    /// Globo de texto del pedido de un cliente: fondo crema con borde de madera y colita hacia la cabeza, con el icono
    /// de la mezcla arriba y el texto dentro. Se ajusta solo al tamano del texto. Con alto contraste: blanco y negro.
    /// </summary>
    public class OrderBubble
    {
        const float Pad = 0.06f;            // margen interior
        const float Gap = 0.02f;            // entre el icono y el texto
        const float IconSize = 0.46f;
        const float BaseY = 0.70f;          // borde inferior del globo, sobre la barra de paciencia
        const float TailHeight = 0.10f;

        static readonly Color Cream = new Color(1f, 0.96f, 0.84f), Wood = new Color(0.36f, 0.21f, 0.09f), Ink = new Color(0.2f, 0.11f, 0.04f);

        static Sprite roundedSprite, tailSprite;

        readonly TextMesh text;
        readonly SpriteRenderer icon, outer, inner, tailOuter, tailInner;
        string measuredText;
        Vector2 textSize;

        public OrderBubble(Transform parent, TextMesh label, SpriteRenderer iconRenderer)
        {
            text = label;
            icon = iconRenderer;
            text.anchor = TextAnchor.LowerCenter;
            tailOuter = MakeTail("ColitaBorde", parent, 16);
            outer = MakeBody("GloboBorde", parent, 17);
            tailInner = MakeTail("Colita", parent, 18);
            inner = MakeBody("Globo", parent, 18);
            icon.sortingOrder = 20;
            text.GetComponent<MeshRenderer>().sortingOrder = 21;
        }

        SpriteRenderer MakeBody(string name, Transform parent, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Rounded();
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.sortingOrder = order;
            var mat = Greybox.Unlit();
            if (mat != null) sr.sharedMaterial = mat;
            return sr;
        }

        SpriteRenderer MakeTail(string name, Transform parent, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Tail();
            sr.sortingOrder = order;
            var mat = Greybox.Unlit();
            if (mat != null) sr.sharedMaterial = mat;
            return sr;
        }

        // Rectangulo redondeado de 48 x 48 con bordes de 16 px para estirarlo sin deformar las esquinas
        static Sprite Rounded()
        {
            if (roundedSprite != null) return roundedSprite;
            const int n = 48;
            const float radius = 15f;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float cx = Mathf.Clamp(x + 0.5f, radius, n - radius);
                    float cy = Mathf.Clamp(y + 0.5f, radius, n - radius);
                    float d = Mathf.Sqrt((x + 0.5f - cx) * (x + 0.5f - cx) + (y + 0.5f - cy) * (y + 0.5f - cy));
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(radius - d + 0.5f) * 255));
                }
            tex.SetPixels32(px);
            tex.Apply();
            roundedSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(16, 16, 16, 16));
            return roundedSprite;
        }

        // Triangulo hacia abajo, con el vertice en la parte baja y el pivote arriba al centro
        static Sprite Tail()
        {
            if (tailSprite != null) return tailSprite;
            const int w = 32, h = 20;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float t = (y + 0.5f) / h;                                  // 0 abajo (punta) .. 1 arriba (base)
                    float half = t * (w / 2f);
                    float a = Mathf.Clamp01(half - Mathf.Abs(x + 0.5f - w / 2f) + 0.5f);
                    px[y * w + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply();
            tailSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 1f), 100f);
            return tailSprite;
        }

        // Ancho y alto del texto en unidades de mundo, medidos con la fuente (el TextMesh no los da hasta dibujarse)
        static Vector2 Measure(TextMesh tm)
        {
            var font = tm.font;
            int size = tm.fontSize;
            string s = tm.text ?? "";
            font.RequestCharactersInTexture(s, size, FontStyle.Normal);
            float scale = tm.characterSize * 0.1f;
            float maxW = 0f, w = 0f;
            int lines = 1;
            foreach (char ch in s)
            {
                if (ch == '\n') { maxW = Mathf.Max(maxW, w); w = 0f; lines++; continue; }
                if (font.GetCharacterInfo(ch, out var info, size, FontStyle.Normal)) w += info.advance;
            }
            maxW = Mathf.Max(maxW, w);
            return new Vector2(maxW * scale, lines * size * 1.15f * scale);
        }

        /// <summary>Coloca el globo con su texto e icono; 'off' acompana al cuerpo del cliente al sentarse.</summary>
        public void Layout(Vector2 off, bool visible, bool highContrast)
        {
            bool show = visible && !string.IsNullOrEmpty(text.text);
            outer.enabled = inner.enabled = tailOuter.enabled = tailInner.enabled = icon.enabled = show;
            text.GetComponent<MeshRenderer>().enabled = show;
            if (!show) return;

            if (measuredText != text.text) { measuredText = text.text; textSize = Measure(text); }

            float w = Mathf.Max(textSize.x, IconSize) + 2f * Pad;
            float h = textSize.y + Gap + IconSize + 2f * Pad;
            float x = off.x, y = BaseY + off.y;

            var fill = highContrast ? Color.white : Cream;
            var line = highContrast ? Color.black : Wood;
            text.color = highContrast ? Color.black : Ink;
            icon.color = Color.white;

            outer.size = new Vector2(w + 0.05f, h + 0.05f);
            outer.transform.localPosition = new Vector3(x, y + h / 2f, 0f);
            outer.color = line;
            inner.size = new Vector2(w, h);
            inner.transform.localPosition = outer.transform.localPosition;
            inner.color = fill;

            tailOuter.transform.localPosition = new Vector3(x, y + 0.03f, 0f);
            tailOuter.transform.localScale = new Vector3(0.62f, 0.62f, 1f) * (TailHeight / 0.1f);
            tailOuter.color = line;
            tailInner.transform.localPosition = new Vector3(x, y + 0.035f, 0f);
            tailInner.transform.localScale = new Vector3(0.5f, 0.5f, 1f) * (TailHeight / 0.1f);
            tailInner.color = fill;

            text.transform.localPosition = new Vector3(x, y + Pad, 0f);
            icon.transform.localPosition = new Vector3(x, y + Pad + textSize.y + Gap + IconSize / 2f, 0f);
            icon.transform.localScale = new Vector3(IconSize, IconSize, 1f);
        }
    }
}

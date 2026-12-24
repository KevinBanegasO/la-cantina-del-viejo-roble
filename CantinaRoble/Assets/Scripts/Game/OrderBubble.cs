using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Cantina.Game
{
    /// <summary>
    /// Globo del pedido de un cliente: icono de la mezcla, nombre en dos lineas y barra de paciencia, en una tarjeta con el
    /// contorno grueso de los personajes. <see cref="Arrange"/> separa los globos entre si para que ninguno tape a otro;
    /// la colita sigue senalando a su cliente. Si el tabernero queda debajo, el globo se vuelve translucido.
    /// </summary>
    public class OrderBubble
    {
        const float Pad = 0.085f, Gap = 0.05f, IconSlot = 0.25f, IconSize = 0.36f, BarHeight = 0.075f, TailHeight = 0.16f;
        static readonly Color Ink = new Color(0.17f, 0.08f, 0.04f);

        readonly Transform root;
        readonly SortingGroup group;
        readonly TextMesh text;
        readonly SpriteRenderer body, tail, icon, barBack, barFill;
        string source, measured;
        Vector2 textSize, size;
        bool urgent, placed;
        Side side;
        float ratio = 1f, alpha = 1f, pop;

        /// <summary>Donde va el globo respecto a su cliente.</summary>
        public enum Side { Above, Below, Right }

        /// <summary>Punto al que senala (mundo), sitio ideal y sitio actual del centro.</summary>
        Vector2 anchor, ideal, target, center;

        public bool Visible { get; private set; }
        public Rect Bounds => new Rect(center - size / 2f, size);

        public OrderBubble(Transform parent, Sprite recipeIcon)
        {
            root = new GameObject("Globo").transform;
            root.SetParent(parent, false);
            group = root.gameObject.AddComponent<SortingGroup>();
            group.sortingOrder = 16;
            tail = Piece("Colita", "globo_cola", 0);
            body = Piece("Fondo", "globo", 1, true);
            tail.sortingOrder = 2;                                        // por encima del borde: la colita se funde con el globo
            icon = Greybox.Rect("Icono", root, Vector2.zero, new Vector2(IconSize, IconSize), Color.white, 3);
            icon.sprite = recipeIcon;
            barBack = Piece("BarraFondo", "paciencia", 3, true);
            barFill = Piece("Barra", "paciencia_relleno", 4, true);
            text = Greybox.Label("Pedido", root, Vector2.zero, "", Ink, 5, 0.0215f);
            text.lineSpacing = 0.86f;
            root.gameObject.SetActive(false);
        }

        SpriteRenderer Piece(string name, string art, int order, bool sliced = false)
        {
            var sr = Greybox.Rect(name, root, Vector2.zero, Vector2.one, Color.white, order);
            var s = sliced ? Art.Sliced(art) : Art.Get(art);
            if (s != null) sr.sprite = s;
            if (sliced) sr.drawMode = SpriteDrawMode.Sliced;
            return sr;
        }

        /// <summary>Parte el nombre en dos lineas lo mas iguales posible.</summary>
        public static string TwoLines(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length < 9) return s;
            int best = -1;
            for (int i = 0; i < s.Length; i++)
                if (s[i] == ' ' && (best < 0 || Mathf.Max(i, s.Length - i) < Mathf.Max(best, s.Length - best))) best = i;
            return best < 0 ? s : s.Substring(0, best) + "\n" + s.Substring(best + 1);
        }

        /// <summary>Contenido y sitio ideal. 'at': punto del cliente al que senala (coronilla, pies o costado, segun el lado).</summary>
        public void Set(string label, float patience, bool isUrgent, Vector2 at, Side where)
        {
            Visible = !string.IsNullOrEmpty(label);
            if (!Visible)
            {
                if (root.gameObject.activeSelf) root.gameObject.SetActive(false);
                pop = 0f;
                placed = false;
                return;
            }
            if (source != label) { source = label; text.text = label; }
            if (measured != text.text) { measured = text.text; textSize = Greybox.Measure(text); }
            ratio = patience;
            side = where;
            if (urgent != isUrgent)
            {
                urgent = isUrgent;
                var b = Art.Sliced(urgent ? "globo_urgente" : "globo"); if (b != null) body.sprite = b;
                var t = Art.Get(urgent ? "globo_cola_urgente" : "globo_cola"); if (t != null) tail.sprite = t;
                group.sortingOrder = urgent ? 18 : 16;
            }
            size = new Vector2(Pad * 2f + IconSlot + Gap + textSize.x, Pad * 2f + Mathf.Max(IconSlot, textSize.y) + 0.035f + BarHeight);
            anchor = at;
            ideal = side == Side.Right ? anchor + new Vector2(size.x / 2f + TailHeight - 0.02f, 0f)
                : anchor + new Vector2(0f, (side == Side.Below ? -1f : 1f) * (size.y / 2f + TailHeight - 0.02f));
        }

        /// <summary>
        /// Coloca todos los globos: parte del sitio ideal y separa los que se pisan (o los que tapan una cara), dentro del salon.
        /// </summary>
        public static void Arrange(List<OrderBubble> all, List<Rect> faces, Rect area, Vector2 player, float dt)
        {
            foreach (var b in all) b.target = b.ideal;
            for (int pass = 0; pass < 24; pass++)
            {
                for (int i = 0; i < all.Count; i++)
                {
                    var a = all[i];
                    for (int j = i + 1; j < all.Count; j++)
                    {
                        var push = Overlap(a.target, a.size, all[j].target, all[j].size, 0.03f);
                        a.target += push * 0.5f;
                        all[j].target -= push * 0.5f;
                    }
                    foreach (var f in faces) a.target += Overlap(a.target, a.size, f.center, f.size, 0f) * 0.22f;
                    a.target = Vector2.Lerp(a.target, a.ideal, 0.03f);
                    a.target.x = Mathf.Clamp(a.target.x, area.xMin + a.size.x / 2f, area.xMax - a.size.x / 2f);
                    a.target.y = Mathf.Clamp(a.target.y, area.yMin + a.size.y / 2f, area.yMax - a.size.y / 2f);
                }
            }
            foreach (var b in all) b.Draw(player, dt);
        }

        // Cuanto hay que mover A para que deje de pisar a B, por el lado mas corto
        static Vector2 Overlap(Vector2 a, Vector2 sa, Vector2 b, Vector2 sb, float margin)
        {
            float dx = (sa.x + sb.x) / 2f + margin - Mathf.Abs(a.x - b.x), dy = (sa.y + sb.y) / 2f + margin - Mathf.Abs(a.y - b.y);
            if (dx <= 0f || dy <= 0f) return Vector2.zero;
            return dx < dy * 1.3f ? new Vector2(a.x >= b.x ? dx : -dx, 0f) : new Vector2(0f, a.y >= b.y ? dy : -dy);
        }

        void Draw(Vector2 player, float dt)
        {
            if (!root.gameObject.activeSelf) root.gameObject.SetActive(true);      // aparece ya colocado y con su tamano
            bool calm = GameSession.Settings.calm;
            center = placed && !calm ? Vector2.Lerp(center, target, 1f - Mathf.Exp(-10f * dt)) : target;
            placed = true;
            pop = Mathf.MoveTowards(pop, 1f, dt * 4.5f);
            float s = calm ? 1f : pop < 1f ? 1f + 0.28f * Mathf.Sin(pop * Mathf.PI) * (1f - pop) - (1f - pop) * (1f - pop) * 0.8f : 1f;
            if (urgent && !calm) s *= 1f + 0.035f * Mathf.Sin(Time.time * 9f);

            var r = new Rect(center - size / 2f, size);
            bool covers = r.Contains(player) || r.Contains(player + Vector2.up * 0.25f);
            alpha = Mathf.MoveTowards(alpha, covers ? 0.45f : 1f, dt * 5f);

            root.position = new Vector3(center.x, center.y, 0f);
            root.localScale = new Vector3(s, s, 1f);
            var fade = new Color(1f, 1f, 1f, alpha);

            body.size = size / Art.SlicedScale; body.transform.localScale = Vector3.one * Art.SlicedScale; body.color = fade;
            // La colita sale del borde que mira al cliente y se desliza para seguir senalandolo
            float tx = Mathf.Clamp(anchor.x - center.x, -size.x / 2f + 0.16f, size.x / 2f - 0.16f);
            float ty = Mathf.Clamp(anchor.y - center.y, -size.y / 2f + 0.18f, size.y / 2f - 0.16f);
            tail.transform.localPosition = side == Side.Right ? new Vector3(-size.x / 2f - 0.07f, ty, 0f)
                : new Vector3(tx, (side == Side.Below ? 1f : -1f) * (size.y / 2f + 0.07f), 0f);
            tail.transform.localRotation = Quaternion.Euler(0f, 0f, side == Side.Right ? -90f : 0f);
            tail.transform.localScale = new Vector3(0.42f, side == Side.Below ? -0.42f : 0.42f, 1f);
            tail.color = fade;

            float top = size.y / 2f - Pad, row = Mathf.Max(IconSlot, textSize.y);
            icon.transform.localPosition = new Vector3(-size.x / 2f + Pad + IconSlot / 2f, top - row / 2f, 0f);
            icon.color = fade;
            text.transform.localPosition = new Vector3(size.x / 2f - Pad - textSize.x / 2f, top - row / 2f, 0f);
            text.color = new Color(Ink.r, Ink.g, Ink.b, alpha);

            const float k = 0.34f;                                                        // las barras son sprites grandes reducidos
            float w = size.x - Pad * 2f, y = -size.y / 2f + Pad + BarHeight / 2f - 0.005f;
            barBack.transform.localPosition = new Vector3(0f, y, 0f);
            barBack.transform.localScale = new Vector3(k, k, 1f);
            barBack.size = new Vector2(w, BarHeight + 0.03f) / k;
            barBack.color = fade;
            float fw = Mathf.Max(0.06f, (w - 0.05f) * ratio);
            barFill.enabled = ratio > 0.01f;
            barFill.transform.localPosition = new Vector3(-(w - 0.05f) / 2f + fw / 2f, y, 0f);
            barFill.transform.localScale = new Vector3(k, k, 1f);
            barFill.size = new Vector2(fw, BarHeight - 0.02f) / k;
            var c = ratio > 0.5f ? new Color(0.36f, 0.76f, 0.3f) : ratio > Rules.GameRules.UrgentThreshold ? new Color(0.98f, 0.74f, 0.18f) : new Color(0.9f, 0.23f, 0.16f);
            c.a = alpha;
            barFill.color = c;
        }
    }
}

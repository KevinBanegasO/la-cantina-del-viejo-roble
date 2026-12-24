using System.Collections.Generic;
using UnityEngine;

namespace Cantina.Game
{
    /// <summary>
    /// Vida del salon: faroles y velas que titilan, el fuego de la chimenea, chispas y motas de polvo en la luz.
    /// Con «reducir movimiento» las luces quedan fijas; con alto contraste no se dibuja nada de esto.
    /// </summary>
    public class Ambience : MonoBehaviour
    {
        class Light { public SpriteRenderer r; public float size, alpha, speed, seed; }
        class Flame { public Transform t; public SpriteRenderer r; public Vector3 pos; public float size, seed; public bool overlay; }
        class Mote { public Transform t; public SpriteRenderer r; public Vector2 pos; public float seed, speed; }

        readonly List<Light> lights = new List<Light>();
        readonly List<Flame> flames = new List<Flame>();
        readonly List<Mote> motes = new List<Mote>();
        readonly Dictionary<Transform, GameObject> holders = new Dictionary<Transform, GameObject>();
        Vector2 emberAt;
        float nextEmber;
        int baseOrder;

        public static Ambience Create(Transform parent, int orderOffset = 0)
        {
            var a = new GameObject("Ambiente").AddComponent<Ambience>();
            a.transform.SetParent(parent, false);
            a.baseOrder = orderOffset;
            return a;
        }

        public void AddLight(Vector2 world, float size, float alpha, int order, float speed = 1f)
        {
            var r = Greybox.Glow("Luz", transform, world, size, new Color(1f, 0.74f, 0.34f, alpha), order + baseOrder);
            lights.Add(new Light { r = r, size = size, alpha = alpha, speed = speed, seed = Random.value * 50f });
        }

        /// <summary>El fuego se anima con la llama recortada del propio dibujo, superpuesta en dos capas que se estiran a destiempo.</summary>
        public void AddFire(Vector2 baseCenter, float width, int order)
        {
            var sprite = Art.Get("llama");
            if (sprite == null) return;
            var tex = sprite.texture;
            var s = Sprite.Create(tex, sprite.rect, new Vector2(0.5f, 0.04f), 100f, 0, SpriteMeshType.FullRect);
            for (int i = 0; i < 2; i++)
            {
                var r = Greybox.Rect("Llama", transform, baseCenter, Vector2.one, i == 0 ? Color.white : new Color(1f, 0.95f, 0.7f, 0.75f), order + i + baseOrder);
                r.sprite = s;
                flames.Add(new Flame { t = r.transform, r = r, pos = baseCenter, size = width / s.bounds.size.x * (i == 0 ? 1.04f : 0.66f), seed = i * 7f, overlay = i == 1 });
            }
            emberAt = baseCenter + Vector2.up * 0.12f;
            AddLight(baseCenter + Vector2.up * 0.1f, width * 7f, 0.34f, order + 3, 1.7f);
        }

        /// <summary>Vela sobre una mesa; se apaga (se oculta) mientras hay pelea.</summary>
        public GameObject AddCandle(Vector2 world, int order)
        {
            var holder = new GameObject("Vela");
            holder.transform.SetParent(transform, false);
            holder.transform.localPosition = world;
            var body = Greybox.Rect("Cera", holder.transform, Vector2.zero, Vector2.one, Color.white, order + baseOrder);
            var art = Art.Get("vela");
            if (art != null) { body.sprite = art; body.transform.localScale = Art.Fit(art, new Vector2(0.26f, 0.26f)); }
            var glow = Greybox.Glow("LuzVela", holder.transform, new Vector2(0f, 0.08f), 1.1f, new Color(1f, 0.76f, 0.36f, 0.3f), order + 2 + baseOrder);
            lights.Add(new Light { r = glow, size = 1.1f, alpha = 0.3f, speed = 1.5f, seed = Random.value * 50f });
            var flame = Greybox.Circle("LlamaVela", holder.transform, new Vector2(0f, 0.1f), 0.05f, new Color(1f, 0.86f, 0.42f), order + 1 + baseOrder);
            flames.Add(new Flame { t = flame.transform, r = flame, pos = new Vector2(0f, 0.095f), size = 0.05f, seed = Random.value * 30f });
            return holder;
        }

        public void AddMotes(int count, int order)
        {
            for (int i = 0; i < count; i++)
            {
                var r = Greybox.Glow("Mota", transform, Vector2.zero, Random.Range(0.03f, 0.06f), new Color(1f, 0.9f, 0.6f, 0f), order + baseOrder);
                motes.Add(new Mote { t = r.transform, r = r, pos = new Vector2(Random.Range(-3.3f, 4.8f), Random.Range(-2.6f, 2.2f)), seed = Random.value * 40f, speed = Random.Range(0.04f, 0.1f) });
            }
        }

        void Update()
        {
            bool on = !GameSession.Settings.highContrast, calm = GameSession.Settings.calm;
            float t = Time.time;
            foreach (var l in lights)
            {
                if (l.r == null) continue;
                l.r.enabled = on;
                float f = calm ? 1f : 0.86f + 0.14f * Mathf.PerlinNoise(t * 3.2f * l.speed, l.seed) + 0.1f * Mathf.Sin(t * 1.7f * l.speed + l.seed);
                var c = l.r.color; c.a = l.alpha * f; l.r.color = c;
                float s = l.size * (0.96f + 0.06f * f);
                l.r.transform.localScale = new Vector3(s, s, 1f);
            }
            foreach (var f in flames)
            {
                if (f.t == null) continue;
                f.r.enabled = on && !(calm && f.overlay);
                bool candle = f.size < 0.1f;
                float n = calm ? 0f : Mathf.PerlinNoise(t * 6f, f.seed) - 0.5f, w = calm ? 0f : Mathf.Sin(t * 9f + f.seed);
                float sy = f.size * (candle ? 1.9f + 0.6f * n : 1.03f + 0.34f * n), sx = f.size * (1f - 0.2f * n);
                f.t.localScale = new Vector3(sx, sy, 1f);
                f.t.localRotation = Quaternion.Euler(0f, 0f, candle ? w * 5f : w * 3.2f + n * 8f);
                f.t.localPosition = f.pos + new Vector3(0f, candle ? sy * 0.3f : 0f, 0f);
            }
            foreach (var m in motes)
            {
                m.r.enabled = on && !calm;
                m.pos += new Vector2(Mathf.Sin(t * 0.4f + m.seed) * 0.05f, m.speed) * Time.deltaTime;
                if (m.pos.y > 2.3f) m.pos.y = -2.8f;
                m.t.localPosition = m.pos;
                m.r.color = new Color(1f, 0.9f, 0.6f, 0.34f * Mathf.Clamp01(Mathf.Sin(t * 0.7f + m.seed) * 0.5f + 0.5f));
            }
            if (on && !calm && flames.Count > 0 && (nextEmber -= Time.deltaTime) <= 0f)
            {
                nextEmber = Random.Range(0.12f, 0.4f);
                var p = Fx.Spawn("fx_chispa", (Vector2)transform.TransformPoint(emberAt) + new Vector2(Random.Range(-0.14f, 0.14f), 0f),
                    new Vector2(Random.Range(-0.08f, 0.08f), Random.Range(0.2f, 0.45f)), Random.Range(0.4f, 0.8f), Random.Range(0.025f, 0.045f), 0f, 0f, -34 + baseOrder);
                if (p != null) p.transform.SetParent(transform, true);
            }
        }
    }
}

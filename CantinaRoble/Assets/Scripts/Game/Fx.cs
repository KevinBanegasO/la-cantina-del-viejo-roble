using UnityEngine;

namespace Cantina.Game
{
    /// <summary>
    /// Efectos pequenos del salon: polvo al andar, humo de enfado, corazones, monedas, gotas al servir, la bebida que vuela hasta el cliente...
    /// Son sprites sueltos (Resources/Art/fx_*). Con «reducir movimiento» o alto contraste no salen: lo importante ya lo dicen el texto y la barra.
    /// </summary>
    public static class Fx
    {
        static bool Off => GameSession.Settings.calm || GameSession.Settings.highContrast;

        public static FxParticle Spawn(string art, Vector2 world, Vector2 velocity, float life, float size, float gravity = 0f, float spin = 0f, int order = 60, Color? tint = null)
        {
            if (Off) return null;
            var sprite = Art.Get(art);
            if (sprite == null) return null;
            var sr = Greybox.Rect("Fx_" + art, null, world, Vector2.one, tint ?? Color.white, order);
            sr.sprite = sprite;
            var p = sr.gameObject.AddComponent<FxParticle>();
            p.Init(sr, velocity, life, size / Mathf.Max(0.01f, sprite.bounds.size.x), gravity, spin);
            return p;
        }

        static float R(float a, float b) => Random.Range(a, b);

        public static void Dust(Vector2 feet) => Spawn("fx_polvo", feet + new Vector2(R(-0.05f, 0.05f), 0f), new Vector2(R(-0.12f, 0.12f), R(0.05f, 0.16f)), 0.42f, R(0.09f, 0.14f), 0f, 0f, -20);

        public static void Steam(Vector2 head)
        {
            for (int i = -1; i <= 1; i += 2) Spawn("fx_humo", head + new Vector2(0.16f * i, 0f), new Vector2(0.45f * i, R(0.25f, 0.5f)), 0.6f, 0.15f, 0f, 40f * i);
        }

        public static void Anger(Vector2 head) => Spawn("fx_enfado", head + new Vector2(0.2f, 0.02f), new Vector2(0.03f, 0.12f), 0.8f, 0.2f);

        public static void Hearts(Vector2 at, int n)
        {
            for (int i = 0; i < n; i++) Spawn("fx_corazon", at + new Vector2(R(-0.16f, 0.16f), R(-0.05f, 0.1f)), new Vector2(R(-0.18f, 0.18f), R(0.35f, 0.75f)), R(0.8f, 1.2f), R(0.11f, 0.18f), -0.1f, R(-30f, 30f));
        }

        public static void Coins(Vector2 at, int n)
        {
            for (int i = 0; i < n; i++) Spawn("fx_moneda", at, new Vector2(R(-0.9f, 0.9f), R(1.4f, 2.5f)), R(0.6f, 0.85f), 0.15f, 5.2f, R(-260f, 260f));
        }

        public static void Sparkles(Vector2 at, int n, float spread = 0.25f)
        {
            for (int i = 0; i < n; i++) Spawn("fx_estrella", at + Random.insideUnitCircle * spread, new Vector2(0f, R(0.05f, 0.3f)), R(0.35f, 0.7f), R(0.09f, 0.18f), 0f, R(-90f, 90f));
        }

        public static void Note(Vector2 at) => Spawn("fx_nota", at, new Vector2(R(-0.15f, 0.15f), R(0.3f, 0.5f)), 1.2f, 0.16f, 0f, R(-25f, 25f));

        public static void Drops(Vector2 from, Vector2 to, Color liquid)
        {
            for (int i = 0; i < 7; i++)
            {
                var p = Spawn("fx_gota", from + Random.insideUnitCircle * 0.05f, (to - from) / 0.34f + new Vector2(R(-0.2f, 0.2f), 1.1f + R(0f, 0.7f)), R(0.28f, 0.42f), R(0.06f, 0.1f), 6.4f, 0f, 60, liquid);
                if (p != null) p.delay = i * 0.035f;
            }
        }

        public static void Brawl(Vector2 at)
        {
            var p = at + Random.insideUnitCircle * new Vector2(0.45f, 0.3f);
            if (Random.value < 0.6f) Spawn("fx_humo", p, Random.insideUnitCircle * 0.5f, R(0.45f, 0.8f), R(0.28f, 0.46f), 0f, R(-60f, 60f), 15);
            else Spawn("fx_golpe", p, Vector2.zero, 0.28f, R(0.22f, 0.4f), 0f, R(-90f, 90f), 15);
        }

        public static void Ember(Vector2 at) => Spawn("fx_chispa", at + new Vector2(R(-0.14f, 0.14f), 0f), new Vector2(R(-0.08f, 0.08f), R(0.25f, 0.55f)), R(0.6f, 1.2f), R(0.02f, 0.04f), 0f, 0f, -36);

        /// <summary>Un objeto que vuela en arco de una mano a otra. Al llegar llama a done.</summary>
        public static void Fly(Sprite sprite, Vector2 from, Vector2 to, float size, System.Action done)
        {
            if (Off || sprite == null) { done?.Invoke(); return; }
            var sr = Greybox.Rect("Fx_vuelo", null, from, Vector2.one * size, Color.white, 61);
            sr.sprite = sprite;
            sr.gameObject.AddComponent<FxFlight>().Init(from, to, done);
        }
    }

    public class FxParticle : MonoBehaviour
    {
        SpriteRenderer sr; Vector2 vel; float life, t, scale, gravity, spin; Color color;
        [System.NonSerialized] public float delay;

        public void Init(SpriteRenderer r, Vector2 v, float seconds, float s, float g, float turn)
        {
            sr = r; vel = v; life = seconds; scale = s; gravity = g; spin = turn; color = r.color;
            transform.localScale = Vector3.zero;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (delay > 0f) { delay -= dt; return; }
            t += dt;
            if (t >= life) { Destroy(gameObject); return; }
            vel.y -= gravity * dt;
            transform.position += (Vector3)(vel * dt);
            transform.Rotate(0f, 0f, spin * dt);
            float k = t / life;
            float s = scale * Mathf.Min(1f, k / 0.18f) * (1f + 0.15f * k);          // aparece de golpe y crece un poco
            transform.localScale = new Vector3(s, s, 1f);
            var c = color; c.a *= Mathf.Clamp01((1f - k) / 0.35f);
            sr.color = c;
        }
    }

    public class FxFlight : MonoBehaviour
    {
        const float Seconds = 0.32f;
        Vector2 a, b; float t; System.Action done;

        public void Init(Vector2 from, Vector2 to, System.Action onDone) { a = from; b = to; done = onDone; }

        void Update()
        {
            t += Time.deltaTime / Seconds;
            float k = Mathf.Clamp01(t);
            var p = Vector2.Lerp(a, b, k);
            p.y += Mathf.Sin(k * Mathf.PI) * 0.45f;
            transform.position = p;
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(k * Mathf.PI * 2f) * 14f);
            if (t < 1f) return;
            done?.Invoke();
            Destroy(gameObject);
        }
    }
}

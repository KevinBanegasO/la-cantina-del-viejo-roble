using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Cantina.Game
{
    /// <summary>Gestos cortos que se superponen al andar o a estar quieto.</summary>
    public enum Gesture { None, Reach, Serve, Pet, Wave, Hop, Shrug }

    /// <summary>Estado de animo: cambia la postura, los ojos y el color.</summary>
    public enum Mood { Normal, Urgent, Happy, Angry }

    /// <summary>Datos de los esqueletos (Resources/Rig/esqueletos.json), generados por herramientas/arte/cortar.py.</summary>
    public static class RigLibrary
    {
        [Serializable] class File { public Character[] personajes; }
        [Serializable] public class Character { public string id; public View[] vistas; }
        [Serializable] public class View { public string v; public float w, h; public Piece[] piezas; }
        /// <summary>x, y, w, h: recorte en el atlas (origen abajo). ox, oy: sitio en el dibujo. px, py: articulacion (Y hacia abajo).</summary>
        [Serializable] public class Piece { public string n; public float x, y, w, h, ox, oy, px, py; }

        static Dictionary<string, Character> all;
        static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

        public static Character Get(string id)
        {
            if (all == null)
            {
                all = new Dictionary<string, Character>();
                var json = Resources.Load<TextAsset>("Rig/esqueletos");
                if (json != null) foreach (var c in JsonUtility.FromJson<File>(json.text).personajes) all[c.id] = c;
            }
            return all.TryGetValue(id, out var found) ? found : null;
        }

        public static Sprite GetSprite(Character c, View v, Piece p, float unitsPerPixel)
        {
            string key = c.id + v.v + p.n;
            if (sprites.TryGetValue(key, out var s) && s != null) return s;
            var tex = Resources.Load<Texture2D>("Rig/" + c.id);
            if (tex == null) return null;
            var pivot = new Vector2((p.px - p.ox) / p.w, 1f - (p.py - p.oy) / p.h);
            s = Sprite.Create(tex, new Rect(p.x, p.y, p.w, p.h), pivot, 1f / unitsPerPixel, 0, SpriteMeshType.FullRect);
            s.name = key;
            sprites[key] = s;
            return s;
        }
    }

    /// <summary>
    /// Personaje articulado: cabeza, brazos, torso, piernas y accesorios sueltos (plumas, panuelos, laud) movidos por codigo.
    /// Anda, respira, parpadea, se sienta, se impacienta, celebra y hace gestos. Cada personaje tiene su propio aire (<see cref="Style"/>).
    ///
    /// Tres vistas: frente, espalda y perfil (el perfil mira a la derecha y se refleja solo).
    /// Con alto contraste se ve solo la forma plana. Con «reducir movimiento» queda quieto: solo cambia de vista y parpadea.
    /// </summary>
    public class CharacterRig
    {
        /// <summary>Unidades de mundo por pixel del dibujo: la misma para todos, asi conservan su tamano relativo.</summary>
        public const float Unit = 0.00245f;
        const float FeetY = -0.42f;          // los pies respecto al centro del personaje
        const float RefSpeed = 235f;         // velocidad del tabernero (px/s)
        const float MoveThreshold = 25f;

        enum Face { Front, Back, Side }

        class Part
        {
            public Transform t;
            public SpriteRenderer r;
            public Vector3 rest;
            public float rot, x, y, sx, sy;      // rot en grados en sentido horario; x, y en pixeles del dibujo (Y hacia abajo)
            public void Reset() { rot = x = y = 0f; sx = sy = 1f; }
            public void Apply()
            {
                t.localPosition = rest + new Vector3(x * Unit, -y * Unit, 0f);
                t.localRotation = Quaternion.Euler(0f, 0f, -rot);
                t.localScale = new Vector3(sx, sy, 1f);
            }
        }

        class ViewRig
        {
            public GameObject go;
            public readonly Dictionary<string, Part> parts = new Dictionary<string, Part>();
            public Part this[string n] => parts.TryGetValue(n, out var p) ? p : Nothing;
        }
        static readonly Part Nothing = new Part();      // las piezas que un personaje no tiene se animan en el vacio

        /// <summary>Muelle amortiguado: da el retraso y el rebote de cabeza, plumas y panuelos.</summary>
        struct Spring
        {
            public float x, v;
            public float Step(float target, float stiffness, float damping, float dt)
            {
                v += ((target - x) * stiffness - v * damping) * dt;
                x += v * dt;
                return x;
            }
        }

        /// <summary>El aire de cada personaje al moverse.</summary>
        public class Style
        {
            public float cadence = 1f, bob = 11f, sway = 4f, step = 1f, arms = 1f, lean = 4f, idle = 1f;
            public float carry = 180f;       // lo maximo que levanta el brazo con el que lleva algo
        }

        static Style StyleFor(string id)
        {
            switch (id)
            {
                case "jugador": return new Style { bob = 11f, sway = 4f, arms = 0.55f, lean = 5f, carry = 34f };
                case "cliente_abuela": return new Style { cadence = 1.25f, bob = 6f, sway = 5f, step = 0.6f, arms = 0.7f, lean = 7f, idle = 0.8f };   // pasitos cortos, encorvada
                case "cliente_lenador": return new Style { cadence = 0.88f, bob = 13f, sway = 6f, step = 1.15f, arms = 1.2f, lean = 3f };              // zancada pesada
                case "cliente_bardo": return new Style { cadence = 1.1f, bob = 19f, sway = 4f, arms = 1.2f, lean = 1f, idle = 1.5f };                   // va dando saltitos
                case "cliente_enano": return new Style { cadence = 1.08f, bob = 11f, sway = 8.5f, step = 0.95f, arms = 1.15f, lean = 2f };             // pisa fuerte y se balancea
                case "cliente_mercader": return new Style { cadence = 0.9f, bob = 8f, sway = 4f, step = 0.9f, arms = 0.45f, lean = -4f, idle = 0.8f, carry = 38f };   // sacando pecho
                case "cliente_bruja": return new Style { cadence = 0.7f, bob = 12f, sway = 2.5f, step = 0.4f, arms = 0.9f, lean = 6f, idle = 1.3f };   // casi flota
                case "cliente_pirata": return new Style { cadence = 0.92f, bob = 10f, sway = 10f, arms = 1.25f, lean = 0f, idle = 1.3f };              // como en cubierta
                default: return new Style();
            }
        }

        readonly Transform root;             // hijo del personaje, en los pies
        readonly SortingGroup group;
        readonly SpriteRenderer plain;       // forma plana (alto contraste)
        readonly SpriteRenderer shadow;
        readonly Dictionary<Face, ViewRig> views = new Dictionary<Face, ViewRig>();
        readonly Style style;
        readonly bool isCat;
        readonly float seed, height, shadowWidth;

        // Movimiento
        Vector2 last, vel, prevVel;
        bool hasLast;
        float phase, move, idleTime, time;
        Face face = Face.Front;
        bool facingLeft;
        // Descanso (sentado)
        Face restFace = Face.Front;
        bool restLeft, seated, restBehind;
        Vector2 restOffset, offset;
        // Mirar hacia algo un momento (coger una botella, servir)
        Face lookFace; bool lookLeft; float lookTime;
        // Muelles
        Spring tilt, headLag, feather, tail, squash, glance;
        float glanceTarget, nextGlance;
        // Ojos y gestos
        float blink, nextBlink, turn = 1f, hop, hopLength = 0.34f, hopHeight = 26f;
        Gesture gesture; float gestureT, gestureLength;
        Mood mood; float urgency, moodBlend;
        SpriteRenderer drink;
        int order;

        public float Scale { get; private set; } = 1f;
        /// <summary>Altura de la coronilla respecto al centro del personaje (unidades de mundo).</summary>
        public float Top => FeetY + height * Unit * Scale;
        /// <summary>Desplazamiento del cuerpo al sentarse, para que el globo lo acompane.</summary>
        public Vector2 Offset => HighContrast ? Vector2.zero : offset;
        public bool Valid => views.Count > 0;
        static bool Calm => GameSession.Settings.calm;
        static bool HighContrast => GameSession.Settings.highContrast;

        /// <param name="plainBody">Forma plana que se muestra con alto contraste (puede ser null).</param>
        public CharacterRig(Transform parent, string id, SpriteRenderer plainBody, int sortingOrder, float scale = 1f, float shadowSize = 0.56f)
        {
            Scale = scale;
            plain = plainBody;
            order = sortingOrder;
            style = StyleFor(id);
            isCat = id == "gato";
            seed = Random.value * 20f;
            time = seed;
            nextBlink = Random.Range(0.4f, 3f);
            nextGlance = Random.Range(1f, 4f);
            shadowWidth = shadowSize * scale;

            shadow = Greybox.Circle("Sombra", parent, new Vector2(0f, FeetY * 1f + 0.02f), 1f, new Color(0.1f, 0.04f, 0.07f, 0.34f), -42);

            root = new GameObject("Figura").transform;
            root.SetParent(parent, false);
            root.localPosition = new Vector3(0f, FeetY, 0f);
            group = root.gameObject.AddComponent<SortingGroup>();
            group.sortingOrder = sortingOrder;

            var data = RigLibrary.Get(id);
            height = 330f;
            if (data == null) return;
            foreach (var v in data.vistas)
            {
                var f = v.v == "l" ? Face.Side : v.v == "e" ? Face.Back : Face.Front;
                views[f] = Build(data, v);
                if (f == Face.Front) height = v.h;
            }
            ShowView();
            Place();
        }

        string ParentOf(string n)
        {
            switch (n)
            {
                case "parpadeo": case "feliz": case "pluma": return "head";
                case "cola": return isCat ? "body" : "head";
                case "body": case "legL": case "legR": case "legN": case "legF": return null;
                default: return "body";
            }
        }

        ViewRig Build(RigLibrary.Character c, RigLibrary.View v)
        {
            var rig = new ViewRig { go = new GameObject("Vista_" + v.v) };
            rig.go.transform.SetParent(root, false);
            var joints = new Dictionary<string, Vector2>();
            foreach (var p in v.piezas) joints[p.n] = new Vector2(p.px, p.py);
            for (int i = 0; i < v.piezas.Length; i++)
            {
                var p = v.piezas[i];
                var go = new GameObject(p.n);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = RigLibrary.GetSprite(c, v, p, Unit);
                sr.sortingOrder = i;
                var mat = Greybox.Unlit();
                if (mat != null) sr.sharedMaterial = mat;
                rig.parts[p.n] = new Part { t = go.transform, r = sr };
            }
            foreach (var p in v.piezas)      // con todas creadas, cada una cuelga de su articulacion
            {
                var part = rig.parts[p.n];
                string parent = ParentOf(p.n);
                if (parent != null && !rig.parts.ContainsKey(parent)) parent = null;
                part.t.SetParent(parent != null ? rig.parts[parent].t : rig.go.transform, false);
                var from = parent != null ? joints[parent] : new Vector2(v.w / 2f, v.h);
                part.rest = new Vector3((p.px - from.x) * Unit, (from.y - p.py) * Unit, 0f);
                part.Reset();
                part.Apply();
            }
            return rig;
        }

        // ---------------------------------------------------------------- ordenes

        /// <summary>
        /// Hacia donde mira al sentarse, en pixeles del canvas (Y hacia abajo): en una silla, hacia la mesa; en un taburete, hacia la barra.
        /// Con push el cuerpo se separa de la mesa, y el que queda arriba se dibuja detras del tablero.
        /// </summary>
        public void Sit(Vector2 lookDirection, float push)
        {
            seated = true;
            float ax = Mathf.Abs(lookDirection.x), ay = Mathf.Abs(lookDirection.y);
            if (ax > ay * 1.2f) { restFace = Face.Side; restLeft = lookDirection.x < 0f; }
            else restFace = lookDirection.y < 0f ? Face.Back : Face.Front;
            restOffset = restFace == Face.Front ? new Vector2(0f, push) : restFace == Face.Back ? new Vector2(0f, -push) : new Vector2(restLeft ? push : -push, 0f);
            restOffset.y += 0.05f;
            restBehind = push > 0f && restFace == Face.Front;
            Hop(0.36f, 30f);
        }

        public void StandUp() { if (!seated) return; seated = false; restFace = Face.Front; Hop(0.3f, 22f); }

        public void Hop(float seconds = 0.34f, float pixels = 26f) { hop = seconds; hopLength = seconds; hopHeight = pixels; }

        public void Play(Gesture g, float seconds = 0.5f) { gesture = g; gestureT = 0f; gestureLength = seconds; }

        /// <summary>Gira hacia algo durante un momento (direccion en pixeles del canvas).</summary>
        public void LookAt(Vector2 direction, float seconds)
        {
            if (direction.sqrMagnitude < 1f) return;
            if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y) * 0.8f) { lookFace = Face.Side; lookLeft = direction.x < 0f; }
            else lookFace = direction.y < 0f ? Face.Back : Face.Front;
            lookTime = seconds;
        }

        public void SetMood(Mood m, float level = 1f) { mood = m; urgency = Mathf.Clamp01(level); }

        /// <summary>Bebida en la mano (null para soltarla).</summary>
        public void Hold(Sprite s)
        {
            if (drink == null)
            {
                if (s == null) return;
                drink = Greybox.Rect("Bebida", root, Vector2.zero, Vector2.one, Color.white, 60);
            }
            drink.sprite = s;
            drink.gameObject.SetActive(s != null);
        }

        // ---------------------------------------------------------------- fotograma

        /// <summary>Una vez por fotograma mientras se juega. pos: pixeles del canvas (Y hacia abajo).</summary>
        public void Tick(Vector2 pos, float dt)
        {
            if (dt <= 0f) return;
            time += dt;
            if (!hasLast) { last = pos; hasLast = true; }
            var raw = (pos - last) / dt;
            last = pos;
            prevVel = vel;
            vel = Vector2.Lerp(vel, raw, 1f - Mathf.Exp(-14f * dt));
            float speed = vel.magnitude;
            bool moving = speed > MoveThreshold;
            move = Mathf.MoveTowards(move, moving ? 1f : 0f, dt * 7f);
            idleTime = moving ? 0f : idleTime + dt;
            if (moving) phase += dt * (5f + 7.5f * speed / RefSpeed) * style.cadence;
            else if (move <= 0f) phase = 0f;

            UpdateFace(moving);
            offset = Vector2.MoveTowards(offset, seated && idleTime > 0.02f ? restOffset : Vector2.zero, dt * 0.9f);
            hop = Mathf.Max(0f, hop - dt);
            if (hop <= 0f && hopLength > 0f) { squash.v -= hopLength > 0.05f ? 1.9f : 0f; hopLength = 0f; }     // aterriza y se aplasta un poco
            if (gesture != Gesture.None && (gestureT += dt) >= gestureLength) gesture = Gesture.None;
            moodBlend = Mathf.MoveTowards(moodBlend, mood == Mood.Normal ? 0f : 1f, dt * 5f);
            turn = Mathf.MoveTowards(turn, 1f, dt * 7f);
            UpdateEyes(dt);
            Pose(dt);
            Place();
        }

        void UpdateFace(bool moving)
        {
            Face want = face; bool left = facingLeft;
            if (lookTime > 0f) { lookTime -= Time.deltaTime; want = lookFace; left = lookFace == Face.Side && lookLeft; }
            else if (moving)
            {
                float ax = Mathf.Abs(vel.x), ay = Mathf.Abs(vel.y);
                if (ax > ay * 1.25f) { want = Face.Side; left = vel.x < 0f; }
                else if (ay > ax * 1.25f) want = vel.y < 0f ? Face.Back : Face.Front;
            }
            else if (seated || idleTime > 0.35f) { want = restFace; left = restLeft; }
            if (!views.ContainsKey(want)) want = Face.Front;
            if (want != Face.Side) left = false;
            if (want == face && left == facingLeft) return;
            face = want;
            facingLeft = left;
            turn = 0f;
            ShowView();
        }

        void ShowView() { foreach (var v in views) v.Value.go.SetActive(v.Key == face); }

        void UpdateEyes(float dt)
        {
            nextBlink -= dt;
            if (nextBlink <= 0f) { blink = 0.12f; nextBlink = Random.value < 0.18f ? 0.24f : Random.Range(1.6f, 4.8f); }   // a veces parpadea dos veces
            blink = Mathf.Max(0f, blink - dt);
            nextGlance -= dt;
            if (nextGlance <= 0f)                                                                                          // cada tanto mira a otro lado
            {
                glanceTarget = Mathf.Abs(glanceTarget) > 0.1f ? 0f : Random.Range(-1f, 1f);
                nextGlance = Random.Range(0.8f, 3.4f);
            }
        }

        static float Bell(float t) => Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);
        /// <summary>Sube rapido, se mantiene y baja: para brazos que se extienden.</summary>
        static float Hold01(float t) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.28f)) * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - t) / 0.32f));

        void Pose(float dt)
        {
            if (!views.TryGetValue(face, out var v)) return;
            foreach (var p in v.parts.Values) p.Reset();
            Part body = v["body"], head = v["head"];
            bool happy = mood == Mood.Happy;
            Show(v, "feliz", happy);
            Show(v, "parpadeo", !happy && blink > 0f);

            if (!Calm)
            {
                if (isCat) PoseCat(v, dt);
                else
                {
                    float sign = facingLeft ? -1f : 1f;
                    // Al arrancar y al frenar el cuerpo se queda atras y rebota
                    tilt.v += -(vel.x - prevVel.x) / RefSpeed * 95f;
                    tilt.Step(0f, 120f, 13f, dt);
                    Idle(v, 1f - move);
                    if (face == Face.Side) WalkSide(v, move); else WalkFront(v, move);
                    if (seated && move < 0.5f) Seated(v);
                    Moods(v);
                    Gestures(v);
                    if (style.carry < 90f && v["arm"].rot < -style.carry) v["arm"].rot = -style.carry;      // con la jarra o la bolsa no levanta mas el brazo
                    body.rot += tilt.x * sign * 0.7f;
                    headLag.Step(-(body.rot) * 0.55f, 90f, 11f, dt);
                    head.rot += headLag.x;

                    glance.Step(glanceTarget * (1f - move), 60f, 12f, dt);
                    head.rot += glance.x * (face == Face.Side ? 5f : 6f);
                    head.x += glance.x * (face == Face.Side ? 1.5f : 4f);

                    // Pluma, panuelo y colgantes van con retraso
                    float air = Mathf.Sin(phase * 2f - 1.1f) * 7f * move + Mathf.Sin(time * 1.9f + seed) * 2.6f;
                    feather.Step(-(body.rot + head.rot) * 0.9f + air, 85f, 6.5f, dt);
                    tail.Step(-(body.rot + head.rot) * 1.3f + air * 1.4f, 70f, 5.5f, dt);
                    v["pluma"].rot += feather.x;
                    v["cola"].rot += tail.x * 0.8f;
                    v["pocion"].rot += -body.rot + tail.x * 1.1f;
                    v["laud"].rot += feather.x * 0.22f;
                }

                // Salto: sube en parabola y estira; al caer, el muelle aplasta
                squash.Step(0f, 260f, 15f, dt);
                float lift = hop > 0f ? Bell(1f - hop / Mathf.Max(0.01f, hopLength)) : 0f;
                float s = Mathf.Clamp(squash.x + lift * 0.05f, -0.22f, 0.22f);
                root.localPosition = new Vector3(offset.x, FeetY + offset.y + lift * hopHeight * Unit * Scale, 0f);
                float narrow = 1f - 0.45f * Mathf.Sin(turn * Mathf.PI);                                     // al girar se estrecha un instante
                root.localScale = new Vector3((facingLeft ? -1f : 1f) * Scale * narrow * (1f - s * 0.8f), Scale * (1f + s), 1f);
                float sw = shadowWidth * (1f - 0.28f * lift);
                shadow.transform.localScale = new Vector3(sw, sw * 0.3f, 1f);
            }
            else
            {
                root.localPosition = new Vector3(offset.x, FeetY + offset.y, 0f);
                root.localScale = new Vector3((facingLeft ? -1f : 1f) * Scale, Scale, 1f);
                shadow.transform.localScale = new Vector3(shadowWidth, shadowWidth * 0.3f, 1f);
            }

            foreach (var p in v.parts.Values) p.Apply();
            Tint(v);
            PlaceDrink(v);
        }

        static void Show(ViewRig v, string n, bool on) { var p = v[n]; if (p.t != null && p.t.gameObject.activeSelf != on) p.t.gameObject.SetActive(on); }

        // Respira, reparte el peso y mueve un poco los brazos
        void Idle(ViewRig v, float k)
        {
            if (k <= 0f) return;
            float i = style.idle * k;
            float breath = Mathf.Sin(time * 2.2f + seed);
            v["body"].sy += 0.02f * breath * k;
            v["body"].sx -= 0.009f * breath * k;
            v["body"].rot += Mathf.Sin(time * 0.83f + seed * 2f) * 1.3f * i;
            v["head"].y -= 1.8f * Mathf.Sin(time * 2.2f + seed - 0.5f) * k;
            float arm = (2.5f + 2.2f * Mathf.Sin(time * 2.2f + seed - 0.9f)) * i;
            v["armL"].rot += arm; v["armR"].rot -= arm;
            v["arm"].rot += (Mathf.Sin(time * 1.6f + seed) * 3f) * i * Mathf.Min(1f, style.arms * 1.4f);
        }

        // De frente y de espalda: los pies suben por turnos y el cuerpo se balancea sobre el que apoya
        void WalkFront(ViewRig v, float k)
        {
            if (k <= 0f) return;
            float s = Mathf.Sin(phase), up = Mathf.Max(0f, s), down = Mathf.Max(0f, -s);
            v["legL"].y -= 21f * up * style.step * k; v["legL"].sy -= 0.12f * up * k; v["legL"].rot += 5f * up * k;
            v["legR"].y -= 21f * down * style.step * k; v["legR"].sy -= 0.12f * down * k; v["legR"].rot -= 5f * down * k;
            var body = v["body"];
            body.y -= Mathf.Abs(s) * style.bob * k;
            body.rot += s * style.sway * 0.75f * k;
            body.x += s * style.sway * 0.7f * k;
            v["head"].y += Mathf.Cos(phase * 2f) * 2.4f * k;
            v["armL"].rot += (6f + 15f * s) * style.arms * k; v["armL"].y -= 5f * s * style.arms * k;
            v["armR"].rot -= (6f - 15f * s) * style.arms * k; v["armR"].y += 5f * s * style.arms * k;
        }

        // De perfil: zancada con las piernas y los brazos al reves
        void WalkSide(ViewRig v, float k)
        {
            if (k <= 0f) return;
            float s = Mathf.Sin(phase), c = Mathf.Cos(phase);
            v["legN"].rot -= 33f * s * style.step * k; v["legN"].y -= 13f * Mathf.Max(0f, c) * style.step * k; v["legN"].x += 6f * s * style.step * k;
            v["legF"].rot += 33f * s * style.step * k; v["legF"].y -= 13f * Mathf.Max(0f, -c) * style.step * k; v["legF"].x -= 6f * s * style.step * k;
            var body = v["body"];
            body.y -= Mathf.Abs(c) * style.bob * k;
            body.rot += (style.lean + Mathf.Sin(phase * 2f) * 0.9f + s * style.sway * 0.22f) * k;
            v["head"].rot -= Mathf.Sin(phase * 2f - 0.7f) * 1.8f * k;
            v["arm"].rot += 30f * s * style.arms * k * (style.carry < 90f ? 0.4f : 1f);
        }

        void Seated(ViewRig v)
        {
            float k = 1f - move * 2f, swing = Mathf.Sin(time * 2.6f + seed) * 6f;
            v["legN"].rot -= (46f + swing) * k; v["legN"].x += 8f * k; v["legN"].y -= 5f * k;       // las piernas cuelgan hacia la mesa
            v["legF"].rot -= (34f - swing) * k; v["legF"].x += 10f * k; v["legF"].y -= 6f * k;
            v["legL"].y -= 6f * k; v["legR"].y -= 6f * k;
            if (face == Face.Side) v["arm"].rot -= 16f * k;                                          // apoya la mano en la mesa
        }

        void Moods(ViewRig v)
        {
            float k = moodBlend;
            if (k <= 0f || mood == Mood.Normal) return;
            Part body = v["body"], head = v["head"];
            if (mood == Mood.Urgent)
            {
                float u = k * (0.45f + 0.55f * urgency), beat = Mathf.Sin(time * 11f);
                body.x += Mathf.Sin(time * 37f) * 2.2f * urgency * k;
                body.rot += Mathf.Sin(time * 5.5f) * 2.6f * u;
                head.rot += Mathf.Sin(time * 9f) * 4.5f * u;                 // dice que no con la cabeza
                Raise(v, 34f * u + beat * 15f * u, 34f * u - beat * 15f * u);
                v["arm"].rot -= (30f + beat * 20f) * u;
                v["legN"].rot -= Mathf.Max(0f, beat) * 13f * u;              // y da golpecitos con el pie
            }
            else if (mood == Mood.Happy)
            {
                float beat = Mathf.Sin(time * 10f);
                Raise(v, (92f + beat * 13f) * k, (92f - beat * 13f) * k);
                v["arm"].rot -= (104f + beat * 12f) * k;
                body.rot += Mathf.Sin(time * 5f) * 4f * k * (1f - move);
                head.rot += Mathf.Sin(time * 5f - 0.8f) * 5f * k;
            }
            else
            {
                float beat = Mathf.Sin(time * 15f);
                Raise(v, (64f + beat * 26f) * k, (64f - beat * 26f) * k);
                v["arm"].rot -= (72f + beat * 30f) * k;
                body.rot += (face == Face.Side ? 7f : 0f) * k;
                body.y -= Mathf.Abs(Mathf.Sin(phase)) * 7f * move * k;       // se va pisando fuerte
                head.rot += Mathf.Sin(time * 13f) * 5f * k;
            }
        }

        // Levanta los brazos hacia fuera; el que lleva algo solo hasta donde no lo derrama
        void Raise(ViewRig v, float left, float right)
        {
            bool back = face == Face.Back;
            if (back) { left = Mathf.Min(left, 62f); right = Mathf.Min(right, 62f); }
            bool carries = style.carry < 90f;
            if (carries) { if (back) right = Mathf.Min(right, style.carry); else left = Mathf.Min(left, style.carry); }
            v["armL"].rot += left; v["armR"].rot -= right;
        }

        void Gestures(ViewRig v)
        {
            if (gesture == Gesture.None) return;
            float t = gestureT / Mathf.Max(0.01f, gestureLength), k = Hold01(t), bell = Bell(t);
            Part body = v["body"], head = v["head"], arm = v["arm"];
            switch (gesture)
            {
                case Gesture.Reach:          // acerca la jarra a la botella
                    arm.rot -= 24f * k + Mathf.Sin(time * 26f) * 2f * k; arm.x += 9f * k; arm.y -= 14f * k;
                    body.rot += 5f * k; body.x += 5f * k; head.rot -= 6f * k;
                    Raise(v, 24f * k, 40f * k);
                    break;
                case Gesture.Serve:          // tiende la bebida
                    arm.rot -= 30f * k; arm.x += 14f * k; arm.y -= 10f * k;
                    body.rot += 9f * k; body.sy -= 0.03f * k; head.rot += 5f * bell;
                    Raise(v, 30f * k, 66f * k);
                    break;
                case Gesture.Pet:            // se agacha a acariciar
                    body.sy -= 0.13f * k; body.sx += 0.05f * k; body.rot += 9f * k;
                    arm.rot -= (30f + Mathf.Sin(time * 14f) * 9f) * k; head.rot += 6f * k;
                    Raise(v, 10f * k, (30f + Mathf.Sin(time * 14f) * 14f) * k);
                    break;
                case Gesture.Wave:
                    Raise(v, 0f, (104f + Mathf.Sin(time * 15f) * 20f) * k);
                    arm.rot -= (96f + Mathf.Sin(time * 15f) * 18f) * k; head.rot += 6f * k;
                    break;
                case Gesture.Hop: body.rot += Mathf.Sin(t * Mathf.PI * 2f) * 5f; Raise(v, 30f * bell, 30f * bell); break;
                case Gesture.Shrug: Raise(v, 36f * k, 36f * k); body.sy += 0.03f * k; head.y -= 5f * k; head.rot += 8f * k; break;
            }
        }

        // El gato: respira, menea la cola, mueve la cabeza y salta de gusto cuando lo acarician
        void PoseCat(ViewRig v, float dt)
        {
            float breath = Mathf.Sin(time * 1.8f + seed);
            v["body"].sy += 0.022f * breath; v["body"].sx -= 0.01f * breath;
            glance.Step(glanceTarget, 40f, 9f, dt);
            v["head"].rot += glance.x * 7f + Mathf.Sin(time * 0.9f) * 1.6f; v["head"].x += glance.x * 4f; v["head"].y -= 2.5f * breath;
            float wag = mood == Mood.Happy ? Mathf.Sin(time * 9f) * 7f : Mathf.Sin(time * 1.7f) * 4.5f + Mathf.Sin(time * 4.1f) * 1.6f;
            v["cola"].rot += -3.5f + wag;
            if (mood == Mood.Happy) { v["head"].rot += Mathf.Sin(time * 7f) * 5f; v["body"].sy += 0.03f * Mathf.Sin(time * 14f); }
        }

        void Tint(ViewRig v)
        {
            var c = Color.white;
            if (!isCat && moodBlend > 0f && (mood == Mood.Urgent || mood == Mood.Angry))
            {
                float level = mood == Mood.Angry ? 0.8f : urgency * (Calm ? 0.7f : 0.55f + 0.45f * Mathf.Sin(time * 8f));
                c = Color.Lerp(Color.white, new Color(1f, 0.62f, 0.55f), Mathf.Clamp01(level) * moodBlend);       // se pone rojo
            }
            foreach (var p in v.parts.Values) if (p.r.color != c) p.r.color = c;
        }

        void PlaceDrink(ViewRig v)
        {
            if (drink == null || !drink.gameObject.activeSelf) return;
            var arm = face == Face.Side ? v["arm"] : v["armR"];
            if (arm.t == null) return;
            var b = arm.r.sprite.bounds;                                                     // la mano esta en el extremo inferior del brazo
            var hand = arm.t.TransformPoint(new Vector3(b.center.x, b.min.y + 0.05f, 0f));
            drink.transform.position = hand + new Vector3(0f, 0.05f * Scale, 0f);
            drink.transform.rotation = Quaternion.identity;
            drink.transform.localScale = new Vector3(0.3f, 0.3f, 1f);
        }

        // Con alto contraste se ve la forma plana en vez del dibujo; la sombra sigue al cuerpo
        void Place()
        {
            bool high = HighContrast && plain != null;         // sin forma plana (menu) se queda el dibujo
            if (root.gameObject.activeSelf == high) root.gameObject.SetActive(!high);
            if (plain != null)
            {
                if (plain.enabled != high) plain.enabled = high;
            }
            shadow.transform.localPosition = new Vector3(offset.x, FeetY + 0.02f + Mathf.Min(0f, offset.y), 0f);
        }

        /// <summary>Orden de dibujo segun la posicion. Con behind queda detras de las mesas.</summary>
        public void SetDepth(float canvasY, bool behind)
        {
            int o = behind || (seated && restBehind && idleTime > 0.02f) ? -39 : Mathf.Clamp(Mathf.RoundToInt(canvasY / 46f), 0, 13);
            if (o == order) return;
            order = o;
            group.sortingOrder = o;
            if (plain != null) plain.sortingOrder = o;
        }

        /// <summary>Posicion en el mundo de la mano con la que sirve.</summary>
        public Vector3 HandPosition()
        {
            if (views.TryGetValue(face, out var v))
            {
                var arm = face == Face.Side ? v["arm"] : face == Face.Front ? v["armL"] : v["armR"];
                if (arm.t != null) { var b = arm.r.sprite.bounds; return arm.t.TransformPoint(new Vector3(b.center.x, b.min.y + 0.08f, 0f)); }
            }
            return root.position + Vector3.up * 0.3f;
        }

        // ---------------------------------------------------------------- uso fuera del salon (menu)

        /// <summary>Anima quieto en el sitio, sin posicion de juego.</summary>
        public void TickIdle(float dt) => Tick(last, dt);
        public void SetOrder(int o) { order = o; group.sortingOrder = o; }
        public void SetShadowOrder(int o) => shadow.sortingOrder = o;
    }
}

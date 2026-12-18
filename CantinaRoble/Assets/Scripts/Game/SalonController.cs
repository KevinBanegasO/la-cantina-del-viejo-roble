using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Cantina.Data;
using Cantina.Rules;
using Random = System.Random;

namespace Cantina.Game
{
    public class Stool { public string id; public Vector2 pos; public Customer occupant; }
    public class Chair { public Vector2 pos; public Customer occupant; }
    public class DiningTable
    {
        public string id; public Vector2 pos; public float radius;
        public readonly List<Chair> chairs = new List<Chair>();
    }

    /// <summary>
    /// Fase 3, prototipo en grises: construye el salon desde layout.json y resuelve el bucle
    /// cliente llega -> pide -> se prepara -> se sirve -> paga. Todo el espacio de juego esta en pixeles del
    /// canvas web (1000x600, Y hacia abajo) y se dibuja convertido con CanvasSpace.
    /// Portado de interaction.js, collisions.js y customers.js; las reglas puras viven en GameRules.
    /// </summary>
    public class SalonController : MonoBehaviour
    {
        // Rectangulos fijos del salon web (collisions.js)
        static readonly Rect CounterRect = new Rect(210f, 160f, 50f, 420f);
        const float ShelfRight = 148f;       // la estanteria es solida hasta aqui
        const float PlayerMaxHands = 2;

        [Header("Partida (prototipo: una sola noche)")]
        public int night = 1;
        public float playerSpeed = 235f;     // px/s
        public int maxHands = 2;
        public float tipMultiplier = 1f;
        public bool canCrossCounter;

        public int Money { get; private set; }
        public int Served { get; private set; }
        public float Reputation { get; private set; } = GameRules.MaxReputation;
        public NightDef Night { get; private set; }

        public PlayerController Player { get; private set; }
        public readonly List<Stool> Stools = new List<Stool>();
        public readonly List<DiningTable> Tables = new List<DiningTable>();
        public readonly List<string> CounterGlass = new List<string>();

        LayoutDef layout;
        CircleDef trash;
        CircleDef mixing;
        RectDef fireplace;
        TextMesh counterLabel;
        float spawnTimer = 1f;               // el primer cliente llega al segundo
        readonly Random rng = new Random();
        GUIStyle hudStyle, hintStyle;

        void Awake()
        {
            SetupCamera();
            layout = GameDatabase.Layout;
            trash = layout.trashCan;
            mixing = layout.mixingGlass;
            fireplace = layout.fireplace;
            Night = GameRules.GetNight(night);
            BuildSalon();

            var playerGo = new GameObject("Jugador");
            Player = playerGo.AddComponent<PlayerController>();
            Player.Init(this, new Vector2(400f, 300f));
        }

        // ---------------------------------------------------------------- escena

        void SetupCamera()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = go.AddComponent<Camera>();
            }
            cam.orthographic = true;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.06f, 0.05f);
        }

        void LateUpdate()
        {
            // Salon de 10x6 unidades siempre completo en pantalla, sea cual sea la proporcion de la ventana
            var cam = Camera.main;
            if (cam == null) return;
            float halfH = CanvasSpace.ToWorldLength(CanvasSpace.Height) / 2f;
            float halfW = CanvasSpace.ToWorldLength(CanvasSpace.Width) / 2f;
            cam.orthographicSize = Mathf.Max(halfH, halfW / Mathf.Max(0.1f, cam.aspect));
        }

        static Vector2 W(float x, float y) => CanvasSpace.ToWorld(x, y);
        static float L(float px) => CanvasSpace.ToWorldLength(px);

        void BuildSalon()
        {
            var root = new GameObject("Salon").transform;
            root.SetParent(transform, false);

            Greybox.Rect("Suelo", root, W(500, 300), new Vector2(10f, 6f), new Color(0.24f, 0.17f, 0.12f), -50);
            Greybox.Rect("Pared", root, W(500, layout.wallBottom / 2f), new Vector2(10f, L(layout.wallBottom)), new Color(0.15f, 0.11f, 0.09f), -49);
            Greybox.Rect("Estanteria", root, W(ShelfRight / 2f, 300), new Vector2(L(ShelfRight), 6f), new Color(0.32f, 0.2f, 0.1f), -48);
            Greybox.Rect("Barra", root, W(CounterRect.center.x, CounterRect.center.y), new Vector2(L(CounterRect.width), L(CounterRect.height)), new Color(0.5f, 0.33f, 0.18f), -40);
            Greybox.Rect("Chimenea", root, W(fireplace.x + fireplace.w / 2f, fireplace.y + fireplace.h / 2f), new Vector2(L(fireplace.w), L(fireplace.h)), new Color(0.55f, 0.2f, 0.1f), -40);

            foreach (var ing in GameDatabase.Ingredients)
            {
                bool locked = ing.level > night;
                var col = ing.Color; if (locked) col = Color.Lerp(col, Color.black, 0.65f);
                Greybox.Circle("Botella_" + ing.id, root, ing.ShelfPosition, L(30), col, -30);
                Greybox.Label("Letras_" + ing.id, root, ing.ShelfPosition, ing.@short, Color.black, -29, 0.035f);
            }

            Greybox.Circle("Basura", root, W(trash.x, trash.y), L(trash.radius * 2), new Color(0.35f, 0.38f, 0.42f), -30);
            Greybox.Label("BasuraTxt", root, W(trash.x, trash.y), "X", Color.white, -29, 0.04f);
            Greybox.Circle("VasoMezclador", root, W(mixing.x, mixing.y), L(mixing.radius * 2), new Color(0.85f, 0.9f, 0.95f, 0.8f), -30);
            counterLabel = Greybox.Label("VasoMezcladorTxt", root, W(mixing.x, mixing.y), "", Color.black, -29, 0.03f);

            foreach (var s in layout.stools)
            {
                Stools.Add(new Stool { id = s.id, pos = new Vector2(s.x, s.y) });
                Greybox.Circle(s.id, root, W(s.x, s.y), L(30), new Color(0.6f, 0.4f, 0.25f), -35);
            }

            foreach (var t in layout.tables)
            {
                var table = new DiningTable { id = t.id, pos = new Vector2(t.x, t.y), radius = t.radius };
                for (int i = 0; i < t.seats; i++)
                {
                    float angle = (Mathf.PI * 2f * i) / t.seats - Mathf.PI / 4f;   // mismo reparto que state.js (Y hacia abajo)
                    var pos = table.pos + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (t.radius + 22f);
                    table.chairs.Add(new Chair { pos = pos });
                    Greybox.Circle("Silla", root, W(pos.x, pos.y), L(24), new Color(0.45f, 0.3f, 0.2f), -36);
                }
                Tables.Add(table);
                Greybox.Circle(t.id, root, W(t.x, t.y), L(t.radius * 2), new Color(0.55f, 0.38f, 0.22f), -37);
            }
        }

        // ---------------------------------------------------------------- bucle

        void Update()
        {
            counterLabel.text = CounterGlass.Count == 0 ? "" : GlassText(CounterGlass);

            spawnTimer -= Mathf.Min(Time.deltaTime, 0.05f);
            if (spawnTimer <= 0f)
            {
                spawnTimer = Night.spawn;
                SpawnCustomer();
            }
        }

        void SpawnCustomer()
        {
            int active = FindObjectsByType<Customer>(FindObjectsSortMode.None).Count(c => c.State != CustomerState.Leaving);
            if (active >= Night.maxCustomers) return;

            var seats = new List<(Stool stool, Chair chair)>();
            foreach (var s in Stools) if (s.occupant == null) seats.Add((s, null));
            foreach (var t in Tables) foreach (var c in t.chairs) if (c.occupant == null) seats.Add((null, c));
            if (seats.Count == 0) return;
            var seat = seats[rng.Next(seats.Count)];

            var types = GameRules.AvailableCustomerTypes(night);
            var type = types[rng.Next(types.Count)];
            var recipe = GameRules.PickRecipe(night, rng);
            var shirts = GameDatabase.CustomerShirtColors;
            var shirt = ColorUtil.Parse(shirts[rng.Next(shirts.Count)]);
            var name = type.names[rng.Next(type.names.Length)];

            var go = new GameObject("Cliente_" + name);
            go.AddComponent<Customer>().Init(this, Night, type, recipe, seat.stool, seat.chair, shirt, name);
        }

        // ---------------------------------------------------------------- colisiones (collisions.js)

        public Vector2 ResolveCollisions(Vector2 p, float radius)
        {
            float nx = Mathf.Max(ShelfRight + radius, Mathf.Min(CanvasSpace.Width - 25f - radius, p.x));
            float minY = (nx > 215f ? layout.wallBottom + 1f : 66f) + radius;
            float ny = Mathf.Max(minY, Mathf.Min(CanvasSpace.Height - 20f - radius, p.y));
            var pos = new Vector2(nx, ny);

            if (!canCrossCounter) pos = PushOutOfRect(pos, radius, CounterRect);
            pos = PushOutOfRect(pos, radius, new Rect(fireplace.x, fireplace.y, fireplace.w, fireplace.h));

            foreach (var t in Tables)
            {
                var d = pos - t.pos;
                float dist = d.magnitude, min = radius + t.radius;
                if (dist < min && dist > 0.001f) pos = t.pos + d / dist * min;
            }
            return pos;
        }

        static Vector2 PushOutOfRect(Vector2 c, float r, Rect rect)
        {
            float cx = Mathf.Clamp(c.x, rect.xMin, rect.xMax);
            float cy = Mathf.Clamp(c.y, rect.yMin, rect.yMax);
            var d = new Vector2(c.x - cx, c.y - cy);
            float sq = d.sqrMagnitude;
            if (sq >= r * r) return c;
            float dist = Mathf.Sqrt(sq);
            if (dist < 0.001f) return c;        // centro dentro del rectangulo: no se empuja (igual que la web)
            return c + d / dist * (r - dist);
        }

        // ---------------------------------------------------------------- interaccion (interaction.js)

        /// <summary>Usa lo mas cercano al jugador (botella, basura, vaso, taburete o mesa). Devuelve si hizo algo.</summary>
        public bool TryInteract(Vector2 p)
        {
            var nearby = new List<(float d, Func<bool> use)>();
            void Consider(float d, float reach, Func<bool> use) { if (d < reach) nearby.Add((d, use)); }

            if (p.x < 178f)
                foreach (var ing in GameDatabase.Ingredients)
                {
                    var b = ing;
                    Consider(Mathf.Abs(p.y - b.y), 38f, () => PickBottle(b));
                }
            Consider(Vector2.Distance(p, new Vector2(trash.x, trash.y)), 60f, UseTrash);
            Consider(Vector2.Distance(p, new Vector2(mixing.x, mixing.y)), 58f, UseMixingGlass);
            foreach (var s in Stools) { var st = s; Consider(Vector2.Distance(p, st.pos), 125f, () => UseStool(st)); }
            foreach (var t in Tables) { var tb = t; Consider(Vector2.Distance(p, tb.pos), tb.radius + 58f, () => UseTable(tb)); }

            nearby.Sort((a, b) => a.d.CompareTo(b.d));
            foreach (var n in nearby) if (n.use()) return true;
            return false;
        }

        bool PickBottle(IngredientDef ing)
        {
            var hands = Player.Hands;
            var above = Player.Pos + Vector2.up * 38f;

            if (ing.level > night)
            {
                Greybox.Float($"{ing.name}: se desbloquea la noche {ing.level}", above, new Color(0.8f, 0.85f, 0.9f));
                return true;
            }

            if (hands.Count > 0 && GameRules.CanAddIngredient(hands[hands.Count - 1], ing.id, night))
            {
                hands[hands.Count - 1].Add(ing.id);
                Announce(hands[hands.Count - 1], ing, above);
                return true;
            }
            if (hands.Count < maxHands)
            {
                hands.Add(new List<string> { ing.id });
                Announce(hands[hands.Count - 1], ing, above);
                return true;
            }
            if (GameRules.CanAddIngredient(CounterGlass, ing.id, night))
            {
                CounterGlass.Add(ing.id);
                Greybox.Float($"+{ing.name} (barra)", new Vector2(mixing.x, mixing.y - 25f), ing.Color);
                return true;
            }
            Greybox.Float("Manos llenas", above, new Color(0.97f, 0.53f, 0.53f));
            return true;
        }

        void Announce(List<string> glass, IngredientDef ing, Vector2 at)
        {
            var match = GameRules.IdentifyDrink(glass);
            Greybox.Float(match != null ? $"¡{match.name}!" : $"+{ing.name}", at, ing.Color);
        }

        bool UseTrash()
        {
            var at = new Vector2(trash.x, trash.y - 20f);
            if (Player.Hands.Count > 0)
            {
                Player.Hands.RemoveAt(Player.Hands.Count - 1);
                Greybox.Float("Tirado", at, new Color(0.8f, 0.84f, 0.88f));
                return true;
            }
            if (CounterGlass.Count > 0)
            {
                CounterGlass.Clear();
                Greybox.Float("Vaciado", at, new Color(0.8f, 0.84f, 0.88f));
                return true;
            }
            return false;
        }

        bool UseMixingGlass()
        {
            var hands = Player.Hands;
            var at = new Vector2(mixing.x, mixing.y - 22f);
            if (CounterGlass.Count > 0 && hands.Count < maxHands)
            {
                hands.Add(new List<string>(CounterGlass));
                CounterGlass.Clear();
                Greybox.Float("Recogido", at, new Color(0.99f, 0.9f, 0.54f));
                return true;
            }
            if (hands.Count > 0 && CounterGlass.Count == 0)
            {
                CounterGlass.AddRange(hands[hands.Count - 1]);
                hands.RemoveAt(hands.Count - 1);
                Greybox.Float("En la barra", at, new Color(0.89f, 0.91f, 0.94f));
                return true;
            }
            return false;
        }

        bool UseStool(Stool s) => s.occupant != null && s.occupant.State == CustomerState.Seated && TryServe(s.occupant);

        bool UseTable(DiningTable t)
        {
            // Primero el cliente con menos paciencia
            var seated = t.chairs.Select(c => c.occupant)
                .Where(c => c != null && c.State == CustomerState.Seated)
                .OrderBy(c => c.Patience).ToList();
            foreach (var c in seated) if (TryServe(c)) return true;
            return false;
        }

        bool TryServe(Customer c)
        {
            var hands = Player.Hands;
            int idx = hands.FindIndex(g => GameRules.IdentifyDrink(g)?.id == c.Recipe.id);
            if (idx >= 0)
            {
                hands.RemoveAt(idx);
                CompleteOrder(c);
                return true;
            }
            // Los de la barra tambien se sirven directamente desde el vaso del mostrador
            if (c.Stool != null && CounterGlass.Count > 0 && GameRules.IdentifyDrink(CounterGlass)?.id == c.Recipe.id)
            {
                CounterGlass.Clear();
                CompleteOrder(c);
                return true;
            }
            return false;
        }

        void CompleteOrder(Customer c)
        {
            int earned = GameRules.Payout(c.Recipe.price, c.Patience / c.MaxPatience, tipMultiplier, c.Type.tip);
            Money += earned;
            Served++;
            AddReputation(GameRules.ReputationPerServe);
            Greybox.Float($"+${earned} {c.Recipe.name}", c.Pos + Vector2.up * 32f, new Color(0.99f, 0.88f, 0.28f));
            c.LeaveHappy();
        }

        public void AddReputation(float delta)
            => Reputation = Mathf.Clamp(Reputation + delta, 0f, GameRules.MaxReputation);

        // ---------------------------------------------------------------- textos y HUD

        public string GlassText(List<string> glass)
            => "[" + string.Join("+", glass.Select(id => GameDatabase.GetIngredient(id)?.@short ?? id)) + "]";

        public string IngredientText(RecipeDef r)
            => string.Join("+", r.ingredients.Select(id => GameDatabase.GetIngredient(id)?.@short ?? id));

        void OnGUI()
        {
            float s = Screen.height / 600f;
            if (hudStyle == null)
            {
                hudStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
                hintStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.LowerCenter };
            }
            hudStyle.fontSize = Mathf.RoundToInt(18 * s);
            hintStyle.fontSize = Mathf.RoundToInt(14 * s);

            GUI.Label(new Rect(10 * s, 6 * s, 900 * s, 30 * s),
                $"Noche {night}: {Night.name}    Oro: {Money}/{Night.quota}    Servidos: {Served}    Reputacion: {Reputation:0}", hudStyle);
            GUI.Label(new Rect(0, Screen.height - 34 * s, Screen.width, 30 * s),
                "WASD/flechas: mover   E o Espacio: coger botella / mezclar / servir / tirar", hintStyle);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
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
        public SpriteRenderer brawlRing;
        public TextMesh brawlLabel;
        public bool Brawling { get; private set; }

        public void SetBrawling(bool value)
        {
            Brawling = value;
            if (brawlRing != null) brawlRing.gameObject.SetActive(value);
            if (brawlLabel != null) brawlLabel.gameObject.SetActive(value);
        }
    }

    /// <summary>Pantallas de la partida (flow.js): menu, intro de noche, noche en juego, mejoras, victoria y fin de partida.</summary>
    public enum SalonPhase { Menu, Intro, Playing, Upgrade, Victory, GameOver }

    /// <summary>
    /// Fase 4: una noche completa con las reglas de la web. Construye el salon desde layout.json y lleva el bucle:
    /// llegada de clientes y grupos, paciencia, peleas de mesa, reputacion, reloj y cuota, fin de noche con estrellas,
    /// gato y campana de calma. Todo el espacio de juego esta en pixeles del canvas web (1000x600, Y hacia abajo).
    /// Portado de interaction.js, collisions.js, customers.js, update.js y flow.js; las reglas puras viven en GameRules.
    /// </summary>
    public class SalonController : MonoBehaviour
    {
        static readonly Rect CounterRect = new Rect(210f, 160f, 50f, 420f);
        const float ShelfRight = 148f;       // la estanteria es solida hasta aqui
        const float BaseSpeed = 235f;        // px/s

        // Valores de la noche en curso: salen de GameSession.Run (noche y mejoras) al cargar la escena
        [HideInInspector] public int night = 1;
        [HideInInspector] public float playerSpeed = BaseSpeed;
        [HideInInspector] public int maxHands = RunState.StartingHands;
        [HideInInspector] public float tipMultiplier = 1f;
        [HideInInspector] public float PatienceDecayMult = 1f;
        [HideInInspector] public bool canCrossCounter;
        [HideInInspector] public int bellCharges;
        public bool noClock;                 // opcion de accesibilidad: la noche termina al llegar a la cuota

        public SalonPhase Phase { get; private set; } = SalonPhase.Menu;
        public bool Playing => Phase == SalonPhase.Playing;
        public int Money { get; private set; }
        public int Served { get; private set; }
        public float Reputation { get; private set; } = GameRules.MaxReputation;
        public float TimeLeft { get; private set; }
        public string EndMessage { get; private set; } = "";
        public int Stars { get; private set; }
        public NightDef Night { get; private set; }

        public PlayerController Player { get; private set; }
        public readonly List<Stool> Stools = new List<Stool>();
        public readonly List<DiningTable> Tables = new List<DiningTable>();
        public readonly List<Customer> Customers = new List<Customer>();
        public readonly List<string> CounterGlass = new List<string>();

        LayoutDef layout;
        CircleDef trash, mixing;
        RectDef fireplace;
        PointDef cat;
        TextMesh counterLabel;
        SpriteRenderer catBody;
        float catWake;
        float spawnTimer = 1.2f;             // el primer cliente llega casi enseguida
        readonly Random rng = new Random();
        GUIStyle hudStyle, hintStyle, bigStyle, midStyle, btnStyle;
        List<UpgradeDef> upgradeChoices = new List<UpgradeDef>();

        void Awake()
        {
            // La escena se recarga entre pantallas: lo que debe sobrevivir vive en GameSession
            var run = GameSession.Run;
            night = run.Night;
            playerSpeed = BaseSpeed * run.SpeedMult;
            maxHands = run.MaxHands;
            tipMultiplier = run.TipMult;
            PatienceDecayMult = run.PatienceDecayMult;
            canCrossCounter = run.CanCrossCounter;
            bellCharges = run.BellCharges;
            Phase = GameSession.NextPhase;
            GameSession.NextPhase = SalonPhase.Menu;

            SetupCamera();
            layout = GameDatabase.Layout;
            trash = layout.trashCan;
            mixing = layout.mixingGlass;
            fireplace = layout.fireplace;
            cat = layout.cat;
            Night = GameRules.GetNight(night);
            TimeLeft = Night.time;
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

            catBody = Greybox.Circle("Gato", root, W(cat.x, cat.y), L(26), new Color(0.55f, 0.5f, 0.5f), -30);
            Greybox.Label("GatoTxt", root, W(cat.x, cat.y), "gato", Color.black, -29, 0.025f);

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
                Greybox.Circle(t.id, root, W(t.x, t.y), L(t.radius * 2), new Color(0.55f, 0.38f, 0.22f), -37);
                table.brawlRing = Greybox.Circle("PeleaAro", root, W(t.x, t.y), L(t.radius * 2 + 24), new Color(0.94f, 0.27f, 0.27f, 0.6f), -38);
                table.brawlLabel = Greybox.Label("PeleaTxt", root, W(t.x, t.y), "¡PELEA!\nE: separar", Color.white, -34, 0.035f);
                table.SetBrawling(false);
                Tables.Add(table);
            }
        }

        // ---------------------------------------------------------------- bucle

        void Update()
        {
            var kb = Keyboard.current;
            counterLabel.text = CounterGlass.Count == 0 ? "" : GlassText(CounterGlass);
            if (catWake > 0f) catWake -= Time.deltaTime;
            catBody.color = catWake > 0f ? new Color(0.98f, 0.66f, 0.83f) : new Color(0.55f, 0.5f, 0.5f);

            if (!Playing)
            {
                if (kb != null) HandleMenuKeys(kb);
                return;
            }

            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (kb != null && kb.qKey.wasPressedThisFrame) ActivateCalmBell();

            if (!noClock) TimeLeft = Mathf.Max(0f, TimeLeft - dt);
            var status = GameRules.EvaluateNight(TimeLeft, Money, Night.quota, noClock);
            if (status == GameRules.NightStatus.Passed) { FinishNight(); return; }
            if (status == GameRules.NightStatus.FailedQuota)
            {
                EndGame($"Noche {night}: reuniste {Money} de {Night.quota} de oro.");
                return;
            }

            spawnTimer -= dt;
            if (spawnTimer <= 0f)
            {
                SpawnCustomerOrGroup();
                spawnTimer = GameRules.NextSpawnDelay(Night, rng);
            }

            foreach (var t in Tables)
                if (t.Brawling && Time.frameCount % 12 == 0)
                    Greybox.Float("*", t.pos + new Vector2(UnityEngine.Random.Range(-25f, 25f), UnityEngine.Random.Range(-25f, 25f)), new Color(0.98f, 0.45f, 0.09f));
        }

        void LateUpdate()
        {
            // Salon de 10x6 unidades siempre completo en pantalla, sea cual sea la proporcion de la ventana
            var cam = Camera.main;
            if (cam == null) return;
            float halfH = L(CanvasSpace.Height) / 2f;
            float halfW = L(CanvasSpace.Width) / 2f;
            cam.orthographicSize = Mathf.Max(halfH, halfW / Mathf.Max(0.1f, cam.aspect));
        }

        // ---------------------------------------------------------------- flujo entre pantallas (flow.js)

        static bool Confirm(Keyboard kb) => kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame;

        void HandleMenuKeys(Keyboard kb)
        {
            switch (Phase)
            {
                case SalonPhase.Menu:
                    for (int n = 1; n <= GameDatabase.Nights.Count && n <= 9; n++)
                        if (kb[(Key)((int)Key.Digit1 + n - 1)].wasPressedThisFrame && n <= GameSession.Progress.unlocked) StartRun(n);
                    if (Confirm(kb)) StartRun(Mathf.Min(GameSession.Progress.unlocked, GameDatabase.Nights.Count));
                    break;
                case SalonPhase.Intro:
                    if (Confirm(kb) || kb.spaceKey.wasPressedThisFrame) BeginNight();
                    break;
                case SalonPhase.Upgrade:
                    for (int i = 0; i < upgradeChoices.Count; i++)
                        if (kb[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) ChooseUpgrade(i);
                    break;
                case SalonPhase.Victory:
                    if (Confirm(kb)) OpenUpgrades();                  // seguir en modo infinito
                    else if (kb.mKey.wasPressedThisFrame) GoToMenu();
                    break;
                case SalonPhase.GameOver:
                    if (Confirm(kb)) RetryNight();
                    else if (kb.mKey.wasPressedThisFrame) GoToMenu();
                    break;
            }
        }

        // La escena se recarga para reconstruir el salon con la noche y las mejoras nuevas
        void ReloadAs(SalonPhase phase)
        {
            GameSession.NextPhase = phase;
            if (phase == SalonPhase.Intro) GameSession.Snapshot = GameSession.Run.Clone();   // para poder reintentar
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        void StartRun(int level)
        {
            GameSession.Run = new RunState { Night = level };
            ReloadAs(SalonPhase.Intro);
        }

        void BeginNight() => Phase = SalonPhase.Playing;

        void RetryNight()
        {
            GameSession.Run = GameSession.Snapshot.Clone();
            ReloadAs(SalonPhase.Intro);
        }

        void GoToMenu()
        {
            GameSession.Run = new RunState();
            ReloadAs(SalonPhase.Menu);
        }

        void OpenUpgrades()
        {
            upgradeChoices = UpgradeEffects.PickChoices(GameSession.Run, rng);
            Phase = SalonPhase.Upgrade;
        }

        void ChooseUpgrade(int index)
        {
            if (index < 0 || index >= upgradeChoices.Count) return;
            UpgradeEffects.Apply(upgradeChoices[index].id, GameSession.Run);
            GameSession.Run.Night = night + 1;
            ReloadAs(SalonPhase.Intro);
        }

        void FinishNight()
        {
            Stars = GameRules.StarsFor(Money, Night.quota);
            GameSession.Run.BellCharges = bellCharges;       // las cargas gastadas no se recuperan
            int total = GameDatabase.Nights.Count;
            if (night <= total)
            {
                GameSession.Progress.RecordNight(night, Stars, total);
                GameSession.SaveProgress();
            }
            if (night == total) Phase = SalonPhase.Victory;
            else OpenUpgrades();
        }

        void EndGame(string reason)
        {
            EndMessage = reason;
            Phase = SalonPhase.GameOver;
        }

        // ---------------------------------------------------------------- clientes (customers.js)

        void SpawnCustomerOrGroup()
        {
            int active = Customers.Count(c => c.State != CustomerState.Leaving);
            int room = Night.maxCustomers - active;
            if (room <= 0) return;

            var freeStools = Stools.Where(s => s.occupant == null).ToList();
            var freeTables = Tables.Where(t => !t.Brawling && t.chairs.All(c => c.occupant == null)).ToList();
            bool preferSolo = rng.NextDouble() < 0.45;

            if ((preferSolo || room < 2) && freeStools.Count > 0)
            {
                var stool = freeStools[rng.Next(freeStools.Count)];
                CreateCustomer(stool, null, null, stool.pos.y + (float)(rng.NextDouble() * 40 - 20), 0f);
            }
            else if (freeTables.Count > 0 && room >= 2)
            {
                var table = freeTables[rng.Next(freeTables.Count)];
                int size = GameRules.GroupSize(table.chairs.Count, Night.maxGroup, room, rng);
                var chosen = table.chairs.OrderBy(_ => rng.Next()).Take(size).ToList();
                for (int i = 0; i < chosen.Count; i++)
                    CreateCustomer(null, chosen[i], table, table.pos.y + (i - 1) * 26f, i * 0.28f);
            }
            else if (freeStools.Count > 0)
            {
                var stool = freeStools[0];
                CreateCustomer(stool, null, null, stool.pos.y, 0f);
            }
        }

        void CreateCustomer(Stool stool, Chair chair, DiningTable table, float entryY, float delay)
        {
            var types = GameRules.AvailableCustomerTypes(night);
            var type = types[rng.Next(types.Count)];
            var recipe = GameRules.PickRecipe(night, rng);
            var shirts = GameDatabase.CustomerShirtColors;
            var shirt = ColorUtil.Parse(shirts[rng.Next(shirts.Count)]);
            var name = type.names[rng.Next(type.names.Length)];

            var go = new GameObject("Cliente_" + name);
            go.AddComponent<Customer>().Init(this, Night, type, recipe, stool, chair, table, shirt, name, entryY, delay);
        }

        /// <summary>Pelea de mesa: se expulsa a todos los clientes sentados, baja la reputacion y la mesa queda bloqueada hasta limpiarla.</summary>
        public void StartTableBrawl(DiningTable table)
        {
            if (table.Brawling) return;
            table.SetBrawling(true);
            foreach (var chair in table.chairs)
                if (chair.occupant != null) chair.occupant.LeaveAngry(false);

            Greybox.Float($"¡Pelea! -{Night.brawlPenalty:0} reputacion", table.pos + Vector2.down * 45f, new Color(0.94f, 0.27f, 0.27f));
            AddReputation(-Night.brawlPenalty);
        }

        public void AddReputation(float delta)
        {
            Reputation = Mathf.Clamp(Reputation + delta, 0f, GameRules.MaxReputation);
            if (Reputation <= 0f && Playing) EndGame("Tu reputacion llego a cero: nadie quiere entrar a la cantina.");
        }

        /// <summary>Campana de calma (tecla Q): apaga las peleas y restaura la paciencia de todos los sentados.</summary>
        public void ActivateCalmBell()
        {
            if (bellCharges <= 0 || !Playing) return;
            bellCharges--;
            foreach (var t in Tables) if (t.Brawling) t.SetBrawling(false);
            foreach (var c in Customers) if (c.State == CustomerState.Seated) c.RestorePatience();
            Greybox.Float("¡Campana!", Player.Pos + Vector2.up * 35f, new Color(0.99f, 0.88f, 0.28f));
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

        /// <summary>Usa lo mas cercano al jugador (botella, basura, vaso, gato, taburete o mesa). Devuelve si hizo algo.</summary>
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
            Consider(Vector2.Distance(p, new Vector2(cat.x, cat.y)), 60f, PetCat);
            foreach (var s in Stools) { var st = s; Consider(Vector2.Distance(p, st.pos), 125f, () => UseStool(st)); }
            foreach (var t in Tables) { var tb = t; Consider(Vector2.Distance(p, tb.pos), tb.radius + 58f, () => UseTable(tb)); }

            nearby.Sort((a, b) => a.d.CompareTo(b.d));
            foreach (var n in nearby) if (n.use()) return true;
            return false;
        }

        bool PetCat()
        {
            catWake = 3f;
            Greybox.Float("Purr...", new Vector2(cat.x, cat.y - 30f), new Color(0.98f, 0.66f, 0.83f));
            return true;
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
            if (t.Brawling)
            {
                t.SetBrawling(false);
                Greybox.Float("¡Limpio!", t.pos + Vector2.down * 30f, new Color(0.29f, 0.87f, 0.5f));
                return true;
            }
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
            Money += earned;                       // oro de esta noche (cuota)
            Served++;
            GameSession.Run.Money += earned;       // oro total de la partida
            GameSession.Run.TotalServed++;
            Greybox.Float($"+${earned} {c.Recipe.name}", c.Pos + Vector2.up * 32f, new Color(0.99f, 0.88f, 0.28f));
            c.LeaveHappy();
            AddReputation(GameRules.ReputationPerServe);
        }

        // ---------------------------------------------------------------- textos y HUD

        public string GlassText(List<string> glass)
            => "[" + string.Join("+", glass.Select(id => GameDatabase.GetIngredient(id)?.@short ?? id)) + "]";

        public string IngredientText(RecipeDef r)
            => string.Join("+", r.ingredients.Select(id => GameDatabase.GetIngredient(id)?.@short ?? id));

        // IMGUI provisional: la interfaz real (UI Toolkit o uGUI) llega en la fase 6.
        Rect Panel(float s, float w, float h) => new Rect(Screen.width / 2f - w * s / 2f, Screen.height / 2f - h * s / 2f, w * s, h * s);

        static string StarText(int n) => new string('*', n) + new string('-', 3 - n);

        void OnGUI()
        {
            float s = Screen.height / 600f;
            if (hudStyle == null)
            {
                hudStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
                hintStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.LowerCenter };
                bigStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                midStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
                btnStyle = new GUIStyle(GUI.skin.button) { wordWrap = true };
            }
            hudStyle.fontSize = Mathf.RoundToInt(17 * s);
            hintStyle.fontSize = Mathf.RoundToInt(14 * s);
            bigStyle.fontSize = Mathf.RoundToInt(30 * s);
            midStyle.fontSize = Mathf.RoundToInt(17 * s);
            btnStyle.fontSize = Mathf.RoundToInt(16 * s);

            if (Phase != SalonPhase.Menu)
            {
                int secs = Mathf.CeilToInt(TimeLeft);
                string clock = noClock ? "sin reloj" : $"{secs / 60}:{secs % 60:00}";
                string bell = bellCharges > 0 ? $"    Campana (Q): {bellCharges}" : "";
                GUI.Label(new Rect(10 * s, 6 * s, 980 * s, 30 * s),
                    $"Noche {night}: {Night.name}    {clock}    Oro: {Money}/{Night.quota}    Reputacion: {Reputation:0}{bell}", hudStyle);
            }
            if (Playing)
                GUI.Label(new Rect(0, Screen.height - 34 * s, Screen.width, 30 * s),
                    "WASD/flechas: mover   E o Espacio: coger / mezclar / servir / tirar / separar pelea / acariciar gato   Q: campana", hintStyle);

            switch (Phase)
            {
                case SalonPhase.Menu: DrawMenu(s); break;
                case SalonPhase.Intro: DrawIntro(s); break;
                case SalonPhase.Upgrade: DrawUpgrades(s); break;
                case SalonPhase.Victory: DrawVictory(s); break;
                case SalonPhase.GameOver: DrawGameOver(s); break;
            }
        }

        void DrawMenu(float s)
        {
            var box = Panel(s, 620, 400);
            GUI.Box(box, GUIContent.none);
            GUI.Label(new Rect(box.x, box.y + 14 * s, box.width, 50 * s), "La Cantina del Viejo Roble", bigStyle);
            var progress = GameSession.Progress;
            int total = GameDatabase.Nights.Count;
            int cols = 3;
            for (int n = 1; n <= total; n++)
            {
                int col = (n - 1) % cols, row = (n - 1) / cols;
                var r = new Rect(box.x + (40 + col * 190) * s, box.y + (90 + row * 110) * s, 170 * s, 90 * s);
                bool open = n <= progress.unlocked;
                GUI.enabled = open;
                string label = open ? $"Noche {n}\n{GameDatabase.Nights[n - 1].name}\n{StarText(progress.StarsFor(n))}   [{n}]" : $"Noche {n}\nbloqueada";
                if (GUI.Button(r, label, btnStyle)) StartRun(n);
                GUI.enabled = true;
            }
            int next = Mathf.Min(progress.unlocked, total);
            string cont = progress.unlocked > 1 ? $"Enter: continuar en la noche {next}" : "Enter: empezar";
            GUI.Label(new Rect(box.x + 20 * s, box.y + 330 * s, box.width - 40 * s, 40 * s), cont + "   (o elige una noche desbloqueada)", midStyle);
        }

        void DrawIntro(float s)
        {
            var box = Panel(s, 600, 380);
            GUI.Box(box, GUIContent.none);
            GUI.Label(new Rect(box.x, box.y + 14 * s, box.width, 50 * s), $"Noche {night}: {Night.name}", bigStyle);
            GUI.Label(new Rect(box.x + 30 * s, box.y + 70 * s, box.width - 60 * s, 70 * s), Night.tip, midStyle);
            GUI.Label(new Rect(box.x + 30 * s, box.y + 140 * s, box.width - 60 * s, 30 * s),
                $"Paciencia base: {Night.patience:0}s    Duracion: {Night.time:0}s    Cuota: {Night.quota:0} de oro", midStyle);

            var news = new List<string>();
            foreach (var r in GameDatabase.Recipes.Where(r => r.level == night))
                news.Add($"Nueva receta: {r.name} ({IngredientText(r)}) - {r.price} de oro");
            foreach (var c in GameDatabase.CustomerTypes.Where(c => c.level == night))
                news.Add($"Nuevo cliente: {c.label} - {c.blurb}");
            GUI.Label(new Rect(box.x + 30 * s, box.y + 180 * s, box.width - 60 * s, 130 * s), string.Join("\n", news), midStyle);

            if (GUI.Button(new Rect(box.x + 190 * s, box.y + 320 * s, 220 * s, 40 * s), "Empezar la noche (Enter)", btnStyle)) BeginNight();
        }

        void DrawUpgrades(float s)
        {
            var box = Panel(s, 760, 380);
            GUI.Box(box, GUIContent.none);
            GUI.Label(new Rect(box.x, box.y + 14 * s, box.width, 50 * s), $"Noche {night} superada  {StarText(Stars)}", bigStyle);
            GUI.Label(new Rect(box.x + 20 * s, box.y + 66 * s, box.width - 40 * s, 30 * s),
                $"Oro de la noche: {Money} (cuota {Night.quota}). Elige una mejora para la noche {night + 1}:", midStyle);
            for (int i = 0; i < upgradeChoices.Count; i++)
            {
                var u = upgradeChoices[i];
                var r = new Rect(box.x + (25 + i * 235) * s, box.y + 110 * s, 220 * s, 240 * s);
                if (GUI.Button(r, $"[{i + 1}]  {u.title}\n\n{u.desc}\n\n({u.tag})", btnStyle)) ChooseUpgrade(i);
            }
        }

        void DrawVictory(float s)
        {
            var box = Panel(s, 600, 380);
            GUI.Box(box, GUIContent.none);
            int total = GameDatabase.Nights.Count;
            GUI.Label(new Rect(box.x, box.y + 14 * s, box.width, 50 * s), "¡Victoria!", bigStyle);
            GUI.Label(new Rect(box.x + 30 * s, box.y + 70 * s, box.width - 60 * s, 160 * s),
                $"Superaste las {total} noches de la cantina.\n\nEstrellas: {GameSession.Progress.TotalStars} de {total * 3}\n" +
                $"Clientes servidos: {GameSession.Run.TotalServed}\nOro total: {GameSession.Run.Money}\n\nDesbloqueaste el modo infinito: cada noche sera mas dificil.", midStyle);
            if (GUI.Button(new Rect(box.x + 40 * s, box.y + 300 * s, 240 * s, 45 * s), "Seguir en modo infinito (Enter)", btnStyle)) OpenUpgrades();
            if (GUI.Button(new Rect(box.x + 320 * s, box.y + 300 * s, 240 * s, 45 * s), "Menu principal (M)", btnStyle)) GoToMenu();
        }

        void DrawGameOver(float s)
        {
            var box = Panel(s, 560, 340);
            GUI.Box(box, GUIContent.none);
            GUI.Label(new Rect(box.x, box.y + 14 * s, box.width, 50 * s), "Fin de la partida", bigStyle);
            GUI.Label(new Rect(box.x + 30 * s, box.y + 70 * s, box.width - 60 * s, 130 * s),
                $"{EndMessage}\n\nNoche: {night}    Oro de la noche: {Money}/{Night.quota}\nClientes servidos: {GameSession.Run.TotalServed}", midStyle);
            if (GUI.Button(new Rect(box.x + 30 * s, box.y + 250 * s, 240 * s, 45 * s), "Reintentar la noche (Enter)", btnStyle)) RetryNight();
            if (GUI.Button(new Rect(box.x + 290 * s, box.y + 250 * s, 240 * s, 45 * s), "Menu principal (M)", btnStyle)) GoToMenu();
        }
    }
}

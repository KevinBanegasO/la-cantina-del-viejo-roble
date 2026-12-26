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
        public GameObject candle;
        public bool Brawling { get; private set; }

        public void SetBrawling(bool value)
        {
            Brawling = value;
            if (brawlRing != null) brawlRing.gameObject.SetActive(value);
            if (brawlLabel != null) brawlLabel.gameObject.SetActive(value);
            if (candle != null) candle.SetActive(!value && !GameSession.Settings.highContrast);
        }
    }

    /// <summary>Pantallas de la partida (flow.js): menu, intro de noche, noche en juego, pausa, mejoras, victoria y fin de partida.</summary>
    public enum SalonPhase { Menu, Intro, Playing, Paused, Upgrade, Victory, GameOver }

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
        float penaltyMult = 1f;
        [HideInInspector] public bool canCrossCounter;
        [HideInInspector] public int bellCharges;
        public bool noClock;                 // opcion de accesibilidad: la noche termina al llegar a la cuota

        SalonPhase phase = SalonPhase.Menu;
        public SalonPhase Phase
        {
            get => phase;
            private set
            {
                if (phase == value) return;
                phase = value;
                if (menuStage != null && value != SalonPhase.Menu) { Destroy(menuStage); menuStage = null; }
                if (Ui != null) Ui.ShowPhase();      // la interfaz se redibuja sola en cada cambio de fase
            }
        }
        public GameUI Ui { get; private set; }
        public bool Playing => Phase == SalonPhase.Playing;
        public int Money { get; private set; }
        public int Kept { get; private set; }                    // parte de Money que se queda el jugador, pagada la cuota
        public int QuotaLeft => GameRules.QuotaLeft(Money, Night.quota, noClock);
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
        GlassBadge counterBadge;
        SpriteRenderer catBody;
        CharacterRig catRig;
        GameObject menuStage;
        bool catHasArt, trashHasArt;
        TextMesh trashLabel;
        float catWake;
        float spawnTimer = 1.2f;             // el primer cliente llega casi enseguida
        readonly Random rng = new Random();
        List<UpgradeDef> upgradeChoices = new List<UpgradeDef>();
        readonly List<(IngredientDef ing, TextMesh label)> letterLabels = new List<(IngredientDef, TextMesh)>();
        readonly List<(SpriteRenderer r, Color normal, Color contrast)> tints = new List<(SpriteRenderer, Color, Color)>();
        TextMesh catLabel;

        class ArtSkin
        {
            public SpriteRenderer r;
            public Sprite plain, art;
            public Vector3 plainScale, artScale;
            public bool flipX;                    // sprite volteado (p. ej. silla de perfil a la derecha de la mesa)
            public Vector3 plainPos, artOffset;   // el sprite puede ir algo desplazado respecto a la forma gris (p. ej. la mesa con patas)
            public Color artColor;
            public bool hide;                 // la pieza gris queda tapada por otra imagen (p. ej. el fondo)
        }
        readonly List<ArtSkin> arts = new List<ArtSkin>();

        // Botella del mostrador con su cartelito (nombre debajo) y su brillo al pasar el raton o pulsar
        class Bottle
        {
            public IngredientDef ing;
            public SpriteRenderer r, glow, signBack;
            public Vector3 restPos, restScale;
            public TextMesh sign;
            public ArtSkin skin;
            public float hover, flash;
        }
        readonly List<Bottle> bottles = new List<Bottle>();

        // Lo que el jugador tiene: en la partida, la partida; en el menu, las mejoras conservadas
        RunState Owner => phase == SalonPhase.Menu ? GameSession.Progress.meta : GameSession.Run;

        public bool HighContrast => GameSession.Settings.highContrast;
        public IReadOnlyList<UpgradeDef> UpgradeChoices => upgradeChoices;

        void Awake()
        {
            // La escena se recarga entre pantallas: lo que debe sobrevivir vive en GameSession
            var run = GameSession.Run;
            night = run.Night;
            playerSpeed = BaseSpeed * run.SpeedMult;
            maxHands = run.MaxHands;
            tipMultiplier = run.TipMult;
            PatienceDecayMult = run.PatienceDecayMult;
            penaltyMult = run.PenaltyMult;
            canCrossCounter = run.CanCrossCounter;
            bellCharges = run.BellCharges;
            Loc.SetLanguage(Loc.Resolve(GameSession.Settings.lang));
            Loc.Changed += RefreshWorldText;
            noClock = GameSession.Settings.noClock;
            phase = GameSession.NextPhase;           // sin avisar a la interfaz: aun no existe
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

            new GameObject("Audio").AddComponent<AudioManager>().Init(this);
            Ui = new GameObject("Interfaz").AddComponent<GameUI>();
            Ui.Init(this);
            if (phase == SalonPhase.Menu) menuStage = MenuStage.Create(transform).gameObject;
            RefreshWorldText();
        }

        void OnDestroy() => Loc.Changed -= RefreshWorldText;

        /// <summary>Colorea una pieza del salon; con alto contraste usa el color indicado en su lugar.</summary>
        public SpriteRenderer RegisterTint(SpriteRenderer r, Color contrast)
        {
            tints.Add((r, r.color, contrast));
            if (HighContrast) r.color = contrast;
            return r;
        }

        /// <summary>
        /// Si existe Resources/Art/&lt;name&gt;, la pieza se dibuja con ese sprite (ajustado a su caja actual); si no, queda la forma gris.
        /// Con alto contraste se vuelve a la forma plana, que es la que contrasta. Devuelve true si habia arte.
        /// </summary>
        public bool ApplyArt(SpriteRenderer r, string name, bool cover = false, Color? tint = null, Vector2? box = null, bool hide = false, Vector2? offset = null, bool flipX = false, bool stretch = false)
        {
            var sprite = Art.Get(name);
            if (sprite == null) return false;
            var size = box ?? new Vector2(r.transform.localScale.x, r.transform.localScale.y);   // caja del sprite (por defecto, la de la forma gris)
            var skin = new ArtSkin
            {
                r = r, plain = r.sprite, art = sprite,
                plainScale = r.transform.localScale,
                plainPos = r.transform.localPosition,
                artOffset = offset.HasValue ? (Vector3)offset.Value : Vector3.zero,
                artScale = stretch ? Art.Stretch(sprite, size) : cover ? Art.Cover(sprite, size) : Art.Fit(sprite, size),
                artColor = tint ?? Color.white,
                flipX = flipX,
                hide = hide
            };
            arts.Add(skin);
            ShowArt(skin);
            return true;
        }

        void ShowArt(ArtSkin a)
        {
            bool plain = HighContrast;
            if (a.hide) { a.r.enabled = plain; return; }
            a.r.transform.localPosition = plain ? a.plainPos : a.plainPos + a.artOffset;
            a.r.flipX = !plain && a.flipX;
            a.r.sprite = plain ? a.plain : a.art;
            a.r.transform.localScale = plain ? a.plainScale : a.artScale;
            if (!plain) a.r.color = a.artColor;
        }

        /// <summary>Aplica idioma y accesibilidad a lo que ya esta dibujado en el salon (se llama al cambiar un ajuste).</summary>
        public void RefreshWorldText()
        {
            bool letters = GameSession.Settings.letters;
            foreach (var (ing, label) in letterLabels)
            {
                label.text = Loc.Short(ing);
                label.gameObject.SetActive(letters);
            }
            RefreshBottles();
            if (catLabel != null) catLabel.text = Loc.T("scene.cat");
            if (catLabel != null) catLabel.gameObject.SetActive(!catHasArt || HighContrast);        // con arte, el gato no lleva rotulo
            if (trashLabel != null) trashLabel.gameObject.SetActive(!trashHasArt || HighContrast);
            foreach (var t in Tables)
            {
                if (t.brawlLabel != null) t.brawlLabel.text = Loc.T("scene.clean");
                if (t.candle != null) t.candle.SetActive(!t.Brawling && !HighContrast);
            }

            tints.RemoveAll(t => t.r == null);
            foreach (var t in tints) t.r.color = HighContrast ? t.contrast : t.normal;
            arts.RemoveAll(a => a.r == null);
            foreach (var a in arts) ShowArt(a);
            var cam = Camera.main;
            if (cam != null) cam.backgroundColor = HighContrast ? Color.black : new Color(0.08f, 0.06f, 0.05f);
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
            if (cam.GetComponent<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();   // sin oyente no suena nada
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

            ApplyArt(RegisterTint(Greybox.Rect("Suelo", root, W(500, 300), new Vector2(10f, 6f), new Color(0.24f, 0.17f, 0.12f), -50), Color.black), "salon_fondo", stretch: true);
            ApplyArt(RegisterTint(Greybox.Rect("Pared", root, W(500, layout.wallBottom / 2f), new Vector2(10f, L(layout.wallBottom)), new Color(0.15f, 0.11f, 0.09f), -49), new Color(0.2f, 0.2f, 0.2f)), "salon_fondo", hide: true);
            ApplyArt(RegisterTint(Greybox.Rect("Estanteria", root, W(ShelfRight / 2f, 300), new Vector2(L(ShelfRight), 6f), new Color(0.32f, 0.2f, 0.1f), -48), new Color(0.12f, 0.12f, 0.12f)), "salon_fondo", hide: true);
            ApplyArt(RegisterTint(Greybox.Rect("Barra", root, W(CounterRect.center.x, CounterRect.center.y), new Vector2(L(CounterRect.width), L(CounterRect.height)), new Color(0.5f, 0.33f, 0.18f), -40), new Color(1f, 0.9f, 0.3f)), "barra", box: new Vector2(L(80f), L(CounterRect.height)));   // la barra es muy estrecha: se ajusta a su largo
            ApplyArt(RegisterTint(Greybox.Rect("Chimenea", root, W(fireplace.x + fireplace.w / 2f, fireplace.y + fireplace.h / 2f), new Vector2(L(fireplace.w), L(fireplace.h)), new Color(0.55f, 0.2f, 0.1f), -40), new Color(1f, 0.4f, 0.1f)), "chimenea", box: new Vector2(L(128f), L(98f)));

            foreach (var ing in GameDatabase.Ingredients)
            {
                var bottle = Greybox.Circle("Botella_" + ing.id, root, ing.ShelfPosition, L(30), ing.Color, -30);
                bool hasArt = ApplyArt(bottle, "botella_" + ing.id, tint: Color.white, box: new Vector2(L(50f), L(50f)));
                var b = new Bottle { ing = ing, r = bottle, skin = hasArt ? arts[arts.Count - 1] : null };
                b.restPos = bottle.transform.localPosition;
                b.restScale = bottle.transform.localScale;
                b.glow = Greybox.Glow("Brillo_" + ing.id, root, ing.ShelfPosition, L(86f), new Color(1f, 0.85f, 0.35f, 0f), -31);
                var signPos = ing.ShelfPosition + Vector2.down * L(38f);
                b.signBack = Greybox.Rect("Cartel_" + ing.id, root, signPos, Vector2.one * SignScale, SignBack, -27);
                var signArt = Art.Sliced("cartel");
                if (signArt != null) { b.signBack.sprite = signArt; b.signBack.drawMode = SpriteDrawMode.Sliced; }
                b.sign = Greybox.Label("CartelTxt_" + ing.id, root, signPos, "", SignText, -26, 0.0225f);
                bottles.Add(b);
                var letter = Greybox.Label("Letras_" + ing.id, root, ing.ShelfPosition, ing.@short, Color.white, -28, 0.035f);
                Greybox.Circle("LetrasFondo", letter.transform, Vector2.zero, L(24f), new Color(0.05f, 0.03f, 0.02f, 0.85f), -29);   // chapa oscura: las letras se leen sobre cualquier botella
                letterLabels.Add((ing, letter));
            }
            RefreshBottles();

            trashHasArt = ApplyArt(Greybox.Circle("Basura", root, W(trash.x, trash.y), L(trash.radius * 2), new Color(0.35f, 0.38f, 0.42f), -30), "basura", box: new Vector2(L(46f), L(46f)));
            trashLabel = Greybox.Label("BasuraTxt", root, W(trash.x, trash.y), Loc.T("scene.trash"), Color.white, -29, 0.04f);
            ApplyArt(Greybox.Circle("VasoMezclador", root, W(mixing.x, mixing.y), L(mixing.radius * 2), new Color(0.85f, 0.9f, 0.95f, 0.8f), -30), "vaso_mezclador", box: new Vector2(L(36f), L(36f)));
            counterBadge = new GlassBadge(root, 0.3f, 24);

            catBody = Greybox.Circle("Gato", root, W(cat.x, cat.y), L(26), new Color(0.55f, 0.5f, 0.5f), -30);
            var catSpot = new GameObject("GatoVivo").transform;
            catSpot.SetParent(root, false);
            catSpot.localPosition = W(cat.x, cat.y + 22f) + new Vector2(0f, 0.42f);
            catRig = new CharacterRig(catSpot, "gato", catBody, -30, 0.7f, 0f);
            catHasArt = catRig.Valid;
            if (catHasArt) ApplyArt(catBody, "gato", hide: true);
            catLabel = Greybox.Label("GatoTxt", root, W(cat.x, cat.y), "", Color.black, -29, 0.025f);

            foreach (var s in layout.stools)
            {
                Stools.Add(new Stool { id = s.id, pos = new Vector2(s.x, s.y) });
                ApplyArt(RegisterTint(Greybox.Circle(s.id, root, W(s.x, s.y), L(30), new Color(0.6f, 0.4f, 0.25f), -35), new Color(1f, 0.9f, 0.3f)), "taburete", box: new Vector2(L(42f), L(42f)));
            }

            foreach (var t in layout.tables)
            {
                var table = new DiningTable { id = t.id, pos = new Vector2(t.x, t.y), radius = t.radius };
                for (int i = 0; i < t.seats; i++)
                {
                    float angle = (Mathf.PI * 2f * i) / t.seats - Mathf.PI / 4f;   // mismo reparto que state.js (Y hacia abajo)
                    var pos = table.pos + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (t.radius + 22f);
                    table.chairs.Add(new Chair { pos = pos });

                    // La silla mira hacia la mesa: arriba se ve de frente, abajo de espalda y a los lados de perfil (el arte de perfil mira a la derecha).
                    // Si falta alguna vista, se usa la de frente.
                    var rel = pos - table.pos;
                    bool above = rel.y < 0f;
                    bool sideways = Mathf.Abs(rel.x) > Mathf.Abs(rel.y) * 1.2f;
                    string chairArt = sideways ? "silla_lado" : above ? "silla" : "silla_espalda";
                    if (Art.Get(chairArt) == null) chairArt = "silla";
                    bool flip = sideways && rel.x > 0f && chairArt == "silla_lado";   // a la derecha de la mesa mira a la izquierda
                    int chairOrder = above ? -41 : -36;                               // detras de la mesa si esta arriba, delante si esta abajo
                    ApplyArt(RegisterTint(Greybox.Circle("Silla", root, W(pos.x, pos.y), L(24), new Color(0.45f, 0.3f, 0.2f), chairOrder), new Color(0.9f, 0.8f, 0.2f)),
                             chairArt, box: new Vector2(L(38f), L(38f)), flipX: flip);
                }
                ApplyArt(RegisterTint(Greybox.Circle(t.id, root, W(t.x, t.y), L(t.radius * 2), new Color(0.55f, 0.38f, 0.22f), -37), new Color(1f, 0.9f, 0.3f)), "mesa", box: new Vector2(L(104f), L(104f)), offset: new Vector2(0f, -L(15f)));   // el tablero queda centrado en la mesa (el sprite tiene patas debajo)
                table.brawlRing = Greybox.Circle("PeleaAro", root, W(t.x, t.y), L(t.radius * 2 + 24), new Color(0.94f, 0.27f, 0.27f, 0.6f), -38);
                table.brawlLabel = Greybox.Label("PeleaTxt", root, W(t.x, t.y - 62f), "", new Color(1f, 0.85f, 0.32f), 28, 0.042f);      // encima del barullo, no dentro
                Greybox.UseTitleFont(table.brawlLabel);
                Greybox.Outline(table.brawlLabel, new Color(0.17f, 0.08f, 0.04f), 0.018f);
                table.SetBrawling(false);
                Tables.Add(table);
            }

            // Luces, fuego y velas: el salon no esta nunca quieto
            var amb = Ambience.Create(root);
            foreach (float x in new[] { 327f, 587f, 820f }) amb.AddLight(W(x, 74f), 1.9f, 0.4f, -38);
            amb.AddFire(W(fireplace.x + fireplace.w / 2f - 2f, fireplace.y + fireplace.h / 2f + 26f), 0.34f, -39);
            amb.AddMotes(18, 14);
            foreach (var t in Tables) t.candle = amb.AddCandle(W(t.pos.x, t.pos.y - 6f), -36);
        }

        static readonly Color SignBack = Color.white, SignBackHot = new Color(1f, 0.82f, 0.4f);
        static readonly Color SignText = new Color(0.17f, 0.08f, 0.04f);
        const float SignScale = 0.3f;        // el cartel es un sprite de 9 cortes reducido: el contorno queda del mismo grosor que en los muebles

        /// <summary>Pone cada botella y su cartelito segun lo que se tenga: las no compradas se ven oscuras y llevan el precio.</summary>
        void RefreshBottles()
        {
            foreach (var b in bottles)
            {
                bool owned = Shop.OwnsIngredient(Owner, b.ing);
                if (b.skin != null) { b.skin.artColor = owned ? Color.white : new Color(0.35f, 0.35f, 0.35f); ShowArt(b.skin); }
                if (b.skin == null || HighContrast) b.r.color = owned ? b.ing.Color : Color.Lerp(b.ing.Color, Color.black, 0.65f);

                string text = owned ? Loc.Name(b.ing) : Loc.Name(b.ing) + " $" + Shop.IngredientPrice(b.ing);
                b.sign.text = text;
                b.sign.color = owned ? SignText : new Color(0.45f, 0.3f, 0.2f);
                float w = Mathf.Clamp(L(18f) + Greybox.Measure(b.sign).x, L(48f), L(122f));      // el cartel se ajusta al texto
                b.signBack.transform.localScale = new Vector3(SignScale, SignScale, 1f);
                b.signBack.size = new Vector2(w, L(19f)) / SignScale;
            }
        }

        void FlashBottle(IngredientDef ing)
        {
            foreach (var b in bottles) if (b.ing == ing) b.flash = 1f;
        }

        // Brillo y cartel resaltado al pasar el raton por una botella; un destello mas fuerte al pulsarla
        void UpdateBottleFx()
        {
            Vector2? mouseCanvas = null;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            var cam = Camera.main;
            if (Playing && Ui != null && !Ui.OverlayOpen && mouse != null && cam != null)
            {
                var sp = mouse.position.ReadValue();
                var w = cam.ScreenToWorldPoint(new Vector3(sp.x, sp.y, 0f));
                mouseCanvas = CanvasSpace.ToCanvas(new Vector2(w.x, w.y));
            }

            float dt = Time.unscaledDeltaTime;
            bool calm = GameSession.Settings.calm;
            foreach (var b in bottles)
            {
                bool over = mouseCanvas.HasValue && Mathf.Abs(mouseCanvas.Value.x - b.ing.x) < 40f
                            && mouseCanvas.Value.y > b.ing.y - 30f && mouseCanvas.Value.y < b.ing.y + 48f;   // la botella y su cartelito
                b.hover = Mathf.MoveTowards(b.hover, over ? 1f : 0f, dt * 8f);
                b.flash = Mathf.Max(0f, b.flash - dt * 2.5f);
                float pulse = calm ? 1f : 0.9f + 0.1f * Mathf.Sin(Time.time * 6f);
                float glow = Mathf.Max(b.hover * 0.6f * pulse, b.flash);
                b.glow.color = HighContrast ? new Color(1f, 1f, 0f, glow) : new Color(1f, 0.85f, 0.35f, glow);
                float size = L(86f) * (1f + 0.25f * b.flash);
                b.glow.transform.localScale = new Vector3(size, size, 1f);
                b.signBack.color = Color.Lerp(SignBack, SignBackHot, Mathf.Max(b.hover, b.flash));
                if (b.skin != null && !HighContrast)
                {
                    // La botella da un saltito al senalarla y se inclina para servir al pulsarla
                    float f = calm ? 0f : b.flash, h = calm ? 0f : b.hover;
                    b.r.transform.localPosition = b.restPos + new Vector3(0.1f * Mathf.Sin(f * Mathf.PI), 0.03f * h + 0.07f * Mathf.Sin(f * Mathf.PI), 0f);
                    b.r.transform.localRotation = Quaternion.Euler(0f, 0f, -34f * Mathf.Sin(f * Mathf.PI) + (h > 0f && f <= 0f ? Mathf.Sin(Time.time * 9f) * 3f * h : 0f));
                    b.r.transform.localScale = b.restScale * (1f + 0.07f * h);
                }
                else { b.r.transform.localRotation = Quaternion.identity; }
            }
        }

        // ---------------------------------------------------------------- bucle

        void Update()
        {
            counterBadge.Set(CounterGlass, W(mixing.x, mixing.y - 34f), hideEmpty: true);
            if (catHasArt)
            {
                catRig.SetMood(catWake > 0f ? Mood.Happy : Mood.Normal);
                if (Phase != SalonPhase.Paused) catRig.TickIdle(Mathf.Min(Time.deltaTime, 0.05f));
            }
            UpdateBottleFx();
            if (catWake > 0f) catWake -= Time.deltaTime;
            if (!catHasArt || HighContrast) catBody.color = catWake > 0f ? new Color(0.98f, 0.66f, 0.83f) : new Color(0.55f, 0.5f, 0.5f);   // con arte no se tiñe

            if (tapMarker != null && tapMarker.gameObject.activeSelf)
            {
                float pulse = GameSession.Settings.calm ? 0.32f : 0.3f + 0.05f * Mathf.Sin(Time.time * 8f);   // sin pulso si se reduce el movimiento
                tapMarker.transform.localScale = new Vector3(pulse, pulse, 1f);
            }

            if (HandleGlobalKeys()) return;

            if (!Playing)
            {
                HandleMenuKeys();
                return;
            }

            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (GameInput.Bell()) ActivateCalmBell();

            if (!noClock) TimeLeft = Mathf.Max(0f, TimeLeft - dt);
            var status = GameRules.EvaluateNight(TimeLeft, Money, Night.quota, noClock);
            if (status == GameRules.NightStatus.Passed) { FinishNight(); return; }
            if (status == GameRules.NightStatus.FailedQuota)
            {
                EndGame(Loc.T("gameover.quota", ("n", night), ("money", Money), ("quota", Night.quota.ToString("0"))));
                return;
            }

            spawnTimer -= dt;
            if (spawnTimer <= 0f)
            {
                SpawnCustomerOrGroup();
                spawnTimer = GameRules.NextSpawnDelay(Night, rng);
            }

            foreach (var t in Tables)
                if (t.Brawling && (brawlFx -= dt / Mathf.Max(1, Tables.Count(b => b.Brawling))) <= 0f) { brawlFx = 0.055f; Fx.Brawl(W(t.pos.x, t.pos.y)); }
        }
        float brawlFx;

        readonly List<OrderBubble> bubbles = new List<OrderBubble>();
        readonly List<Rect> faces = new List<Rect>();

        // Los globos se colocan todos a la vez, ya con los clientes en su sitio, para que no se pisen
        void ArrangeBubbles()
        {
            bubbles.Clear();
            faces.Clear();
            foreach (var c in Customers)
            {
                if (c.State == CustomerState.Seated) faces.Add(c.FaceRect);
                if (c.Bubble != null && c.Bubble.Visible) bubbles.Add(c.Bubble);
            }
            var area = Rect.MinMaxRect(W(ShelfRight + 6f, 0f).x, W(0f, Ui != null && Ui.HintVisible ? 580f : 594f).y, W(994f, 0f).x, W(0f, 52f).y);
            OrderBubble.Arrange(bubbles, faces, area, Player.Body, Time.deltaTime);
        }

        /// <summary>Si alguien de pie en p queda detras de una mesa (se dibuja por detras del tablero).</summary>
        public bool BehindTable(Vector2 p)
        {
            foreach (var t in Tables)
                if (Mathf.Abs(p.x - t.pos.x) < t.radius + 26f && p.y < t.pos.y - 24f && p.y > t.pos.y - 112f) return true;
            return false;
        }

        void LateUpdate()
        {
            ArrangeBubbles();
            // Salon de 10x6 unidades siempre completo en pantalla, sea cual sea la proporcion de la ventana
            var cam = Camera.main;
            if (cam == null) return;
            float halfH = L(CanvasSpace.Height) / 2f;
            float halfW = L(CanvasSpace.Width) / 2f;
            cam.orthographicSize = Mathf.Max(halfH, halfW / Mathf.Max(0.1f, cam.aspect));
        }

        // ---------------------------------------------------------------- flujo entre pantallas (flow.js)

        /// <summary>
        /// Pausa (Esc, P, Start o B), recetario (R o Y) y navegacion por las ventanas abiertas.
        /// Devuelve true si consumio la entrada de este fotograma.
        /// </summary>
        bool HandleGlobalKeys()
        {
            bool back = GameInput.Back(), book = GameInput.Book(), shop = GameInput.Workshop(), market = GameInput.Market();

            if (Ui.OverlayOpen)
            {
                if (back || book || shop || market) Ui.CloseOverlay();
                else NavigateUi();
                return true;                                  // con una ventana abierta no se procesa nada mas
            }
            switch (Phase)
            {
                case SalonPhase.Playing:
                    if (back) { TogglePause(); return true; }
                    if (book) { Phase = SalonPhase.Paused; Ui.ShowBook(true); return true; }
                    if (shop) { Phase = SalonPhase.Paused; Ui.ShowWorkshop(true); return true; }
                    if (market) { Phase = SalonPhase.Paused; Ui.ShowMarket(true); return true; }
                    break;
                case SalonPhase.Paused:
                    if (back) { TogglePause(); return true; }
                    if (book) { Ui.ShowBook(false); return true; }
                    if (shop) { Ui.ShowWorkshop(false); return true; }
                    if (market) { Ui.ShowMarket(false); return true; }
                    break;
                case SalonPhase.Menu:
                    if (book) { Ui.ShowBook(false); return true; }
                    break;
                case SalonPhase.Intro:
                    if (book) { Ui.ShowBook(false); return true; }
                    if (shop) { Ui.ShowWorkshop(false); return true; }
                    if (market) { Ui.ShowMarket(false); return true; }
                    break;
            }
            return false;
        }

        public void TogglePause()
        {
            if (Phase == SalonPhase.Playing) Phase = SalonPhase.Paused;
            else if (Phase == SalonPhase.Paused) Phase = SalonPhase.Playing;
        }

        /// <summary>Partida nueva: siempre desde la noche 1, con las mejoras conservadas de partidas anteriores.</summary>
        public void ContinueRun() => StartRun(1);

        // Flechas, cruceta y Enter/Espacio/A mueven y aceptan sobre la pantalla actual (sin raton)
        void NavigateUi()
        {
            if (GameInput.NavUp()) Ui.Navigate(0, -1);
            else if (GameInput.NavDown()) Ui.Navigate(0, 1);
            else if (GameInput.NavLeft()) Ui.Navigate(-1, 0);
            else if (GameInput.NavRight()) Ui.Navigate(1, 0);
            else if (GameInput.Confirm()) Ui.Activate();
        }

        // Atajos directos de cada pantalla (ademas de la navegacion)
        void HandleMenuKeys()
        {
            NavigateUi();
            switch (Phase)
            {
                case SalonPhase.Menu:
                    break;
                case SalonPhase.Upgrade:
                    for (int i = 0; i < upgradeChoices.Count; i++)
                        if (GameInput.Digit(i + 1)) BuyOffer(i);
                    break;
                case SalonPhase.Victory:
                case SalonPhase.GameOver:
                    if (GameInput.MenuShortcut()) GoToMenu();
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

        public void StartRun(int level)
        {
            GameSession.Run = GameSession.NewRunState();
            GameSession.Run.Night = level;
            ReloadAs(SalonPhase.Intro);
        }

        public void BeginNight()
        {
            SoundEvents.Play(SoundEvent.Bell, 1080f);
            Phase = SalonPhase.Playing;
        }

        /// <summary>Cierra el juego. En el editor detiene Play Mode; en WebGL no hay nada que cerrar (el boton se oculta).</summary>
        public static bool CanQuit => Application.platform != RuntimePlatform.WebGLPlayer;

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void GoToMenu()
        {
            GameSession.Run = new RunState();
            ReloadAs(SalonPhase.Menu);
        }

        // ---------------------------------------------------------------- tienda entre noches (Shop)

        readonly HashSet<int> boughtOffers = new HashSet<int>();
        int rerolls;

        public int Wallet => GameSession.Run.Wallet;
        public bool IsBought(int index) => boughtOffers.Contains(index);
        public int RerollCost => Shop.RerollCost(rerolls);

        public void OpenUpgrades()
        {
            rerolls = 0;
            boughtOffers.Clear();
            upgradeChoices = Shop.Offers(GameSession.Run, rng);
            SoundEvents.Play(SoundEvent.Bell, 1320f);
            Ui?.ForgetShopSelection();
            Phase = SalonPhase.Upgrade;
        }

        /// <summary>Compra la mejora grande de la oferta 'index' si hay oro y no se compro ya.</summary>
        public void BuyOffer(int index)
        {
            if (index < 0 || index >= upgradeChoices.Count || boughtOffers.Contains(index)) return;
            if (!Shop.BuyUpgrade(GameSession.Run, upgradeChoices[index].id)) { SoundEvents.Play(SoundEvent.Trash); return; }
            boughtOffers.Add(index);
            SyncFromRun();
            GameSession.SaveMeta();
            SoundEvents.Play(SoundEvent.Coins);
            Ui.ShowPhase();
        }

        /// <summary>Cambia las ofertas por otras (las ya compradas se pierden de vista) pagando el reroll.</summary>
        public void Reroll()
        {
            if (!Shop.TryReroll(GameSession.Run, rerolls)) { SoundEvents.Play(SoundEvent.Trash); return; }
            rerolls++;
            boughtOffers.Clear();
            upgradeChoices = Shop.Offers(GameSession.Run, rng);
            SoundEvents.Play(SoundEvent.Bell, 1320f);
            Ui.ShowPhase();
        }

        public void BuyStat(WorkshopStat stat)
        {
            if (!Shop.BuyStat(GameSession.Run, stat)) { SoundEvents.Play(SoundEvent.Trash); return; }
            SoundEvents.Play(SoundEvent.Coins);
            SyncFromRun();                       // el efecto vale ya, aunque la noche este en curso
            GameSession.SaveMeta();
        }

        // Vuelve a leer de la partida los valores que cambian con las compras
        void SyncFromRun()
        {
            var run = GameSession.Run;
            playerSpeed = BaseSpeed * run.SpeedMult;
            tipMultiplier = run.TipMult;
            PatienceDecayMult = run.PatienceDecayMult;
            penaltyMult = run.PenaltyMult;
        }

        public void BuyIngredient(IngredientDef ing)
        {
            if (!Shop.BuyIngredient(GameSession.Run, ing)) { SoundEvents.Play(SoundEvent.Trash); return; }
            GameSession.SaveMeta();
            SoundEvents.Play(SoundEvent.Coins);
            RefreshBottles();
        }

        public void BuyRecipe(RecipeDef recipe)
        {
            if (!Shop.BuyRecipe(GameSession.Run, recipe)) { SoundEvents.Play(SoundEvent.Trash); return; }
            GameSession.SaveMeta();
            SoundEvents.Play(SoundEvent.Coins);
        }

        public bool OwnsRecipe(RecipeDef r) => Shop.OwnsRecipe(Owner, r);

        /// <summary>Sale de la tienda hacia la intro de la noche siguiente.</summary>
        public void ContinueFromShop()
        {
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
            GameSession.Progress.RecordBest(night);          // modo infinito: la partida solo acaba al perder
            GameSession.SaveProgress();
            Debug.Log($"[Balance] noche {night}: ganado {Money} / cuota {Night.quota} ({Stars} est.), para el jugador {Kept}, servidos {Served}, oro gastable {GameSession.Run.Wallet}");
            OpenUpgrades();
        }

        void EndGame(string reason)
        {
            EndMessage = reason;
            GameSession.Progress.runs++;                     // las mejoras ya se guardaron al comprarlas
            GameSession.SaveProgress();
            Debug.Log($"[Balance] fin en la noche {night}: ganado {Money} / cuota {Night.quota}, servidos {Served}");
            SoundEvents.Play(SoundEvent.Brawl);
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
            var recipe = GameRules.PickRecipe(Shop.OwnedRecipes(GameSession.Run), rng);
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

            Greybox.Float(Loc.T("float.brawl", ("penalty", Night.brawlPenalty.ToString("0"))), table.pos + Vector2.down * 45f, new Color(0.94f, 0.27f, 0.27f));
            SoundEvents.Play(SoundEvent.Brawl);
            AddReputation(-Night.brawlPenalty, "gameover.brawls");
        }

        public void AddReputation(float delta, string zeroReasonKey = "gameover.reason.default")
        {
            if (delta < 0f) delta *= penaltyMult;          // mejora «Mano firme» del taller
            Reputation = Mathf.Clamp(Reputation + delta, 0f, GameRules.MaxReputation);
            if (Reputation <= 0f && Playing) EndGame(Loc.T(zeroReasonKey));
        }

        /// <summary>Campana de calma (tecla Q): apaga las peleas y restaura la paciencia de todos los sentados.</summary>
        public void ActivateCalmBell()
        {
            if (bellCharges <= 0 || !Playing) return;
            bellCharges--;
            foreach (var t in Tables) if (t.Brawling) t.SetBrawling(false);
            foreach (var c in Customers) if (c.State == CustomerState.Seated) { c.RestorePatience(); Fx.Sparkles(c.Head, 3); }
            Greybox.Float(Loc.T("float.bell"), Player.Pos + Vector2.up * 35f, new Color(0.99f, 0.88f, 0.28f));
            SoundEvents.Play(SoundEvent.Bell, 1400f);
        }

        // ---------------------------------------------------------------- clic o toque en el salon

        SpriteRenderer tapMarker;
        Sprite tapMarkerArt;

        /// <summary>
        /// Si el jugador puede estar en p. ResolveCollisions no empuja un centro que cae justo en el centro de una mesa o dentro de la
        /// barra o la chimenea (igual que la web), asi que esos puntos se descartan aparte: si no, quedarian como islas «pisables».
        /// </summary>
        public bool IsWalkable(Vector2 p)
        {
            if ((ResolveCollisions(p, PlayerController.Radius) - p).sqrMagnitude >= 1f) return false;
            foreach (var t in Tables)
                if (Vector2.Distance(p, t.pos) < t.radius + PlayerController.Radius - 1f) return false;
            if (!canCrossCounter && CounterRect.Contains(p)) return false;
            return !new Rect(fireplace.x, fireplace.y, fireplace.w, fireplace.h).Contains(p);
        }

        const float CustomerRadius = 12f;

        /// <summary>
        /// Camino de un cliente: rodea mesas, sillas y taburetes ajenos, la barra y la chimenea (nunca los atraviesa).
        /// <paramref name="seat"/> es su asiento: el entorno de su propia silla o taburete si se puede pisar. Null si no hay camino.
        /// </summary>
        public List<Vector2> CustomerRoute(Vector2 from, Vector2 to, Vector2 seat)
        {
            bool Ok(Vector2 p)
            {
                if (Vector2.Distance(p, seat) < 24f) return true;
                if ((ResolveCollisions(p, CustomerRadius) - p).sqrMagnitude >= 1f) return false;
                foreach (var t in Tables)
                {
                    if (Vector2.Distance(p, t.pos) < t.radius + CustomerRadius - 1f) return false;
                    foreach (var c in t.chairs) if (Vector2.Distance(p, c.pos) < 16f) return false;
                }
                foreach (var s in Stools) if (Vector2.Distance(p, s.pos) < 16f) return false;
                // La barra se rodea siempre, aunque el tabernero tenga la mejora de cruzarla
                var counter = new Rect(CounterRect.x - CustomerRadius, CounterRect.y - CustomerRadius, CounterRect.width + 2f * CustomerRadius, CounterRect.height + 2f * CustomerRadius);
                return !counter.Contains(p);
            }
            return GridPath.Find(from, to, Ok, CanvasSpace.Width, CanvasSpace.Height);
        }

        /// <summary>Clic o toque en pantalla (pixeles de pantalla): camina hasta ese punto o, si hay algo ahi, va a usarlo.</summary>
        public void ScreenTap(Vector2 screenPos, bool drag)
        {
            var cam = Camera.main;
            if (cam == null || !Playing) return;
            var world = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
            WorldTap(CanvasSpace.ToCanvas(new Vector2(world.x, world.y)), drag);
        }

        /// <summary>Con drag (dedo o raton arrastrando) solo se camina hacia el punto, sin usar objetos.</summary>
        public void WorldTap(Vector2 canvasPos, bool drag)
        {
            if (!Playing) return;
            canvasPos = new Vector2(Mathf.Clamp(canvasPos.x, 0f, CanvasSpace.Width), Mathf.Clamp(canvasPos.y, 0f, CanvasSpace.Height));
            if (!drag) foreach (var b in bottles) if (Mathf.Abs(canvasPos.x - b.ing.x) < 40f && canvasPos.y > b.ing.y - 30f && canvasPos.y < b.ing.y + 48f) b.flash = 1f;
            var target = drag ? null : FindTapTarget(canvasPos);
            var goal = target != null ? target.goal : canvasPos;
            var path = GridPath.Find(Player.Pos, goal, IsWalkable, CanvasSpace.Width, CanvasSpace.Height);
            if (path == null || path.Count == 0) return;
            Player.WalkTo(path, target);
            ShowTapMarker(path[path.Count - 1]);
        }

        // Lo que se puede tocar y el area de toque de cada cosa. Mismos alcances que TryInteract (teclado)
        PlayerController.WalkTarget FindTapTarget(Vector2 tap)
        {
            PlayerController.WalkTarget best = null;
            float bestScore = float.MaxValue;
            void Consider(Vector2 at, float tapRadius, Vector2 goal, Func<Vector2, bool> inReach, Func<bool> use)
            {
                float score = Vector2.Distance(tap, at) / tapRadius;
                if (score > 1f || score >= bestScore) return;
                bestScore = score;
                best = new PlayerController.WalkTarget { goal = goal, inReach = inReach, use = use };
            }

            foreach (var ing in GameDatabase.Ingredients)
            {
                var b = ing;
                Consider(new Vector2(b.x, b.y), 28f, new Vector2(ShelfRight + PlayerController.Radius + 6f, b.y),
                    p => p.x < 178f && Mathf.Abs(p.y - b.y) < 38f, () => PickBottle(b));
            }
            var trashPos = new Vector2(trash.x, trash.y);
            Consider(trashPos, trash.radius + 26f, trashPos, p => Vector2.Distance(p, trashPos) < 60f, UseTrash);
            var mixPos = new Vector2(mixing.x, mixing.y);
            Consider(mixPos, mixing.radius + 26f, mixPos, p => Vector2.Distance(p, mixPos) < 58f, UseMixingGlass);
            var catPos = new Vector2(cat.x, cat.y);
            Consider(catPos, 34f, catPos, p => Vector2.Distance(p, catPos) < 60f, PetCat);
            foreach (var s in Stools) { var st = s; Consider(st.pos, 32f, st.pos, p => Vector2.Distance(p, st.pos) < 125f, () => UseStool(st)); }
            foreach (var t in Tables) { var tb = t; Consider(tb.pos, tb.radius + 36f, tb.pos, p => Vector2.Distance(p, tb.pos) < tb.radius + 58f, () => UseTable(tb)); }
            return best;
        }

        void ShowTapMarker(Vector2 canvasPos)
        {
            if (tapMarker == null)
            {
                tapMarker = Greybox.Circle("MarcaToque", transform, Vector2.zero, 0.32f, new Color(1f, 0.85f, 0.3f, 0.55f), -20);
                tapMarker.sortingOrder = -20;
                tapMarkerArt = Art.Get("marca");
                if (tapMarkerArt != null) tapMarker.sprite = tapMarkerArt;
            }
            tapMarker.transform.position = CanvasSpace.ToWorld(canvasPos.x, canvasPos.y);
            tapMarker.color = HighContrast || tapMarkerArt != null ? Color.white : new Color(1f, 0.85f, 0.3f, 0.55f);
            tapMarker.gameObject.SetActive(true);
        }

        public void HideTapMarker() { if (tapMarker != null) tapMarker.gameObject.SetActive(false); }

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
            Player.Act(Gesture.Pet, new Vector2(cat.x, cat.y), 0.9f);
            if (catHasArt) catRig.Hop(0.3f, 26f);
            Fx.Hearts(W(cat.x, cat.y - 22f), 6);
            Greybox.Float(Loc.T("float.purr"), new Vector2(cat.x, cat.y - 30f), new Color(0.98f, 0.66f, 0.83f));
            SoundEvents.Play(SoundEvent.Meow);
            return true;
        }

        bool PickBottle(IngredientDef ing)
        {
            var hands = Player.Hands;
            var above = Player.Pos + Vector2.up * 38f;

            FlashBottle(ing);
            Player.Act(Gesture.Reach, new Vector2(ing.x, ing.y), 0.5f);
            if (!Shop.OwnsIngredient(GameSession.Run, ing))
            {
                Greybox.Float(Loc.T("float.notOwned", ("name", Loc.Name(ing)), ("price", Shop.IngredientPrice(ing))), above, new Color(0.8f, 0.85f, 0.9f));
                return true;
            }
            var owned = Shop.OwnedRecipes(GameSession.Run);

            if (hands.Count > 0 && GameRules.CanAddIngredient(hands[hands.Count - 1], ing.id, owned))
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
            if (GameRules.CanAddIngredient(CounterGlass, ing.id, owned))
            {
                CounterGlass.Add(ing.id);
                Greybox.Float(Loc.T("float.addedBar", ("name", Loc.Name(ing))), new Vector2(mixing.x, mixing.y - 25f), ing.Color);
                SoundEvents.Play(SoundEvent.Pour, ing.pitch);
                return true;
            }
            Greybox.Float(Loc.T("float.full"), above, new Color(0.97f, 0.53f, 0.53f));
            return true;
        }

        void Announce(List<string> glass, IngredientDef ing, Vector2 at)
        {
            var match = GameRules.IdentifyDrink(glass);
            Greybox.Float(match != null ? Loc.T("float.discovered", ("name", Loc.Name(match))) : Loc.T("float.added", ("name", Loc.Name(ing))), at, ing.Color);
            SoundEvents.Play(SoundEvent.Pour, ing.pitch);
            Fx.Drops(ing.ShelfPosition + new Vector2(0.24f, 0.12f), Player.Hand, ing.Color);
            if (match != null) Fx.Sparkles(Player.Body + new Vector2(0f, 0.7f), 6);
        }

        bool UseTrash()
        {
            var at = new Vector2(trash.x, trash.y - 20f);
            if (Player.Hands.Count > 0 || CounterGlass.Count > 0) Player.Act(Gesture.Serve, new Vector2(trash.x, trash.y), 0.4f);
            if (Player.Hands.Count > 0)
            {
                Player.Hands.RemoveAt(Player.Hands.Count - 1);
                Greybox.Float(Loc.T("float.discarded"), at, new Color(0.8f, 0.84f, 0.88f));
                SoundEvents.Play(SoundEvent.Trash);
                return true;
            }
            if (CounterGlass.Count > 0)
            {
                CounterGlass.Clear();
                Greybox.Float(Loc.T("float.emptied"), at, new Color(0.8f, 0.84f, 0.88f));
                SoundEvents.Play(SoundEvent.Trash);
                return true;
            }
            return false;
        }

        bool UseMixingGlass()
        {
            var hands = Player.Hands;
            var at = new Vector2(mixing.x, mixing.y - 22f);
            if (CounterGlass.Count > 0 || hands.Count > 0) Player.Act(Gesture.Serve, new Vector2(mixing.x, mixing.y), 0.4f);
            if (CounterGlass.Count > 0 && hands.Count < maxHands)
            {
                hands.Add(new List<string>(CounterGlass));
                CounterGlass.Clear();
                Greybox.Float(Loc.T("float.picked"), at, new Color(0.99f, 0.9f, 0.54f));
                SoundEvents.Play(SoundEvent.Pour, 660f);
                return true;
            }
            if (hands.Count > 0 && CounterGlass.Count == 0)
            {
                CounterGlass.AddRange(hands[hands.Count - 1]);
                hands.RemoveAt(hands.Count - 1);
                Greybox.Float(Loc.T("float.onBar"), at, new Color(0.89f, 0.91f, 0.94f));
                SoundEvents.Play(SoundEvent.Pour, 480f);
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
                Player.Act(Gesture.Serve, t.pos, 0.4f);
                Fx.Sparkles(W(t.pos.x, t.pos.y), 10, 0.45f);
                Greybox.Float(Loc.T("float.cleaned"), t.pos + Vector2.down * 30f, new Color(0.29f, 0.87f, 0.5f));
                SoundEvents.Play(SoundEvent.Bell, 880f);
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
                Player.Act(Gesture.Serve, c.Pos, 0.45f);
                Fx.Fly(RecipeIcons.GetSprite(c.Recipe), Player.Hand, c.Head - new Vector2(0f, 0.35f), 0.32f, null);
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
            bool owed = QuotaLeft > 0;
            Money += earned;                       // oro de esta noche (cuota)
            Served++;
            GameSession.Run.Money += earned;       // oro total de la partida
            int mine = Mathf.Max(0, GameRules.KeptGold(Money, Night.quota, noClock) - Kept);      // lo primero que se gana paga la cuota del local
            Kept += mine;
            GameSession.Run.Wallet += mine;        // oro gastable en la tienda
            GameSession.Run.TotalServed++;
            Greybox.Float($"+${earned} {Loc.Name(c.Recipe)}", c.Pos + Vector2.up * 32f, new Color(0.99f, 0.88f, 0.28f));
            SoundEvents.Play(SoundEvent.Coins);
            if (owed && QuotaLeft == 0) Greybox.Float(Loc.T("float.quotaPaid"), new Vector2(CanvasSpace.Width / 2f, 110f), new Color(0.55f, 0.95f, 0.6f));
            c.LeaveHappy();
            AddReputation(GameRules.ReputationPerServe);
        }

        // ---------------------------------------------------------------- textos y HUD

        public string GlassText(List<string> glass)
            => "[" + string.Join("+", glass.Select(Loc.ShortById)) + "]";

        public string IngredientText(RecipeDef r)
            => string.Join("+", r.ingredients.Select(Loc.ShortById));
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UIElements;
using Cantina.Data;
using Cantina.Rules;

namespace Cantina.Game
{
    /// <summary>
    /// Interfaz de la partida con UI Toolkit, construida por codigo (estilos en Resources/UI/cantina.uss):
    /// HUD, menu de noches, intro, mejoras, pausa, victoria, fin de partida, recetario y ajustes.
    /// Todos los textos salen de Loc (es/en). Se maneja con raton, teclado o mando: cada pantalla registra sus
    /// botones en una lista de navegacion y SalonController le pasa flechas, cruceta y aceptar.
    /// Solo dibuja y avisa a SalonController; las reglas no viven aqui.
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        class NavItem { public VisualElement element; public Action activate, left, right; }

        class NavList
        {
            public readonly List<NavItem> items = new List<NavItem>();
            public int index;
            public NavItem Current => index >= 0 && index < items.Count ? items[index] : null;

            public void Clear() { items.Clear(); index = 0; }

            public void Select(int i, bool scroll = true)
            {
                if (i < 0 || i >= items.Count) return;
                Current?.element.RemoveFromClassList("selected");
                index = i;
                Current.element.AddToClassList("selected");
                Announcer.Say(Spoken(Current.element));
                if (scroll) Current.element.GetFirstAncestorOfType<ScrollView>()?.ScrollTo(Current.element);   // que se vea con teclado o mando; el raton no desplaza
            }

            // Texto que leeria un lector de pantalla para el elemento elegido: el del boton o el de sus etiquetas
            static string Spoken(VisualElement e)
            {
                if (e is Button b && !string.IsNullOrEmpty(b.text)) return b.text;
                var parts = new List<string>();
                e.Query<Label>().ForEach(l => { if (!string.IsNullOrEmpty(l.text)) parts.Add(l.text); });
                return string.Join(". ", parts);
            }

            public void Move(int step)
            {
                if (items.Count == 0 || step == 0) return;
                int i = index;
                for (int tries = 0; tries < items.Count; tries++)
                {
                    i = (i + step + items.Count) % items.Count;
                    if (items[i].element.enabledSelf) { Select(i); return; }
                }
            }
        }

        SalonController salon;
        PanelSettings panelSettings;
        VisualElement root, hud, screenHost, overlayHost, urgentList;
        VisualElement goldFill, repFill, touchLayer, bellBtn, bellBox;
        readonly List<VisualElement> goldStars = new List<VisualElement>();
        readonly List<VisualElement> screenButtons = new List<VisualElement>();
        int tapPointer = -1;
        Vector2 lastDragPos;
        float lastDragTime;
        Label nightLbl, clockLbl, goldLbl, repLbl, bellLbl, hint, caption, tickQuota, tickStar2;

        ScrollView bookScroll;
        string urgentSignature = "";
        bool bookResumesPlay;
        bool settingsOpen;
        float captionTimer, hintTime;
        const float HintSeconds = 15f;
        public bool HintVisible => hint != null && salon.Phase == SalonPhase.Playing && hint.resolvedStyle.display == DisplayStyle.Flex;

        readonly NavList screenNav = new NavList();
        readonly NavList overlayNav = new NavList();
        NavList building;                                       // lista a la que se registran los botones al construir

        public bool OverlayOpen => overlayHost != null && overlayHost.childCount > 0;
        static GameSettings Settings => GameSession.Settings;

        // ---------------------------------------------------------------- arranque

        public void Init(SalonController owner)
        {
            salon = owner;
            EnsureEventSystem();

            panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
            panelSettings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panelSettings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panelSettings.match = 0.5f;
            panelSettings.sortingOrder = 10;
            panelSettings.themeStyleSheet = ScriptableObject.CreateInstance<ThemeStyleSheet>();   // vacio: los estilos son los propios
            ApplyScale();

            // El documento se activa con sus ajustes ya puestos para que rootVisualElement exista de inmediato
            var go = new GameObject("UIDocument");
            go.transform.SetParent(transform, false);
            go.SetActive(false);
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = panelSettings;
            go.SetActive(true);

            root = doc.rootVisualElement;
            root.AddToClassList("root");
            var sheet = Resources.Load<StyleSheet>("UI/cantina");
            if (sheet != null) root.styleSheets.Add(sheet);
            else Debug.LogWarning("[Cantina] Falta Resources/UI/cantina.uss");
            // La letra de leer es Inter y la de titulos Bangers (clases en el .uss); si faltaran, la de Unity
            root.style.unityFontDefinition = FontDefinition.FromFont(ReadingFont());
            ApplyClasses();

            BuildTouchZone();                  // antes que el HUD: la zona ocupa toda la pantalla y no debe tapar sus botones
            BuildHud();
            BuildTouchButtons();
            hint = Lbl("", "hint", root);
            hint.pickingMode = PickingMode.Ignore;
            caption = Lbl("", "caption", root);
            caption.pickingMode = PickingMode.Ignore;
            screenHost = Layer(root);
            overlayHost = Layer(root);

            Loc.Changed += OnLanguageChanged;
            SoundEvents.Played += OnSound;
            ShowPhase();
        }

        void OnDestroy()
        {
            Loc.Changed -= OnLanguageChanged;
            SoundEvents.Played -= OnSound;
        }

        static Font ReadingFont()
        {
            var f = Resources.Load<Font>("Fonts/Inter-SemiBold");
            return f != null ? f : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        // Tamano del texto: se reduce la resolucion de referencia, asi todo el UI crece a la vez
        void ApplyScale()
        {
            float scale = Settings.TextScale;
            panelSettings.referenceResolution = new Vector2Int(Mathf.RoundToInt(1000f / scale), Mathf.RoundToInt(600f / scale));
        }

        void ApplyClasses()
        {
            root.EnableInClassList("hc", Settings.highContrast);
            root.EnableInClassList("calm", Settings.calm);
        }

        float ViewHeight => 600f / Settings.TextScale;

        // ---------------------------------------------------------------- helpers

        static VisualElement El(string classes, VisualElement parent = null)
        {
            var e = new VisualElement();
            foreach (var c in classes.Split(' ')) e.AddToClassList(c);
            parent?.Add(e);
            return e;
        }

        static Label Lbl(string text, string classes, VisualElement parent = null)
        {
            var l = new Label(text);
            foreach (var c in classes.Split(' ')) if (c.Length > 0) l.AddToClassList(c);
            parent?.Add(l);
            return l;
        }

        static Label Ignore(Label l) { l.pickingMode = PickingMode.Ignore; return l; }

        // focusable = false: el teclado y el mando los gestiona el juego (lista de navegacion); asi un boton con foco no se activa dos veces
        static Button Btn(string text, string classes, Action click, VisualElement parent = null)
        {
            var b = new Button(click) { text = text, focusable = false };
            foreach (var c in classes.Split(' ')) b.AddToClassList(c);
            parent?.Add(b);
            return b;
        }

        /// <summary>Boton que ademas se puede elegir con flechas/cruceta y aceptar con Enter/Espacio/A.</summary>
        Button NavBtn(string text, string classes, Action click, VisualElement parent, bool isDefault = false, Action left = null, Action right = null)
        {
            var b = Btn(text, classes, click, parent);
            var list = building;
            var item = new NavItem { element = b, activate = click, left = left, right = right };
            list.items.Add(item);
            b.RegisterCallback<PointerEnterEvent>(_ => { if (b.enabledSelf) list.Select(list.items.IndexOf(item), false); });
            if (isDefault || list.items.Count == 1) list.Select(list.items.Count - 1);   // el primero queda elegido salvo que otro sea el predeterminado
            return b;
        }

        static VisualElement Layer(VisualElement parent)
        {
            var l = El("layer", parent);
            l.pickingMode = PickingMode.Ignore;
            return l;
        }

        static VisualElement Panel(VisualElement host, string extra = "", string scrimExtra = "")
        {
            var scrim = El(("scrim " + scrimExtra).Trim(), host);
            return El("panel " + extra, scrim);
        }

        static void Stars(int count, VisualElement parent)
        {
            var row = El("stars", parent);
            for (int i = 0; i < 3; i++)
            {
                var pip = El(i < count ? "pip on" : "pip", row);
                if (i == 1) pip.AddToClassList("mid");
                if (Settings.calm) { pip.AddToClassList("in"); continue; }
                pip.schedule.Execute(() => pip.AddToClassList("in")).StartingIn(180 + 220 * i);       // caen una a una
            }
        }

        static void Stat(string label, string value, VisualElement parent, string icon = null)
        {
            var box = El("stat", parent);
            if (icon != null) El("stat-icon ico-" + icon, box);
            var text = El("stat-text", box);
            Lbl(label, "stat-label", text);
            Lbl(value, "stat-value", text);
        }

        /// <summary>Medallon con la cara de un personaje ("jugador" o el id de un tipo de cliente).</summary>
        static VisualElement Portrait(string id, string classes, VisualElement parent)
        {
            var e = El("portrait " + classes, parent);
            e.pickingMode = PickingMode.Ignore;
            var tex = UiArt("retrato_" + (id == "jugador" || id == "gato" ? id : "cliente_" + id));
            if (tex != null) e.style.backgroundImage = new StyleBackground(tex);
            return e;
        }

        // Fila de caras de todo el reparto, con el tabernero en el centro
        static void Cast(VisualElement parent)
        {
            var row = El("cast", parent);
            var types = GameDatabase.CustomerTypes;
            for (int i = 0; i < types.Count; i++)
            {
                if (i == types.Count / 2) Portrait("jugador", "big", row);
                Portrait(types[i].id, "", row);
            }
        }

        // Titulo de una ventana, en su cinta
        static void Title(string text, VisualElement panel) => Lbl(text, "title", panel);

        static void Set(Label l, string text) { if (l.text != text) l.text = text; }

        static string OnOff(bool v) => Loc.T(v ? "settings.value.on" : "settings.value.off");

        // ---------------------------------------------------------------- navegacion (teclado y mando)

        public void Navigate(int dx, int dy)
        {
            if (bookScroll != null && OverlayOpen && dy != 0)                 // recetario: arriba y abajo desplazan la lista
            {
                bookScroll.scrollOffset += new Vector2(0f, dy * 60f);
                return;
            }
            var nav = OverlayOpen ? overlayNav : screenNav;
            if (nav.items.Count == 0) return;
            if (dx != 0 && nav.Current != null)
            {
                var adjust = dx < 0 ? nav.Current.left : nav.Current.right;   // en ajustes, izquierda y derecha cambian el valor
                if (adjust != null) { adjust(); return; }
            }
            nav.Move(dy != 0 ? dy : dx);
        }

        public void Activate()
        {
            var nav = OverlayOpen ? overlayNav : screenNav;
            if (nav.Current != null && nav.Current.element.enabledSelf) nav.Current.activate?.Invoke();
        }

        // ---------------------------------------------------------------- controles tactiles

        /// <summary>Auto: solo si el dispositivo tiene pantalla tactil. Siempre sirve tambien para probarlo con el raton.</summary>
        public static bool TouchEnabled
        {
            get
            {
                int mode = Settings.touch;
                if (mode == 1) return true;
                if (mode == 2) return false;
                return Application.isMobilePlatform || UnityEngine.InputSystem.Touchscreen.current != null;
            }
        }

        /// <summary>
        /// Toda la pantalla de juego es tactil: un clic o toque en cualquier sitio mueve al tabernero hasta alli, y tocar una botella,
        /// el vaso, la basura, el gato, un taburete o una mesa lo manda a usarla. Mantener el dedo o el boton y arrastrar lo hace seguir.
        /// Encima van los botones opcionales (campana, pausa, recetas).
        /// </summary>
        void BuildTouchZone()
        {
            touchLayer = Layer(root);
            touchLayer.style.display = DisplayStyle.None;

            var zone = El("tap-zone", touchLayer);                // ocupa toda la pantalla, por debajo de los botones
            zone.RegisterCallback<PointerDownEvent>(e =>
            {
                if (tapPointer >= 0 || e.button > 0) return;      // solo el boton principal del raton o un dedo
                tapPointer = e.pointerId;
                zone.CapturePointer(e.pointerId);
                lastDragPos = e.position;
                lastDragTime = Time.unscaledTime;
                Tap(e.position, false);
                e.StopPropagation();
            });
            zone.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (e.pointerId != tapPointer) return;
                if (Time.unscaledTime - lastDragTime < 0.12f || (Vector2)e.position == lastDragPos) return;   // sin recalcular en cada pixel
                if (Vector2.Distance(e.position, lastDragPos) < 8f) return;
                lastDragPos = e.position;
                lastDragTime = Time.unscaledTime;
                Tap(e.position, true);
            });
            void End(int id) { if (id == tapPointer) { tapPointer = -1; } }
            zone.RegisterCallback<PointerUpEvent>(e => { if (e.pointerId == tapPointer) { zone.ReleasePointer(e.pointerId); End(e.pointerId); } });
            zone.RegisterCallback<PointerCancelEvent>(e => End(e.pointerId));
            zone.RegisterCallback<PointerCaptureOutEvent>(e => End(e.pointerId));

        }

        void BuildTouchButtons()
        {
            // Los botones van dentro de la barra superior (HUD) para no tapar nada del salon
            bellBtn = TouchButton("t-hud", "touch.bell", GameInput.TouchAction.Bell, hud);
            TouchButton("t-hud", "touch.pause", GameInput.TouchAction.Pause, hud);
            TouchButton("t-hud", "touch.book", GameInput.TouchAction.Book, hud);
            TouchButton("t-hud", "touch.workshop", GameInput.TouchAction.Workshop, hud);
            TouchButton("t-hud", "touch.market", GameInput.TouchAction.Market, hud);
        }

        // Posicion del panel -> pixeles de pantalla (el panel cubre toda la pantalla con otra escala) -> salon
        void Tap(Vector2 panelPos, bool drag)
        {
            var size = root.worldBound.size;
            if (size.x <= 0f || size.y <= 0f) return;
            var screen = new Vector2(panelPos.x / size.x * Screen.width, Screen.height - panelPos.y / size.y * Screen.height);
            salon.ScreenTap(screen, drag);
        }

        VisualElement TouchButton(string cls, string textKey, GameInput.TouchAction action, VisualElement parent)
        {
            var b = El("t-btn " + cls, parent);
            screenButtons.Add(b);
            El("t-icon ico-" + action.ToString().ToLowerInvariant(), b).pickingMode = PickingMode.Ignore;    // con alto contraste se ve el texto en vez del icono
            var label = Ignore(Lbl(Loc.T(textKey), "t-label", b));
            label.userData = textKey;                           // para retraducir al cambiar de idioma
            b.RegisterCallback<PointerDownEvent>(e =>
            {
                b.AddToClassList("down");
                b.CapturePointer(e.pointerId);
                GameInput.TouchPress(action);
                e.StopPropagation();
            });
            void Up(EventBase e) => b.RemoveFromClassList("down");
            b.RegisterCallback<PointerUpEvent>(e => { if (b.HasPointerCapture(e.pointerId)) b.ReleasePointer(e.pointerId); Up(e); });
            b.RegisterCallback<PointerCancelEvent>(Up);
            b.RegisterCallback<PointerCaptureOutEvent>(Up);
            return b;
        }

        void UpdateTouch()
        {
            bool active = salon.Phase == SalonPhase.Playing && !OverlayOpen;
            screenHost.style.display = OverlayOpen ? DisplayStyle.None : DisplayStyle.Flex;      // una sola ventana a la vez
            if (salon.Phase != SalonPhase.Playing && salon.Phase != SalonPhase.Paused)
                foreach (var b in screenButtons) b.style.display = DisplayStyle.None;             // fuera de la noche no hacen nada
            touchLayer.style.display = active ? DisplayStyle.Flex : DisplayStyle.None;
            if (!active) { tapPointer = -1; return; }

            bool buttons = TouchEnabled;                         // botones en pantalla: opcionales
            foreach (var b in screenButtons) b.style.display = buttons ? DisplayStyle.Flex : DisplayStyle.None;
            if (buttons && salon.bellCharges <= 0) bellBtn.style.display = DisplayStyle.None;
            // Los atajos salen toda la primera noche y al empezar las demas; con los botones en pantalla sobran
            hintTime += Time.deltaTime;
            hint.style.display = !buttons && (salon.night == 1 || hintTime < HintSeconds) ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // ---------------------------------------------------------------- HUD

        void BuildHud()
        {
            hud = El("hud", root);
            hud.pickingMode = PickingMode.Ignore;
            El("hud-back", hud).pickingMode = PickingMode.Ignore;
            nightLbl = Lbl("", "hud-night", hud);
            var clock = El("hud-clockface", hud);
            clockLbl = Lbl("", "hud-clock", clock);

            var gold = El("hud-block", hud);
            var goldTrack = El("bar", gold);
            goldFill = El("bar-fill", El("bar-clip", goldTrack));
            goldLbl = Lbl("", "hud-label", goldTrack);
            tickQuota = AddTick(goldTrack, 1f / 1.6f);        // la barra llega a cuota x 1,6 (3 estrellas)
            tickStar2 = AddTick(goldTrack, 1.3f / 1.6f);
            goldStars.Clear();
            foreach (float at in new[] { 1f / 1.6f, 1.3f / 1.6f, 1f })
            {
                var star = El("bar-star", goldTrack);
                star.style.left = Length.Percent(at * 100f);
                goldStars.Add(star);
            }
            El("bar-icon ico-moneda", gold);

            var rep = El("hud-block", hud);
            var repTrack = El("bar", rep);
            repFill = El("bar-fill rep", El("bar-clip", repTrack));
            repLbl = Lbl("", "hud-label", repTrack);
            El("bar-icon ico-corazon", rep);

            bellBox = El("hud-bellbox", hud);
            El("bell-icon ico-bell", bellBox);
            bellLbl = Lbl("", "hud-bell", bellBox);

            urgentList = El("urgent", root);
            urgentList.pickingMode = PickingMode.Ignore;
        }

        static Label AddTick(VisualElement track, float at)
        {
            var tick = El("tick", track);
            tick.style.left = Length.Percent(at * 100f);
            var l = Lbl("", "tick-label", track);
            l.style.left = Length.Percent(at * 100f - 4f);
            return l;
        }

        void Update()
        {
            if (root == null) return;

            UpdateTouch();

            if (captionTimer > 0f)
            {
                captionTimer -= Time.unscaledDeltaTime;
                if (captionTimer <= 0f) caption.text = "";
            }
            if (salon.Phase == SalonPhase.Menu) return;

            var night = salon.Night;
            bool playing = salon.Phase == SalonPhase.Playing;
            Set(nightLbl, $"{Loc.T("hud.night", ("n", salon.night))}: {Loc.NightName(salon.night, night)}");

            string clock;
            if (salon.noClock) clock = Loc.T("hud.noClock");
            else { int secs = Mathf.CeilToInt(salon.TimeLeft); clock = $"{secs / 60}:{secs % 60:00}"; }
            Set(clockLbl, clock);
            clockLbl.EnableInClassList("warn", !salon.noClock && playing && salon.TimeLeft <= 10f);

            Set(goldLbl, Loc.T("hud.gold", ("money", salon.Money), ("quota", night.quota.ToString("0"))));
            goldFill.style.width = Length.Percent(Mathf.Clamp01(salon.Money / (night.quota * 1.6f)) * 100f);
            for (int i = 0; i < goldStars.Count; i++) goldStars[i].EnableInClassList("on", salon.Money >= night.quota * (1f + 0.3f * i));
            Set(tickQuota, Loc.T("hud.tick.quota"));
            Set(tickStar2, Loc.T("hud.tick.star2"));

            Set(repLbl, Loc.T("hud.rep", ("n", salon.Reputation.ToString("0"))));
            repFill.style.width = Length.Percent(Mathf.Clamp01(salon.Reputation / GameRules.MaxReputation) * 100f);
            repFill.EnableInClassList("low", salon.Reputation < 30f);

            bellBox.style.display = salon.bellCharges > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Set(bellLbl, Loc.T("hud.bell", ("n", salon.bellCharges)));
            Set(hint, Loc.T("hud.controls"));

            UpdateUrgent(playing);
        }

        const int MaxUrgent = 3;       // los mas apurados; los demas ya tienen su globo en rojo

        // Pedidos urgentes (paciencia baja): aviso en pantalla ademas de la barra sobre cada cliente
        void UpdateUrgent(bool playing)
        {
            var lines = new List<string>();
            var places = new List<string>();
            var who = new List<Customer>();
            if (playing)
                foreach (var c in salon.Customers.Where(c => c.State == CustomerState.Seated && GameRules.IsUrgent(c.Patience, c.MaxPatience))
                                                 .OrderBy(c => c.Patience / c.MaxPatience).Take(MaxUrgent))
                    {
                        string place = c.Stool != null ? Loc.T("hud.bar") : Loc.T("hud.table", ("n", salon.Tables.IndexOf(c.Table) + 1));
                        lines.Add(Loc.T("hud.urgent", ("recipe", Loc.Name(c.Recipe)), ("place", place)));
                        places.Add(place);
                        who.Add(c);
                    }

            string sig = string.Join("|", lines) + Settings.highContrast;
            if (sig == urgentSignature) return;
            urgentSignature = sig;
            urgentList.Clear();
            for (int i = 0; i < lines.Count; i++)
            {
                var chip = El("urgent-chip", urgentList);
                Portrait(who[i].Type.id, "small", chip);          // la cara de quien esta a punto de irse
                El("urgent-drink", chip).style.backgroundImage = new StyleBackground(RecipeIcons.GetTexture(who[i].Recipe));
                Lbl(places[i], "urgent-place", chip);
                Lbl(lines[i], "urgent-text", chip);               // con alto contraste, el aviso completo en texto
            }
        }

        // Subtitulos de los sonidos (accesibilidad): mismo punto por el que pasara el audio real
        void OnSound(SoundEvent e, float param)
        {
            if (!Settings.captions || caption == null || !SoundEvents.HasCaption(e)) return;
            caption.text = "[" + Loc.T(SoundEvents.CaptionKey(e)) + "]";
            Announcer.Say(Loc.T(SoundEvents.CaptionKey(e)));
            captionTimer = 2.5f;
        }

        void OnLanguageChanged()
        {
            if (root == null) return;
            ShowPhase();
            if (settingsOpen) ShowSettings(overlayNav.index);
        }

        // ---------------------------------------------------------------- pantallas

        /// <summary>Redibuja la pantalla que corresponde a la fase actual del salon.</summary>
        public void ShowPhase()
        {
            if (root == null) return;
            screenHost.Clear();
            screenNav.Clear();
            building = screenNav;
            hud.Query<Label>(className: "t-label").ForEach(l => l.text = Loc.T((string)l.userData));   // los botones tactiles estan en el HUD
            var phase = salon.Phase;
            hud.style.display = phase == SalonPhase.Menu ? DisplayStyle.None : DisplayStyle.Flex;
            hint.style.display = phase == SalonPhase.Playing ? DisplayStyle.Flex : DisplayStyle.None;
            urgentSignature = "";
            urgentList.Clear();

            switch (phase)
            {
                case SalonPhase.Menu: BuildMenu(); break;
                case SalonPhase.Intro: BuildIntro(); break;
                case SalonPhase.Paused: BuildPause(); break;
                case SalonPhase.Upgrade: BuildUpgrade(); break;
                case SalonPhase.Victory: BuildVictory(); break;
                case SalonPhase.GameOver: BuildGameOver(); break;
            }
        }

        static Texture2D UiArt(string name) => Resources.Load<Texture2D>("UI/Art/" + name);

        void BuildMenu()
        {
            var p = Panel(screenHost, "bare", "menu-bg");                 // sobre la taberna con los personajes vivos (MenuStage)
            var sign = El("sign", p);
            Lbl(Loc.T("menu.title1") + "\n" + Loc.T("menu.title2"), "sign-title", sign);
            if (Settings.textScale < 2) Lbl(Loc.T("menu.subtitle"), "subtitle menu-sub", p);      // con el texto muy grande, sitio para los botones

            var row = El("btn-row", p);
            NavBtn(Loc.T("menu.play"), "btn play", salon.ContinueRun, row, isDefault: true);
            row = El("btn-row", p);
            NavBtn(Loc.T("menu.book"), "btn", () => ShowBook(false), row);
            NavBtn(Loc.T("menu.settings"), "btn", () => ShowSettings(), row);
            if (SalonController.CanQuit)
            {
                NavBtn(Loc.T("menu.quit"), "btn", salon.QuitGame, row);
            }

            var progress = GameSession.Progress;
            var stats = El("stat-row", p);
            Stat(Loc.T("menu.bestNight"), progress.bestNight.ToString(), stats, "estrella");
            Stat(Loc.T("menu.runs"), progress.runs.ToString(), stats, "corazon");
            Stat(Loc.T("menu.kept"), Shop.TotalOwned(progress.meta).ToString(), stats, "workshop");
            Lbl(Loc.T("menu.keys"), "small center menu-keys", p);
        }

        void BuildIntro()
        {
            var night = salon.Night;
            var p = Panel(screenHost);
            Title(Loc.T("intro.title", ("n", salon.night), ("name", Loc.NightName(salon.night, night))), p);
            Lbl(Loc.NightTip(salon.night, night), "subtitle", p);

            var stats = El("stat-row", p);
            Stat(Loc.T("intro.patience"), Loc.T("intro.seconds", ("n", night.patience.ToString("0"))), stats, "corazon");
            Stat(Loc.T("intro.duration"), Loc.T("intro.seconds", ("n", night.time.ToString("0"))), stats, "reloj");
            Stat(Loc.T("intro.quotaLabel"), Loc.T("intro.gold", ("n", night.quota.ToString("0"))), stats, "moneda");

            var news = El("news", p);
            if (!salon.noClock) Lbl(Loc.T("intro.quotaRule"), "news-line", news);
            Lbl(Loc.T("intro.shopHint", ("gold", GameSession.Run.Wallet)), "news-line wallet", news);
            var arrivals = GameDatabase.CustomerTypes.Where(c => c.level == salon.night).ToList();
            bool many = arrivals.Count > 2;                                // con tres o mas, caras pequenas para que quepa todo
            foreach (var c in arrivals)
            {
                var arrival = El(many ? "arrival tight" : "arrival", news);                         // quien llega nuevo esta noche, con su cara
                Portrait(c.id, many ? "" : "big", arrival);
                Lbl(Loc.T("intro.newCustomerLine", ("label", Loc.Label(c)), ("blurb", Loc.Blurb(c))), "arrival-text", arrival);
            }

            var row = El("btn-row", p);
            NavBtn(Loc.T("intro.go"), "btn", salon.BeginNight, row, isDefault: true);
            NavBtn(Loc.T("menu.book"), "btn", () => ShowBook(false), row);
            NavBtn(Loc.T("shop.workshop"), "btn", () => ShowWorkshop(false), row);
            NavBtn(Loc.T("shop.market"), "btn", () => ShowMarket(false), row);
            NavBtn(Loc.T("intro.menu"), "btn", salon.GoToMenu, row);
        }

        void BuildPause()
        {
            var p = Panel(screenHost);
            Title(Loc.T("pause.title"), p);
            NavBtn(Loc.T("pause.resume"), "btn", salon.TogglePause, p, isDefault: true);
            NavBtn(Loc.T("pause.book"), "btn", () => ShowBook(false), p);
            NavBtn(Loc.T("shop.workshop"), "btn", () => ShowWorkshop(false), p);
            NavBtn(Loc.T("shop.market"), "btn", () => ShowMarket(false), p);
            NavBtn(Loc.T("pause.settings"), "btn", () => ShowSettings(), p);
            NavBtn(Loc.T("pause.menu"), "btn", salon.GoToMenu, p);
            if (SalonController.CanQuit) NavBtn(Loc.T("menu.quit"), "btn", salon.QuitGame, p);
        }

        void BuildUpgrade()
        {
            var night = salon.Night;
            var p = Panel(screenHost);
            Title(Loc.T("upgrade.heading"), p);
            Stars(salon.Stars, p);
            int quota = Mathf.RoundToInt(night.quota);
            Lbl(salon.Kept == salon.Money - quota
                ? Loc.T("shop.subQuota", ("money", salon.Money), ("quota", quota), ("net", salon.Kept))
                : Loc.T("shop.sub", ("money", salon.Money), ("quota", quota), ("next", salon.night + 1)), "subtitle", p);      // sin reloj no se descuenta
            Lbl(Loc.T("shop.wallet", ("gold", salon.Wallet)), "subtitle wallet", p);

            var run = GameSession.Run;
            if (salon.UpgradeChoices.Count == 0) Lbl(Loc.T("shop.soldout"), "subtitle muted", p);
            var row = El("card-row", p);
            for (int i = 0; i < salon.UpgradeChoices.Count; i++)
            {
                int index = i;
                var u = salon.UpgradeChoices[i];
                bool bought = salon.IsBought(i);
                int price = Shop.PriceFor(u.id, run);
                var card = NavBtn("", "card", Keep(() => salon.BuyOffer(index)), row, isDefault: i == 0);
                if (bought) card.SetEnabled(false);
                else if (run.Wallet < price) card.AddToClassList("poor");
                Ignore(Lbl(Loc.T("upgrade.cardKey", ("n", i + 1)), "card-key", card));
                Ignore(Lbl(Loc.Title(u), "card-title", card));
                Ignore(Lbl(Loc.Desc(u), "card-desc", card));
                Ignore(Lbl(Loc.Tag(u), "badge", card));
                Ignore(Lbl(bought ? Loc.T("shop.bought") : "$" + price, "card-price", card));
            }

            var foot = El("btn-row", p);
            var reroll = NavBtn(Loc.T("shop.reroll", ("cost", salon.RerollCost)), "btn", Keep(salon.Reroll), foot);
            if (run.Wallet < salon.RerollCost) reroll.AddToClassList("poor");
            NavBtn(Loc.T("shop.continue", ("n", salon.night + 1)), "btn", salon.ContinueFromShop, foot, isDefault: true);
            if (shopKeep >= 0) screenNav.Select(shopKeep);       // tras comprar, el cursor se queda donde estaba
            shopKeep = -1;
        }

        int shopKeep = -1;
        public void ForgetShopSelection() => shopKeep = -1;

        // Envuelve una accion de la tienda para recordar la seleccion: la pantalla se redibuja tras cada compra
        Action Keep(Action act) => () => { shopKeep = screenNav.index; act(); };

        // ---------------------------------------------------------------- taller (ventana que pausa el juego)

        // Ventana comun del taller y del mercado: titulo, oro y recuadro con scroll. Devuelve el contenido a rellenar.
        VisualElement OpenShopWindow(string titleKey, bool resumePlayOnClose, out VisualElement panel)
        {
            bookResumesPlay = resumePlayOnClose;
            settingsOpen = false;
            bookScroll = null;
            overlayHost.Clear();
            overlayNav.Clear();
            building = overlayNav;
            panel = Panel(overlayHost, "wide fixed");
            Title(Loc.T(titleKey), panel);
            Lbl(Loc.T("shop.wallet", ("gold", GameSession.Run.Wallet)), "subtitle wallet", panel);
            if (salon.Phase == SalonPhase.Paused && salon.QuotaLeft > 0) Lbl(Loc.T("shop.quotaFirst", ("left", salon.QuotaLeft)), "small center muted", panel);
            return ScrollBox(panel).contentContainer;
        }

        /// <summary>
        /// Taller del tabernero: mejoras por niveles que se compran con oro. Disponible en cualquier momento
        /// (pausa la noche si esta en juego).
        /// </summary>
        public void ShowWorkshop(bool resumePlayOnClose, int keepIndex = -1)
        {
            var c = OpenShopWindow("shop.workshop", resumePlayOnClose, out var p);
            var run = GameSession.Run;
            void Redraw() => ShowWorkshop(bookResumesPlay, overlayNav.index);

            Lbl(Loc.T("shop.workshopSub"), "section", c);
            foreach (var stat in Shop.Stats)
            {
                var s = stat;
                int cost = Shop.StatCost(run, s);
                string key = "shop.stat." + s.ToString().ToLowerInvariant();
                string tail = cost < 0 ? Loc.T("shop.max") : "$" + cost;
                var b = NavBtn(Loc.T("shop.statLine", ("name", Loc.T(key)), ("level", Shop.Level(run, s)), ("max", Shop.MaxLevel),
                    ("desc", Loc.T(key + ".desc")), ("price", tail)), "setting-btn stat-line", () => { salon.BuyStat(s); Redraw(); }, c);
                if (cost < 0) b.SetEnabled(false);
                else if (run.Wallet < cost) b.AddToClassList("poor");
            }

            NavBtn(Loc.T("common.close"), "btn", CloseOverlay, p, isDefault: true);
            if (keepIndex >= 0) overlayNav.Select(keepIndex);    // tras comprar, el cursor se queda donde estaba (0 = primera fila)
        }

        /// <summary>Mercado: ingredientes (bebidas) y recetas (mezclas) que se compran con oro. Tambien pausa la noche.</summary>
        public void ShowMarket(bool resumePlayOnClose, int keepIndex = -1)
        {
            var content = OpenShopWindow("shop.market", resumePlayOnClose, out var p);
            var run = GameSession.Run;
            void Redraw() => ShowMarket(bookResumesPlay, overlayNav.index);

            // Dos columnas: ingredientes (pocos, estrecha) a la izquierda y recetas (con icono y texto largo) a la derecha
            content.style.flexDirection = FlexDirection.Row;
            content.style.alignItems = Align.FlexStart;
            VisualElement Column(float percent)
            {
                var col = El("market-col", content);
                col.style.width = Length.Percent(percent);
                col.style.flexShrink = 0;
                return col;
            }
            var left = Column(38);
            var right = Column(62);

            // Ingredientes que aun no se tienen
            Lbl(Loc.T("shop.ingredients"), "section", left);
            Lbl(Loc.T("shop.ingredientsSub"), "small center muted", left);
            int shown = 0;
            foreach (var ing in GameDatabase.Ingredients)
            {
                if (Shop.OwnsIngredient(run, ing)) continue;
                var i = ing;
                int cost = Shop.IngredientPrice(i);
                var b = MarketRow(left, null, Loc.T("shop.ingredientLine", ("name", Loc.Name(i)), ("price", cost)), () => { salon.BuyIngredient(i); Redraw(); });
                if (run.Wallet < cost) b.AddToClassList("poor");
                shown++;
            }
            if (shown == 0) Lbl(Loc.T("shop.allOwned"), "small center muted", left);

            // Recetas que aun no se tienen
            Lbl(Loc.T("shop.recipes"), "section", right);
            Lbl(Loc.T("shop.recipesSub"), "small center muted", right);
            shown = 0;
            foreach (var r in GameDatabase.Recipes)
            {
                if (Shop.OwnsRecipe(run, r)) continue;
                var rc = r;
                int cost = Shop.RecipePrice(rc);
                var missing = Shop.MissingIngredients(run, rc);
                string text = missing.Count > 0
                    ? Loc.T("shop.recipeNeeds", ("name", Loc.Name(rc)), ("ingredients", salon.IngredientText(rc)), ("missing", string.Join(", ", missing.Select(m => Loc.Name(m)))))
                    : Loc.T("shop.recipeLine", ("name", Loc.Name(rc)), ("ingredients", salon.IngredientText(rc)), ("pays", rc.price), ("price", cost));
                var b = MarketRow(right, RecipeIcons.GetTexture(rc), text, () => { salon.BuyRecipe(rc); Redraw(); });
                if (missing.Count > 0 || run.Wallet < cost) b.AddToClassList("poor");
                shown++;
            }
            if (shown == 0) Lbl(Loc.T("shop.allOwned"), "small center muted", right);

            NavBtn(Loc.T("common.close"), "btn", CloseOverlay, p, isDefault: true);
            if (keepIndex >= 0) overlayNav.Select(keepIndex);    // tras comprar, el cursor se queda donde estaba (0 = primera fila)
        }

        // Fila del mercado: icono opcional y texto, a todo el ancho
        Button MarketRow(VisualElement parent, Texture2D icon, string text, Action click)
        {
            var b = NavBtn("", "setting-btn stat-line market-row", click, parent);
            if (icon != null)
            {
                var img = El("recipe-icon", b);
                img.pickingMode = PickingMode.Ignore;
                img.style.backgroundImage = new StyleBackground(icon);
            }
            Ignore(Lbl(text, "market-text", b));
            return b;
        }

        void BuildVictory()
        {
            int total = GameDatabase.Nights.Count;
            var p = Panel(screenHost);
            Title(Loc.T("victory.title1") + " " + Loc.T("victory.title2"), p);
            Cast(p);
            Lbl(Loc.T("victory.text", ("n", total)), "subtitle", p);
            Lbl(Loc.T("victory.tip"), "subtitle muted", p);
            var stats = El("stat-row", p);
            Stat(Loc.T("stat.nights"), total.ToString(), stats);
            Stat(Loc.T("stat.stars"), Loc.T("stat.starsValue", ("n", GameSession.Progress.TotalStars), ("total", total * 3)), stats, "estrella");
            Stat(Loc.T("stat.served"), GameSession.Run.TotalServed.ToString(), stats, "corazon");
            Stat(Loc.T("stat.gold"), "$" + GameSession.Run.Money, stats, "moneda");
            var row = El("btn-row", p);
            NavBtn(Loc.T("victory.endless"), "btn", salon.OpenUpgrades, row, isDefault: true);
            NavBtn(Loc.T("victory.menu"), "btn", salon.GoToMenu, row);
        }

        void BuildGameOver()
        {
            var p = Panel(screenHost);
            Title(Loc.T("gameover.title1") + " " + Loc.T("gameover.title2"), p);
            Portrait("jugador", "big", p);
            Lbl(salon.EndMessage, "subtitle", p);
            var stats = El("stat-row", p);
            Stat(Loc.T("stat.nightFell"), salon.night.ToString(), stats);
            Stat(Loc.T("menu.bestNight"), GameSession.Progress.bestNight.ToString(), stats);
            Stat(Loc.T("stat.raised"), Loc.T("stat.raisedValue", ("money", salon.Money), ("quota", salon.Night.quota.ToString("0"))), stats, "moneda");
            Stat(Loc.T("stat.served"), GameSession.Run.TotalServed.ToString(), stats, "corazon");
            var row = El("btn-row", p);
            NavBtn(Loc.T("gameover.again"), "btn", () => salon.StartRun(1), row, isDefault: true);
            NavBtn(Loc.T("gameover.menu"), "btn", salon.GoToMenu, row);
        }

        // ---------------------------------------------------------------- recetario y ajustes (capa superior)

        /// <summary>Recetario: las recetas de noches ya alcanzadas se ven completas; el resto, bloqueadas.</summary>
        public void ShowBook(bool resumePlayOnClose)
        {
            bookResumesPlay = resumePlayOnClose;
            settingsOpen = false;
            overlayHost.Clear();
            overlayNav.Clear();
            building = overlayNav;

            var p = Panel(overlayHost, "wide fixed");
            Title(Loc.T("book.title"), p);
            Lbl(Loc.T("book.sub"), "subtitle muted", p);

            bookScroll = ScrollBox(p);
            bookScroll.contentContainer.AddToClassList("recipes");

            bool letters = Settings.letters;
            foreach (var r in GameDatabase.Recipes)
            {
                bool open = salon.OwnsRecipe(r);
                var card = El(open ? "recipe" : "recipe locked", bookScroll);
                var icon = El("recipe-icon", card);
                icon.style.backgroundImage = new StyleBackground(RecipeIcons.GetTexture(r));
                if (!open) icon.style.unityBackgroundImageTintColor = new Color(0.08f, 0.06f, 0.05f, 1f);   // silueta
                var chips = El("chips", card);
                foreach (var id in r.ingredients)
                {
                    var ing = GameDatabase.GetIngredient(id);
                    var bottle = open && ing != null ? Art.Get("botella_" + ing.id) : null;
                    if (bottle != null)
                    {
                        // Receta conocida: la botella de cada ingrediente (con su letra si esa opcion esta activa)
                        var b = Lbl(letters ? Loc.Short(ing) : "", "bottle-chip", chips);
                        b.style.backgroundImage = new StyleBackground(bottle);
                        continue;
                    }
                    string text = !open || ing == null ? "?" : letters ? Loc.Short(ing) : "";
                    var chip = Lbl(text, "chip", chips);
                    chip.style.backgroundColor = open && ing != null ? ing.Color : new Color(0.3f, 0.25f, 0.2f);
                }
                Lbl(open ? Loc.Name(r) : Loc.T("book.lockedBuy", ("price", Shop.RecipePrice(r))), "recipe-name", card);
                if (open) Lbl($"${r.price}", "recipe-price", card);
            }
            NavBtn(Loc.T("common.close"), "btn", CloseOverlay, p, isDefault: true);
        }

        public void ShowSettings(int keepIndex = 0)
        {
            settingsOpen = true;
            bookScroll = null;
            overlayHost.Clear();
            overlayNav.Clear();
            building = overlayNav;
            var s = Settings;

            var p = Panel(overlayHost, "wide fixed");
            Title(Loc.T("settings.title"), p);
            var scroll = ScrollBox(p);                                      // recuadro propio: se desplaza con rueda, dedo o teclado
            scroll.contentContainer.AddToClassList("settings-grid");
            var grid = scroll.contentContainer;

            VolumeSlider(grid, Loc.T("settings.musicVolume"), () => s.musicVolume, v => s.musicVolume = v);
            VolumeSlider(grid, Loc.T("settings.sfx"), () => s.sfxVolume, v => s.sfxVolume = v, () => SoundEvents.Play(SoundEvent.Pour, 600f));   // suena un ejemplo al mover la barra

            // Clic o toque = siguiente valor y, al llegar al ultimo, vuelve al primero. Izquierda/derecha = anterior/siguiente (tambien con vuelta)
            Row(grid, Loc.T("settings.lang"), () => Loc.LanguageName(Loc.Language), d =>
            {
                s.lang = Loc.Languages[Wrap(Array.IndexOf(Loc.Languages, Loc.Language) + d, Loc.Languages.Length)];
                Loc.SetLanguage(s.lang);                         // redibuja toda la interfaz (OnLanguageChanged)
            });
            Row(grid, Loc.T("settings.textsize"), () => Loc.T(new[] { "settings.size.normal", "settings.size.large", "settings.size.xlarge" }[s.textScale]), d =>
            {
                s.textScale = Wrap(s.textScale + d, GameSettings.TextScales.Length);
                ApplyScale();
                ShowPhase();
                ShowSettings(overlayNav.index);                  // el tamano cambia el diseno
            });
            Row(grid, Loc.T("settings.contrast"), () => OnOff(s.highContrast), d =>
            {
                s.highContrast = !s.highContrast;
                ApplyClasses();
                salon.RefreshWorldText();
                ShowPhase();                                     // los barriles del menu cambian entre arte y alto contraste
            });
            Row(grid, Loc.T("settings.letters"), () => OnOff(s.letters), d => { s.letters = !s.letters; salon.RefreshWorldText(); });
            Row(grid, Loc.T("settings.hints"), () => OnOff(s.alwaysHints), d => s.alwaysHints = !s.alwaysHints);
            Row(grid, Loc.T("settings.calm"), () => OnOff(s.calm), d => { s.calm = !s.calm; ApplyClasses(); });
            Row(grid, Loc.T("settings.captions"), () => OnOff(s.captions), d => s.captions = !s.captions);
            Row(grid, Loc.T("settings.touch"),
                () => Loc.T(new[] { "settings.touch.auto", "settings.touch.on", "settings.touch.off" }[s.touch]),
                d => s.touch = Wrap(s.touch + d, 3));
            Row(grid, Loc.T("settings.patience"),
                () => Loc.T(new[] { "settings.pat.normal", "settings.pat.more", "settings.pat.double", "settings.pat.none" }[s.patience]),
                d => s.patience = Wrap(s.patience + d, GameSettings.PatienceFactors.Length));
            Row(grid, Loc.T("settings.noclock"), () => OnOff(s.noClock), d => { s.noClock = !s.noClock; salon.noClock = s.noClock; });

            Lbl(Loc.T("settings.keysHint"), "small muted center", p);
            NavBtn(Loc.T("settings.done"), "btn", CloseOverlay, p);
            overlayNav.Select(Mathf.Clamp(keepIndex, 0, overlayNav.items.Count - 1));
        }

        // Una fila de ajuste: clic o Enter = siguiente valor; izquierda y derecha = anterior y siguiente
        void Row(VisualElement grid, string label, Func<string> value, Action<int> change)
        {
            Button b = null;
            void Refresh() { if (b != null) b.text = $"{label}: {value()}"; }
            void Apply(int d)
            {
                change(d);
                GameSession.SaveSettings();
                Refresh();
            }
            b = NavBtn("", "setting-btn", () => Apply(+1), grid, false, () => Apply(-1), () => Apply(+1));
            Refresh();
        }

        /// <summary>
        /// Recuadro con desplazamiento: ocupa el espacio libre del panel, no cambia el tamano del panel y muestra una barra fina
        /// a la derecha cuando el contenido no cabe. Se mueve con rueda, arrastre del dedo o teclado (la fila elegida se mantiene visible).
        /// </summary>
        static ScrollView ScrollBox(VisualElement parent)
        {
            var box = El("scroll-box", parent);
            var scroll = new ScrollView(ScrollViewMode.Vertical)
            {
                verticalScrollerVisibility = ScrollerVisibility.Hidden,
                horizontalScrollerVisibility = ScrollerVisibility.Hidden
            };
            scroll.AddToClassList("scroll-area");
            // Sin el tema por defecto de UI Toolkit el ScrollView no recorta ni reserva espacio: se fija a mano
            scroll.style.flexGrow = 1;
            scroll.style.overflow = Overflow.Hidden;
            scroll.contentViewport.style.flexGrow = 1;
            scroll.contentViewport.style.overflow = Overflow.Hidden;
            scroll.contentContainer.style.flexShrink = 0;
            box.style.overflow = Overflow.Hidden;
            box.Add(scroll);
            var track = El("scroll-track", box);
            track.pickingMode = PickingMode.Ignore;
            var thumb = El("scroll-thumb", track);
            thumb.pickingMode = PickingMode.Ignore;

            void Refresh()
            {
                float content = scroll.contentContainer.layout.height;
                float view = scroll.contentViewport.layout.height;
                float trackH = track.layout.height;
                bool needed = content > view + 1f && trackH > 0f;
                track.style.display = needed ? DisplayStyle.Flex : DisplayStyle.None;
                if (!needed) return;
                float h = Mathf.Max(28f, trackH * view / content);
                float t = Mathf.Clamp01(scroll.scrollOffset.y / Mathf.Max(1f, content - view));
                thumb.style.height = h;
                thumb.style.top = (trackH - h) * t;
            }
            scroll.verticalScroller.valueChanged += _ => Refresh();
            scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(_ => Refresh());
            scroll.contentViewport.RegisterCallback<GeometryChangedEvent>(_ => Refresh());
            box.RegisterCallback<GeometryChangedEvent>(_ => Refresh());
            return scroll;
        }

        static int Wrap(int i, int count) => ((i % count) + count) % count;

        /// <summary>
        /// Barra deslizante 0..10: se arrastra con raton o dedo (captura del puntero), un toque en la barra salta a ese punto
        /// y con izquierda/derecha sube o baja un paso. Dibujada a mano para no depender del tema por defecto de UI Toolkit.
        /// </summary>
        void VolumeSlider(VisualElement grid, string label, Func<int> get, Action<int> set, Action preview = null)
        {
            var row = El("setting-slider", grid);
            var text = Ignore(Lbl("", "slider-label", row));
            var track = El("slider-track", row);
            var fill = El("slider-fill", track);
            var thumb = El("slider-thumb", track);
            fill.pickingMode = PickingMode.Ignore;
            thumb.pickingMode = PickingMode.Ignore;

            void Refresh()
            {
                int v = get();
                text.text = $"{label}: {v * 10}%";
                fill.style.width = Length.Percent(v * 10f);
                thumb.style.left = Length.Percent(v * 10f);
            }
            void Change(int v)
            {
                v = Mathf.Clamp(v, 0, GameSettings.MaxVolume);
                if (v != get()) { set(v); GameSession.SaveSettings(); preview?.Invoke(); }
                Refresh();
            }
            void FromX(float x)
            {
                float w = track.resolvedStyle.width;
                if (w > 0f) Change(Mathf.RoundToInt(Mathf.Clamp01(x / w) * GameSettings.MaxVolume));
            }

            var item = new NavItem { element = row, activate = () => { }, left = () => Change(get() - 1), right = () => Change(get() + 1) };
            overlayNav.items.Add(item);
            void SelectRow() => overlayNav.Select(overlayNav.items.IndexOf(item), false);

            row.RegisterCallback<PointerEnterEvent>(_ => SelectRow());
            track.RegisterCallback<PointerDownEvent>(e =>
            {
                SelectRow();
                track.CapturePointer(e.pointerId);
                FromX(e.localPosition.x);
                e.StopPropagation();
            });
            track.RegisterCallback<PointerMoveEvent>(e => { if (track.HasPointerCapture(e.pointerId)) FromX(e.localPosition.x); });
            track.RegisterCallback<PointerUpEvent>(e => { if (track.HasPointerCapture(e.pointerId)) track.ReleasePointer(e.pointerId); });
            Refresh();
        }

        public void CloseOverlay()
        {
            bool resume = bookResumesPlay && salon.Phase == SalonPhase.Paused;
            bookResumesPlay = false;
            settingsOpen = false;
            bookScroll = null;
            overlayHost.Clear();
            overlayNav.Clear();
            if (resume) salon.TogglePause();
        }
    }
}

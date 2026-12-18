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
    /// Solo dibuja y avisa a SalonController; las reglas no viven aqui.
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        const string HintText = "WASD / flechas: mover   |   E o Espacio: interactuar   |   Q: campana   |   R: recetario   |   Esc: pausa";

        SalonController salon;
        VisualElement root, hud, screenHost, overlayHost, urgentList;
        VisualElement goldFill, repFill;
        Label nightLbl, clockLbl, goldLbl, repLbl, bellLbl, hint;
        string urgentSignature = "";
        bool bookResumesPlay;

        public bool OverlayOpen => overlayHost != null && overlayHost.childCount > 0;

        // ---------------------------------------------------------------- arranque

        public void Init(SalonController owner)
        {
            salon = owner;
            EnsureEventSystem();

            var ps = ScriptableObject.CreateInstance<PanelSettings>();
            ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ps.referenceResolution = new Vector2Int(1000, 600);
            ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            ps.match = 0.5f;
            ps.sortingOrder = 10;
            ps.themeStyleSheet = ScriptableObject.CreateInstance<ThemeStyleSheet>();   // vacio: los estilos son los propios

            // El documento se activa con sus ajustes ya puestos para que rootVisualElement exista de inmediato
            var go = new GameObject("UIDocument");
            go.transform.SetParent(transform, false);
            go.SetActive(false);
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = ps;
            go.SetActive(true);

            root = doc.rootVisualElement;
            root.AddToClassList("root");
            var sheet = Resources.Load<StyleSheet>("UI/cantina");
            if (sheet != null) root.styleSheets.Add(sheet);
            else Debug.LogWarning("[Cantina] Falta Resources/UI/cantina.uss");
            root.style.unityFontDefinition = FontDefinition.FromFont(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));

            BuildHud();
            hint = Lbl(HintText, "hint", root);
            hint.pickingMode = PickingMode.Ignore;
            screenHost = Layer(root);
            overlayHost = Layer(root);
            ShowPhase();
        }

        static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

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

        // focusable = false: Enter y Espacio los gestiona el juego; asi un boton con foco no se activa dos veces
        static Button Btn(string text, string classes, Action click, VisualElement parent = null)
        {
            var b = new Button(click) { text = text, focusable = false };
            foreach (var c in classes.Split(' ')) b.AddToClassList(c);
            parent?.Add(b);
            return b;
        }

        static VisualElement Layer(VisualElement parent)
        {
            var l = El("layer", parent);
            l.pickingMode = PickingMode.Ignore;
            return l;
        }

        static VisualElement Panel(VisualElement host)
        {
            var scrim = El("scrim", host);
            return El("panel", scrim);
        }

        static void Stars(int count, VisualElement parent)
        {
            var row = El("stars", parent);
            for (int i = 0; i < 3; i++) El(i < count ? "pip on" : "pip", row);
        }

        static void Stat(string label, string value, VisualElement parent)
        {
            var box = El("stat", parent);
            Lbl(label, "stat-label", box);
            Lbl(value, "stat-value", box);
        }

        static void Set(Label l, string text) { if (l.text != text) l.text = text; }

        // ---------------------------------------------------------------- HUD

        void BuildHud()
        {
            hud = El("hud", root);
            hud.pickingMode = PickingMode.Ignore;
            nightLbl = Lbl("", "hud-night", hud);
            clockLbl = Lbl("", "hud-clock", hud);

            var gold = El("hud-block", hud);
            goldLbl = Lbl("", "hud-label", gold);
            var goldTrack = El("bar", gold);
            goldFill = El("bar-fill", goldTrack);
            AddTick(goldTrack, 1f / 1.6f, "cuota");        // la barra llega a cuota x 1,6 (3 estrellas)
            AddTick(goldTrack, 1.3f / 1.6f, "2 est.");

            var rep = El("hud-block", hud);
            repLbl = Lbl("", "hud-label", rep);
            var repTrack = El("bar", rep);
            repFill = El("bar-fill rep", repTrack);

            bellLbl = Lbl("", "hud-bell", hud);

            urgentList = El("urgent", root);
            urgentList.pickingMode = PickingMode.Ignore;
        }

        static void AddTick(VisualElement track, float at, string label)
        {
            var tick = El("tick", track);
            tick.style.left = Length.Percent(at * 100f);
            var l = Lbl(label, "tick-label", track);
            l.style.left = Length.Percent(at * 100f - 4f);
        }

        void Update()
        {
            if (root == null || salon.Phase == SalonPhase.Menu) return;

            var night = salon.Night;
            bool playing = salon.Phase == SalonPhase.Playing;
            Set(nightLbl, $"Noche {salon.night}: {night.name}");

            string clock;
            if (salon.noClock) clock = "Sin reloj";
            else { int secs = Mathf.CeilToInt(salon.TimeLeft); clock = $"{secs / 60}:{secs % 60:00}"; }
            Set(clockLbl, clock);
            clockLbl.EnableInClassList("warn", !salon.noClock && playing && salon.TimeLeft <= 10f);

            Set(goldLbl, $"Oro {salon.Money} / {night.quota:0}");
            goldFill.style.width = Length.Percent(Mathf.Clamp01(salon.Money / (night.quota * 1.6f)) * 100f);

            Set(repLbl, $"Reputacion {salon.Reputation:0}");
            repFill.style.width = Length.Percent(Mathf.Clamp01(salon.Reputation / GameRules.MaxReputation) * 100f);
            repFill.EnableInClassList("low", salon.Reputation < 30f);

            bellLbl.style.display = salon.bellCharges > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Set(bellLbl, $"Campana [Q] x{salon.bellCharges}");

            UpdateUrgent(playing);
        }

        // Pedidos urgentes (paciencia baja): aviso en pantalla ademas de la barra sobre cada cliente
        void UpdateUrgent(bool playing)
        {
            var lines = new List<string>();
            if (playing)
                foreach (var c in salon.Customers)
                    if (c.State == CustomerState.Seated && GameRules.IsUrgent(c.Patience, c.MaxPatience))
                        lines.Add($"{c.Recipe.name} - {(c.Stool != null ? "Barra" : "Mesa " + (salon.Tables.IndexOf(c.Table) + 1))}");

            string sig = string.Join("|", lines);
            if (sig == urgentSignature) return;
            urgentSignature = sig;
            urgentList.Clear();
            foreach (var line in lines) Lbl("¡" + line + "!", "urgent-chip", urgentList);
        }

        // ---------------------------------------------------------------- pantallas

        /// <summary>Redibuja la pantalla que corresponde a la fase actual del salon.</summary>
        public void ShowPhase()
        {
            if (root == null) return;
            screenHost.Clear();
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

        void BuildMenu()
        {
            var p = Panel(screenHost);
            Lbl("La Cantina del Viejo Roble", "title", p);
            Lbl("Sirve tragos, evita las peleas y haz famosa tu taberna.", "subtitle muted", p);

            var progress = GameSession.Progress;
            int total = GameDatabase.Nights.Count;
            var grid = El("token-grid", p);
            for (int n = 1; n <= total; n++)
            {
                int night = n;
                bool open = n <= progress.unlocked;
                var b = Btn("", "btn token", () => salon.StartRun(night), grid);
                b.SetEnabled(open);
                Lbl(open ? $"Noche {n}" : $"Noche {n}", "token-num", b).pickingMode = PickingMode.Ignore;
                Lbl(open ? GameDatabase.Nights[n - 1].name : "Bloqueada", "token-name", b).pickingMode = PickingMode.Ignore;
                if (open) Stars(progress.StarsFor(n), b);
            }

            int next = Mathf.Min(progress.unlocked, total);
            var row = El("btn-row", p);
            Btn(progress.unlocked > 1 ? $"Continuar: noche {next} (Enter)" : "Empezar (Enter)", "btn", salon.ContinueRun, row);
            Btn("Recetario (R)", "btn", () => ShowBook(false), row);
            Btn("Ajustes", "btn", ShowSettings, row);
            Lbl("Teclas 1 a 6: elegir una noche desbloqueada", "small muted center", p);
        }

        void BuildIntro()
        {
            var night = salon.Night;
            var p = Panel(screenHost);
            Lbl($"Noche {salon.night}: {night.name}", "title", p);
            Lbl(night.tip, "subtitle", p);

            var stats = El("stat-row", p);
            Stat("Paciencia base", $"{night.patience:0} s", stats);
            Stat("Duracion", $"{night.time:0} s", stats);
            Stat("Cuota", $"{night.quota:0} de oro", stats);

            var news = El("news", p);
            foreach (var r in GameDatabase.Recipes.Where(r => r.level == salon.night))
                Lbl($"Nueva receta: {r.name} ({salon.IngredientText(r)}) - {r.price} de oro", "news-line", news);
            foreach (var c in GameDatabase.CustomerTypes.Where(c => c.level == salon.night))
                Lbl($"Nuevo cliente: {c.label} - {c.blurb}", "news-line", news);

            var row = El("btn-row", p);
            Btn("Empezar la noche (Enter)", "btn", salon.BeginNight, row);
            Btn("Recetario (R)", "btn", () => ShowBook(false), row);
        }

        void BuildPause()
        {
            var p = Panel(screenHost);
            Lbl("Pausa", "title", p);
            Btn("Continuar (Esc)", "btn", salon.TogglePause, p);
            Btn("Recetario (R)", "btn", () => ShowBook(false), p);
            Btn("Ajustes", "btn", ShowSettings, p);
            Btn("Reiniciar la noche", "btn", salon.RetryNight, p);
            Btn("Menu principal (M)", "btn", salon.GoToMenu, p);
        }

        void BuildUpgrade()
        {
            var night = salon.Night;
            var p = Panel(screenHost);
            Lbl($"Noche {salon.night} superada", "title", p);
            Stars(salon.Stars, p);
            Lbl($"Oro de la noche: {salon.Money} (cuota {night.quota:0}). Elige una mejora para la noche {salon.night + 1}:", "subtitle", p);

            var row = El("card-row", p);
            for (int i = 0; i < salon.UpgradeChoices.Count; i++)
            {
                int index = i;
                var u = salon.UpgradeChoices[i];
                var card = Btn("", "btn card", () => salon.ChooseUpgrade(index), row);
                Lbl($"[{i + 1}]", "card-key", card).pickingMode = PickingMode.Ignore;
                Lbl(u.title, "card-title", card).pickingMode = PickingMode.Ignore;
                Lbl(u.desc, "card-desc", card).pickingMode = PickingMode.Ignore;
                Lbl(u.tag, "badge", card).pickingMode = PickingMode.Ignore;
            }
        }

        void BuildVictory()
        {
            int total = GameDatabase.Nights.Count;
            var p = Panel(screenHost);
            Lbl("¡Victoria!", "title", p);
            Lbl($"Superaste las {total} noches de la cantina. Desbloqueaste el modo infinito: cada noche sera mas dificil que la anterior.", "subtitle", p);
            var stats = El("stat-row", p);
            Stat("Noches", total.ToString(), stats);
            Stat("Estrellas", $"{GameSession.Progress.TotalStars} de {total * 3}", stats);
            Stat("Servidos", GameSession.Run.TotalServed.ToString(), stats);
            Stat("Oro total", GameSession.Run.Money.ToString(), stats);
            var row = El("btn-row", p);
            Btn("Seguir en modo infinito (Enter)", "btn", salon.OpenUpgrades, row);
            Btn("Menu principal (M)", "btn", salon.GoToMenu, row);
        }

        void BuildGameOver()
        {
            var p = Panel(screenHost);
            Lbl("Fin de la partida", "title", p);
            Lbl(salon.EndMessage, "subtitle", p);
            var stats = El("stat-row", p);
            Stat("Noche", salon.night.ToString(), stats);
            Stat("Oro de la noche", $"{salon.Money} / {salon.Night.quota:0}", stats);
            Stat("Servidos", GameSession.Run.TotalServed.ToString(), stats);
            var row = El("btn-row", p);
            Btn("Reintentar la noche (Enter)", "btn", salon.RetryNight, row);
            Btn("Menu principal (M)", "btn", salon.GoToMenu, row);
        }

        // ---------------------------------------------------------------- recetario y ajustes (capa superior)

        /// <summary>Recetario: las recetas de noches ya alcanzadas se ven completas; el resto, bloqueadas.</summary>
        public void ShowBook(bool resumePlayOnClose)
        {
            bookResumesPlay = resumePlayOnClose;
            overlayHost.Clear();
            var p = Panel(overlayHost);
            Lbl("Recetario", "title", p);

            int known = salon.Phase == SalonPhase.Menu ? GameSession.Progress.unlocked : salon.night;
            var list = El("recipes", p);
            foreach (var r in GameDatabase.Recipes)
            {
                bool open = r.level <= known;
                var card = El(open ? "recipe" : "recipe locked", list);
                var chips = El("chips", card);
                foreach (var id in r.ingredients)
                {
                    var ing = GameDatabase.GetIngredient(id);
                    var chip = Lbl(open && ing != null ? ing.@short : "?", "chip", chips);
                    chip.style.backgroundColor = open && ing != null ? ing.Color : new Color(0.3f, 0.25f, 0.2f);
                }
                Lbl(open ? r.name : $"Se desbloquea la noche {r.level}", "recipe-name", card);
                if (open) Lbl($"{r.price}", "recipe-price", card);
            }
            Btn("Cerrar (R o Esc)", "btn", CloseOverlay, p);
        }

        public void ShowSettings()
        {
            overlayHost.Clear();
            var settings = GameSession.Settings;
            var p = Panel(overlayHost);
            Lbl("Ajustes", "title", p);

            VolumeRow(p, "Volumen de la musica", () => settings.musicVolume, v => settings.musicVolume = v);
            VolumeRow(p, "Volumen de los efectos", () => settings.sfxVolume, v => settings.sfxVolume = v);

            var clockRow = El("setting-row", p);
            Lbl("Sin reloj (la noche acaba al llegar a la cuota)", "", clockRow);
            Button toggle = null;
            toggle = Btn(settings.noClock ? "Si" : "No", "btn btn-small", () =>
            {
                settings.noClock = !settings.noClock;
                salon.noClock = settings.noClock;
                toggle.text = settings.noClock ? "Si" : "No";
                GameSession.SaveSettings();
            }, clockRow);

            Lbl("Los volumenes se guardan, pero aun no suena nada: el audio llega en una fase posterior.", "small muted center", p);
            Btn("Cerrar (Esc)", "btn", CloseOverlay, p);
        }

        static void VolumeRow(VisualElement parent, string label, Func<int> get, Action<int> set)
        {
            var row = El("setting-row", parent);
            Lbl(label, "", row);
            var stepper = El("stepper", row);
            var value = new Label();
            value.AddToClassList("setting-value");
            void Refresh() => value.text = $"{get() * 10}%";
            void Change(int delta)
            {
                set(Mathf.Clamp(get() + delta, 0, GameSettings.MaxVolume));
                GameSession.SaveSettings();
                Refresh();
            }
            Btn("-", "btn btn-small", () => Change(-1), stepper);
            stepper.Add(value);
            Btn("+", "btn btn-small", () => Change(+1), stepper);
            Refresh();
        }

        public void CloseOverlay()
        {
            bool resume = bookResumesPlay && salon.Phase == SalonPhase.Paused;
            bookResumesPlay = false;
            overlayHost.Clear();
            if (resume) salon.TogglePause();
        }
    }
}

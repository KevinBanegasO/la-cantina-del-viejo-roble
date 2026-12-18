using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Cantina.Data
{
    [Serializable] public class I18nEntry { public string k; public string v; public string[] list; }

    [Serializable]
    public class I18nFile
    {
        public string code;
        public string name;
        public I18nEntry[] ui;      // clave plana -> texto
        public I18nEntry[] data;    // "grupo.id.campo" -> texto o lista (solo lo que el idioma traduce)
    }

    /// <summary>
    /// Textos del juego por clave, igual que t() en la web: mismas claves y mismos textos (npm run export-i18n).
    /// Si falta una clave en el idioma actual cae al espanol; si tampoco existe, devuelve la clave.
    /// Los datos (recetas, ingredientes, noches, mejoras, clientes) viven en espanol en GameDatabase; el ingles
    /// los sobreescribe campo a campo, y lo que no traduce se queda en espanol.
    /// </summary>
    public static class Loc
    {
        public const string DefaultLanguage = "es";
        public static readonly string[] Languages = { "es", "en" };

        static readonly Dictionary<string, Pack> packs = new Dictionary<string, Pack>();
        static string language = DefaultLanguage;

        class Pack
        {
            public string name;
            public readonly Dictionary<string, string> ui = new Dictionary<string, string>();
            public readonly Dictionary<string, string> data = new Dictionary<string, string>();
            public readonly Dictionary<string, string[]> lists = new Dictionary<string, string[]>();
        }

        /// <summary>Se dispara al cambiar de idioma para que la interfaz y las etiquetas se redibujen.</summary>
        public static event Action Changed;

        public static string Language => language;

        public static string LanguageName(string code) => Load(code)?.name ?? code;

        /// <summary>"" = automatico: ingles si el sistema esta en ingles; en cualquier otro caso, espanol (como la web).</summary>
        public static string Resolve(string setting)
        {
            if (!string.IsNullOrEmpty(setting) && Languages.Contains(setting)) return setting;
            return Application.systemLanguage == SystemLanguage.English ? "en" : DefaultLanguage;
        }

        public static void SetLanguage(string code)
        {
            if (!Languages.Contains(code)) code = DefaultLanguage;
            if (code == language) return;
            language = code;
            Changed?.Invoke();
        }

        /// <summary>Vuelve a leer los JSON (tras `npm run sync-unity` con el editor abierto, o en las pruebas).</summary>
        public static void Reload()
        {
            packs.Clear();
            language = DefaultLanguage;
        }

        static Pack Load(string code)
        {
            if (packs.TryGetValue(code, out var cached)) return cached;
            var asset = Resources.Load<TextAsset>("Data/i18n_" + code);
            if (asset == null)
                throw new InvalidOperationException(
                    $"Falta Resources/Data/i18n_{code}.json. Ejecuta `npm run sync-unity` en la carpeta web.");
            var file = JsonUtility.FromJson<I18nFile>(asset.text);
            var pack = new Pack { name = file.name };
            foreach (var e in file.ui ?? new I18nEntry[0]) pack.ui[e.k] = e.v;
            foreach (var e in file.data ?? new I18nEntry[0])
            {
                if (e.list != null && e.list.Length > 0) pack.lists[e.k] = e.list;
                else pack.data[e.k] = e.v;
            }
            packs[code] = pack;
            return pack;
        }

        // ---------------------------------------------------------------- textos de interfaz

        public static bool Has(string key, string code = null)
            => Load(code ?? language).ui.ContainsKey(key);

        /// <summary>Traduce una clave. Variables con {nombre}: Loc.T("float.brawl", ("penalty", 10)).</summary>
        public static string T(string key, params (string name, object value)[] vars)
        {
            string text;
            if (!Load(language).ui.TryGetValue(key, out text) && !Load(DefaultLanguage).ui.TryGetValue(key, out text))
                return key;
            if (vars == null || vars.Length == 0) return text;
            return Regex.Replace(text, @"\{(\w+)\}", m =>
            {
                foreach (var (name, value) in vars)
                    if (name == m.Groups[1].Value) return Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
                return m.Value;
            });
        }

        // ---------------------------------------------------------------- datos del juego

        public static string Field(string group, string id, string field, string fallback)
            => Load(language).data.TryGetValue($"{group}.{id}.{field}", out var v) ? v : fallback;

        public static string[] Lines(string group, string id, string field, string[] fallback)
        {
            var lines = Load(language).lists.TryGetValue($"{group}.{id}.{field}", out var v) ? v : fallback;
            return (lines ?? new string[0]).Select(Clean).ToArray();
        }

        // La fuente por defecto de Unity no dibuja notas musicales
        static string Clean(string s) => s?.Replace("♪", "").Replace("♫", "").Trim();

        public static string Name(IngredientDef i) => Field("ingredients", i.id, "name", i.name);
        public static string Short(IngredientDef i) => Field("ingredients", i.id, "short", i.@short);
        public static string Name(RecipeDef r) => Field("recipes", r.id, "name", r.name);
        public static string Desc(RecipeDef r) => Field("recipes", r.id, "desc", r.desc);
        public static string Title(UpgradeDef u) => Field("upgrades", u.id, "title", u.title);
        public static string Desc(UpgradeDef u) => Field("upgrades", u.id, "desc", u.desc);
        public static string Tag(UpgradeDef u) => Field("upgrades", u.id, "tag", u.tag);
        public static string Label(CustomerTypeDef c) => Field("customers", c.id, "label", c.label);
        public static string Blurb(CustomerTypeDef c) => Field("customers", c.id, "blurb", c.blurb);
        public static string[] Greet(CustomerTypeDef c) => Lines("customers", c.id, "greet", c.greet);
        public static string[] Thanks(CustomerTypeDef c) => Lines("customers", c.id, "thanks", c.thanks);
        public static string[] Angry(CustomerTypeDef c) => Lines("customers", c.id, "angry", c.angry);

        /// <summary>Nombre de la noche n (1..6 salen de los datos; mas alla, modo infinito).</summary>
        public static string NightName(int n, NightDef night)
        {
            int total = GameDatabase.Nights.Count;
            if (n > total) return T("level.endless.name", ("n", n - total));
            return Field("levels", n.ToString(), "name", night.name);
        }

        public static string NightTip(int n, NightDef night)
        {
            if (n > GameDatabase.Nights.Count) return T("level.endless.tip");
            return Field("levels", n.ToString(), "tip", night.tip);
        }

        /// <summary>Nombre de una receta o ingrediente por id, para listas de ingredientes.</summary>
        public static string ShortById(string ingredientId)
        {
            var ing = GameDatabase.GetIngredient(ingredientId);
            return ing == null ? ingredientId : Short(ing);
        }
    }
}

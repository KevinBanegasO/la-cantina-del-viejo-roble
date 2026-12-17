using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Cantina.Data
{
    /// <summary>
    /// Acceso de solo lectura a los datos del juego. Carga perezosa desde Resources/Data/*.json
    /// (los mismos archivos que genera la version web con `npm run sync-unity`).
    /// </summary>
    public static class GameDatabase
    {
        const string Folder = "Data/";
        static bool loaded;
        static IngredientDef[] ingredients;
        static RecipeDef[] recipes;
        static NightDef[] nights;
        static UpgradeDef[] upgrades;
        static CustomerTypesFile customers;
        static LayoutDef layout;

        public static IReadOnlyList<IngredientDef> Ingredients { get { EnsureLoaded(); return ingredients; } }
        public static IReadOnlyList<RecipeDef> Recipes { get { EnsureLoaded(); return recipes; } }
        public static IReadOnlyList<NightDef> Nights { get { EnsureLoaded(); return nights; } }
        public static IReadOnlyList<UpgradeDef> Upgrades { get { EnsureLoaded(); return upgrades; } }
        public static IReadOnlyList<CustomerTypeDef> CustomerTypes { get { EnsureLoaded(); return customers.types; } }
        public static IReadOnlyList<string> CustomerShirtColors { get { EnsureLoaded(); return customers.colors; } }
        public static LayoutDef Layout { get { EnsureLoaded(); return layout; } }

        public static IngredientDef GetIngredient(string id) => Ingredients.FirstOrDefault(i => i.id == id);
        public static RecipeDef GetRecipe(string id) => Recipes.FirstOrDefault(r => r.id == id);

        /// <summary>Fuerza una nueva lectura de los JSON (util tras `sync-unity` con el editor abierto).</summary>
        public static void Reload()
        {
            loaded = false;
            EnsureLoaded();
        }

        static void EnsureLoaded()
        {
            if (loaded) return;
            ingredients = LoadArray<IngredientDef>("ingredients");
            recipes = LoadArray<RecipeDef>("recipes");
            nights = LoadArray<NightDef>("levels");
            upgrades = LoadArray<UpgradeDef>("upgrades");
            customers = LoadObject<CustomerTypesFile>("customer_types");
            layout = LoadObject<LayoutDef>("layout");
            loaded = true;
        }

        // JsonUtility no lee arrays en la raiz: se envuelven en {"items": [...]}
        [Serializable] internal class ArrayWrapper<T> { public T[] items; }

        static T[] LoadArray<T>(string file)
            => JsonUtility.FromJson<ArrayWrapper<T>>("{\"items\":" + ReadText(file) + "}").items;

        static T LoadObject<T>(string file) => JsonUtility.FromJson<T>(ReadText(file));

        static string ReadText(string file)
        {
            var asset = Resources.Load<TextAsset>(Folder + file);
            if (asset == null)
                throw new InvalidOperationException(
                    $"Falta Resources/{Folder}{file}.json. Ejecuta `npm run sync-unity` en la carpeta web.");
            return asset.text;
        }
    }
}

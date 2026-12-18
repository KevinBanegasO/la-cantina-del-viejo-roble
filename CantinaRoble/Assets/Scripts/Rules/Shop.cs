using System;
using System.Collections.Generic;
using System.Linq;
using Cantina.Data;

namespace Cantina.Rules
{
    /// <summary>Mejoras del taller: suben de nivel con oro y duran toda la partida.</summary>
    public enum WorkshopStat { Patience, Speed, Tips, Steady }

    /// <summary>
    /// Economia de la tienda entre noches (solo Unity; la web no la tiene): precios de las mejoras grandes, coste del
    /// reroll y mejoras por niveles del taller. Todo son reglas puras sobre RunState para poder probarlas.
    /// </summary>
    public static class Shop
    {
        public const int MaxLevel = 8;
        public const int FirstRerollCost = 30;
        public const int RerollStep = 20;

        public static readonly WorkshopStat[] Stats = { WorkshopStat.Patience, WorkshopStat.Speed, WorkshopStat.Tips, WorkshopStat.Steady };

        // Precio de cada mejora grande (las del pool de upgrades.json)
        public static int UpgradePrice(string id)
        {
            switch (id)
            {
                case "swing_bar": return 100;
                case "calm_bell": return 90;
                case "fast_boots": return 120;
                case "eternal_ice": return 140;
                case "generous_tips": return 150;
                case "extra_tray": return 160;
                default: return 120;
            }
        }

        /// <summary>Veces que ya se compro una mejora grande (sube su precio un 75 % de la base por cada una).</summary>
        public static int OwnedCount(RunState s, string id)
        {
            switch (id)
            {
                case "fast_boots": return s.BootsCount;
                case "eternal_ice": return s.IceCount;
                case "generous_tips": return s.TipsCount;
                case "calm_bell": return s.BellOwned;
                case "extra_tray": return Math.Max(0, s.MaxHands - RunState.StartingHands);
                default: return 0;
            }
        }

        /// <summary>Precio actual de una mejora grande: la base x (1 + 0,75 por cada compra anterior), redondeado a 5.</summary>
        public static int PriceFor(string id, RunState s)
            => (int)(Math.Round(UpgradePrice(id) * (1.0 + 0.75 * OwnedCount(s, id)) / 5.0) * 5.0);

        /// <summary>Cuantas mejoras (grandes y de taller) lleva comprada la partida.</summary>
        public static int TotalOwned(RunState s)
            => (s.Owned?.Count ?? 0) + s.PatienceLevel + s.SpeedLevel + s.TipLevel + s.SteadyLevel + s.BootsCount + s.IceCount + s.TipsCount + s.BellOwned
               + Math.Max(0, s.MaxHands - RunState.StartingHands) + (s.CanCrossCounter ? 1 : 0);

        // ---- Ingredientes y recetas: se compran con oro; lo de nivel 1 viene de serie ----

        public static bool OwnsIngredient(RunState s, IngredientDef i) => i.level <= 1 || s.Owned.Contains(i.id);
        public static bool OwnsRecipe(RunState s, RecipeDef r) => r.level <= 1 || s.Owned.Contains(r.id);

        /// <summary>Un ingrediente nuevo cuesta 50 por cada nivel por encima del primero (soda 50, menta 150, miel 200).</summary>
        public static int IngredientPrice(IngredientDef i) => i.level <= 1 ? 0 : 50 * (i.level - 1);

        /// <summary>Una receta cuesta cuatro veces lo que paga, redondeado a 5: las caras tardan mas en amortizarse pero dan mas oro.</summary>
        public static int RecipePrice(RecipeDef r) => r.level <= 1 ? 0 : (int)(Math.Round(r.price * 4 / 5.0) * 5.0);

        public static List<RecipeDef> OwnedRecipes(RunState s)
            => GameDatabase.Recipes.Where(r => OwnsRecipe(s, r) && r.ingredients.All(id => { var i = GameDatabase.GetIngredient(id); return i == null || OwnsIngredient(s, i); })).ToList();

        public static bool CanBuyIngredient(RunState s, IngredientDef i) => !OwnsIngredient(s, i) && s.Wallet >= IngredientPrice(i);

        public static bool BuyIngredient(RunState s, IngredientDef i)
        {
            if (!CanBuyIngredient(s, i)) return false;
            s.Wallet -= IngredientPrice(i);
            s.Owned.Add(i.id);
            return true;
        }

        /// <summary>Ingredientes de la receta que aun no se tienen (hay que comprarlos antes que la receta).</summary>
        public static List<IngredientDef> MissingIngredients(RunState s, RecipeDef r)
            => r.ingredients.Select(GameDatabase.GetIngredient).Where(i => i != null && !OwnsIngredient(s, i)).ToList();

        public static bool CanBuyRecipe(RunState s, RecipeDef r)
            => !OwnsRecipe(s, r) && MissingIngredients(s, r).Count == 0 && s.Wallet >= RecipePrice(r);

        public static bool BuyRecipe(RunState s, RecipeDef r)
        {
            if (!CanBuyRecipe(s, r)) return false;
            s.Wallet -= RecipePrice(r);
            s.Owned.Add(r.id);
            return true;
        }

        /// <summary>Coste de la n-esima tirada de la tienda (0 = la primera): 30, 50, 70...</summary>
        public static int RerollCost(int timesRerolled) => FirstRerollCost + RerollStep * Math.Max(0, timesRerolled);

        public static int Level(RunState s, WorkshopStat stat)
        {
            switch (stat)
            {
                case WorkshopStat.Patience: return s.PatienceLevel;
                case WorkshopStat.Speed: return s.SpeedLevel;
                case WorkshopStat.Tips: return s.TipLevel;
                default: return s.SteadyLevel;
            }
        }

        /// <summary>Coste de subir al siguiente nivel: 60 x 1,5 elevado al nivel (60, 90, 135, 200, 305...), redondeado a 5. -1 si ya esta al maximo.</summary>
        public static int StatCost(RunState s, WorkshopStat stat)
        {
            int level = Level(s, stat);
            if (level >= MaxLevel) return -1;
            double cost = 60.0 * Math.Pow(1.5, level);
            return (int)(Math.Round(cost / 5.0) * 5.0);
        }

        // Efecto de cada nivel (se multiplica sobre lo que ya hubiera por las mejoras grandes)
        public const float PatiencePerLevel = 0.95f;   // la paciencia baja 5 % mas lento
        public const float SpeedPerLevel = 1.04f;
        public const float TipsPerLevel = 1.04f;
        public const float SteadyPerLevel = 0.92f;     // peleas y clientes que se van restan 8 % menos reputacion

        public static bool CanBuyUpgrade(RunState s, string id) => UpgradeEffects.CanAppear(id, s) && s.Wallet >= PriceFor(id, s);

        public static bool BuyUpgrade(RunState s, string id)
        {
            if (!CanBuyUpgrade(s, id)) return false;
            s.Wallet -= PriceFor(id, s);
            UpgradeEffects.Apply(id, s);
            return true;
        }

        public static bool CanBuyStat(RunState s, WorkshopStat stat)
        {
            int cost = StatCost(s, stat);
            return cost >= 0 && s.Wallet >= cost;
        }

        public static bool BuyStat(RunState s, WorkshopStat stat)
        {
            if (!CanBuyStat(s, stat)) return false;
            s.Wallet -= StatCost(s, stat);
            switch (stat)
            {
                case WorkshopStat.Patience: s.PatienceLevel++; s.PatienceDecayMult *= PatiencePerLevel; break;
                case WorkshopStat.Speed: s.SpeedLevel++; s.SpeedMult *= SpeedPerLevel; break;
                case WorkshopStat.Tips: s.TipLevel++; s.TipMult *= TipsPerLevel; break;
                case WorkshopStat.Steady: s.SteadyLevel++; s.PenaltyMult *= SteadyPerLevel; break;
            }
            return true;
        }

        /// <summary>Paga el reroll si hay oro. El llamador lleva la cuenta de las tiradas ya hechas.</summary>
        public static bool TryReroll(RunState s, int timesRerolled)
        {
            int cost = RerollCost(timesRerolled);
            if (s.Wallet < cost) return false;
            s.Wallet -= cost;
            return true;
        }

        /// <summary>Ofertas de la tienda: hasta 'count' mejoras grandes distintas que aun pueden aparecer.</summary>
        public static List<UpgradeDef> Offers(RunState s, Random rng, int count = 3) => UpgradeEffects.PickChoices(s, rng, count);

        /// <summary>Ids de las ofertas en un orden estable, para pruebas.</summary>
        public static string Ids(IEnumerable<UpgradeDef> offers) => string.Join(",", offers.Select(o => o.id));
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Cantina.Data;

namespace Cantina.Rules
{
    /// <summary>
    /// Reglas puras del juego (sin MonoBehaviour), portadas de la version web:
    /// getLevel, starsFor, identifyDrink, canAddIngredient, pickRecipeForNight, completeCustomerOrder...
    /// Asi se pueden probar en EditMode sin abrir ninguna escena.
    /// </summary>
    public static class GameRules
    {
        public const int MaxReputation = 100;
        public const int ReputationPerServe = 2;
        public const int PatienceBonus = 5;                  // oro extra si al cliente le queda mas del 50 % de paciencia
        public const float PatienceBonusThreshold = 0.5f;

        public const double EndlessQuotaGrowth = 1.12;       // cada noche pasada la ultima pide un 12 % mas de oro

        /// <summary>Noche n (1..N). Pasada la ultima, modo infinito: mas cuota (x1,12 por noche), menos paciencia y llegadas mas seguidas.</summary>
        public static NightDef GetNight(int n)
        {
            var nights = GameDatabase.Nights;
            if (n < 1) throw new ArgumentOutOfRangeException(nameof(n), "Las noches empiezan en 1.");
            if (n <= nights.Count) return nights[n - 1];

            int extra = n - nights.Count;
            var night = nights[nights.Count - 1].Clone();
            night.name = $"Noche Eterna {extra}";   // pendiente: localizar
            night.quota = (float)Math.Round(night.quota * Math.Pow(EndlessQuotaGrowth, extra));   // exponencial: acaba superando lo que se puede servir
            night.patience = (float)Math.Max(21.0, night.patience - extra * 1.5);
            night.spawn = (float)Math.Max(3.2, night.spawn - extra * 0.2);
            night.tip = "Modo infinito: aguanta todo lo que puedas.";
            return night;
        }

        /// <summary>Estrellas: 1 por superar la noche, 2 con el 130 % de la cuota, 3 con el 160 %.</summary>
        public static int StarsFor(float money, float quota)
        {
            if (money >= quota * 1.6) return 3;
            if (money >= quota * 1.3) return 2;
            return 1;
        }

        /// <summary>Oro que paga un cliente: (precio + bonus de paciencia) x propinas de mejoras x propina del tipo, redondeado.</summary>
        public static int Payout(int recipePrice, float patienceRatio, float tipMultiplier, float customerTypeTip)
        {
            int bonus = patienceRatio > PatienceBonusThreshold ? PatienceBonus : 0;
            double gross = (recipePrice + bonus) * (double)tipMultiplier * customerTypeTip;
            // Los multiplicadores llegan como float (0.9f no es exactamente 0.9) y la web usa double:
            // redondear a 4 decimales quita ese ruido para que 13.5 siga subiendo a 14 como en JavaScript.
            gross = Math.Round(gross, 4);
            return (int)Math.Floor(gross + 0.5);   // como Math.round de JavaScript (.5 sube)
        }

        public static float MaxPatience(NightDef night, CustomerTypeDef type) => night.patience * type.patience;

        public static List<RecipeDef> UnlockedRecipes(int night)
            => GameDatabase.Recipes.Where(r => r.level <= night).ToList();

        public static List<CustomerTypeDef> AvailableCustomerTypes(int night)
            => GameDatabase.CustomerTypes.Where(t => t.level <= night).ToList();

        /// <summary>Receta que corresponde a un vaso (sin importar el orden de los ingredientes), o null.</summary>
        public static RecipeDef IdentifyDrink(IEnumerable<string> ingredients)
        {
            if (ingredients == null) return null;
            string key = Key(ingredients);
            if (key.Length == 0) return null;
            return GameDatabase.Recipes.FirstOrDefault(r => Key(r.ingredients) == key);
        }

        /// <summary>
        /// Se puede anadir un ingrediente si no esta repetido y el vaso resultante aun puede ser
        /// (o ser parte de) alguna receta ya desbloqueada.
        /// </summary>
        public static bool CanAddIngredient(IReadOnlyList<string> current, string ingredientId, int night)
            => CanAddIngredient(current, ingredientId, UnlockedRecipes(night));

        /// <summary>Igual, pero con las recetas que el jugador tenga (Unity: se compran con oro en vez de desbloquearse por noche).</summary>
        public static bool CanAddIngredient(IReadOnlyList<string> current, string ingredientId, IEnumerable<RecipeDef> recipes)
        {
            if (current.Contains(ingredientId)) return false;
            var next = current.Concat(new[] { ingredientId }).ToList();
            return recipes.Any(r => next.All(i => r.ingredients.Contains(i)));
        }

        /// <summary>Recetas que se pueden pedir esta noche; las nuevas aparecen el doble (desde la noche 2).</summary>
        public static List<RecipeDef> BuildRecipePool(int night)
        {
            var pool = new List<RecipeDef>();
            foreach (var r in UnlockedRecipes(night))
            {
                pool.Add(r);
                if (r.level == night && night > 1) pool.Add(r);
            }
            return pool;
        }

        public static RecipeDef PickRecipe(IReadOnlyList<RecipeDef> owned, Random rng) => owned[rng.Next(owned.Count)];

        public static RecipeDef PickRecipe(int night, Random rng)
        {
            var pool = BuildRecipePool(night);
            return pool[rng.Next(pool.Count)];
        }

        // ---- Fase 4: llegadas, urgencia y fin de noche (customers.js, update.js, flow.js) ----

        public const float UrgentThreshold = 0.28f;          // por debajo de este ratio de paciencia el cliente avisa

        public enum NightStatus { Playing, Passed, FailedQuota }

        /// <summary>Segundos hasta la siguiente llegada: spawn de la noche + hasta 1,5 s al azar.</summary>
        public static float NextSpawnDelay(NightDef night, Random rng) => night.spawn + (float)(rng.NextDouble() * 1.5);

        /// <summary>Tamano de un grupo en una mesa: entre 2 y maxGroup, sin pasar de las sillas ni del aforo libre.</summary>
        public static int GroupSize(int seats, int maxGroup, int room, Random rng)
        {
            int wanted = 2 + rng.Next(Math.Max(1, maxGroup - 1));
            return Math.Max(0, Math.Min(Math.Min(seats, wanted), room));
        }

        public static bool IsUrgent(float patience, float maxPatience)
            => maxPatience > 0f && patience / maxPatience < UrgentThreshold;

        /// <summary>
        /// Estado de la noche. Con reloj, solo termina al llegar a 0 (se supera si se alcanzo la cuota).
        /// Sin reloj (opcion de accesibilidad), se supera en cuanto se alcanza la cuota.
        /// </summary>
        public static NightStatus EvaluateNight(float timeLeft, float levelMoney, float quota, bool noClock = false)
        {
            if (noClock && levelMoney >= quota) return NightStatus.Passed;
            if (timeLeft > 0f) return NightStatus.Playing;
            return levelMoney >= quota ? NightStatus.Passed : NightStatus.FailedQuota;
        }

        /// <summary>
        /// Solo Unity: el local cobra primero su cuota. De lo recaudado en la noche, al jugador le queda lo que pase de ella.
        /// Sin reloj no se descuenta: la noche acaba justo al llegar a la cuota y no quedaria nada para gastar.
        /// </summary>
        public static int KeptGold(int levelMoney, float quota, bool noClock = false)
            => noClock ? levelMoney : Math.Max(0, levelMoney - (int)Math.Round(quota));

        /// <summary>Oro que falta para terminar de pagar la cuota de la noche (0 si ya esta pagada o si no se descuenta).</summary>
        public static int QuotaLeft(int levelMoney, float quota, bool noClock = false)
            => noClock ? 0 : Math.Max(0, (int)Math.Round(quota) - levelMoney);

        static string Key(IEnumerable<string> ids) => string.Join("+", ids.OrderBy(s => s, StringComparer.Ordinal));
    }
}

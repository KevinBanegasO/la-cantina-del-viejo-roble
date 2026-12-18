using System;
using System.Collections.Generic;
using System.Linq;
using Cantina.Data;
using Cantina.Rules;
using NUnit.Framework;

namespace Cantina.Tests
{
    /// <summary>Las reglas portadas deben dar los mismos resultados que la version web.</summary>
    public class RulesTests
    {
        [SetUp]
        public void SetUp() => GameDatabase.Reload();

        // ---- Noches ----
        [Test]
        public void NightsComeFromTheData()
        {
            Assert.AreEqual("El Aprendiz", GameRules.GetNight(1).name);
            Assert.AreEqual(70f, GameRules.GetNight(1).quota);
            Assert.AreEqual("La Gran Fiesta", GameRules.GetNight(6).name);
        }

        [Test]
        public void EndlessModeRaisesQuotaAndLowersPatience()
        {
            var last = GameRules.GetNight(6);
            var n8 = GameRules.GetNight(8);                      // extra = 2
            Assert.AreEqual("Noche Eterna 2", n8.name);
            Assert.AreEqual((float)Math.Round(last.quota * Math.Pow(GameRules.EndlessQuotaGrowth, 2)), n8.quota, 0.5f);   // exponencial: x1,12 por noche
            Assert.AreEqual(last.patience - 3f, n8.patience, 0.001f);
            Assert.AreEqual(last.spawn - 0.4f, n8.spawn, 0.001f);
            Assert.AreEqual(last.maxCustomers, n8.maxCustomers);
        }

        [Test]
        public void EndlessModeHasFloors()
        {
            var far = GameRules.GetNight(200);
            Assert.AreEqual(21f, far.patience, 0.001f);
            Assert.AreEqual(3.2f, far.spawn, 0.001f);
        }

        [Test]
        public void EndlessModeDoesNotChangeTheRealLastNight()
        {
            float quotaBefore = GameRules.GetNight(6).quota;
            GameRules.GetNight(9);
            Assert.AreEqual(quotaBefore, GameRules.GetNight(6).quota);
        }

        [Test]
        public void NightZeroIsRejected() => Assert.Throws<ArgumentOutOfRangeException>(() => GameRules.GetNight(0));

        // ---- Estrellas y pago ----
        [Test]
        public void StarsFollowQuotaThresholds()
        {
            Assert.AreEqual(1, GameRules.StarsFor(0, 70));
            Assert.AreEqual(1, GameRules.StarsFor(90, 70));
            Assert.AreEqual(2, GameRules.StarsFor(92, 70));
            Assert.AreEqual(2, GameRules.StarsFor(111, 70));
            Assert.AreEqual(3, GameRules.StarsFor(113, 70));
        }

        [Test]
        public void PayoutAddsPatienceBonusAndMultipliers()
        {
            Assert.AreEqual(20, GameRules.Payout(15, 0.6f, 1f, 1f));      // 15 + 5 de bonus
            Assert.AreEqual(15, GameRules.Payout(15, 0.4f, 1f, 1f));      // sin bonus
            Assert.AreEqual(15, GameRules.Payout(15, 0.5f, 1f, 1f));      // justo 50 %: sin bonus (">" estricto)
            Assert.AreEqual(73, GameRules.Payout(40, 0.9f, 1.3f, 1.25f)); // (40+5) x 1.3 x 1.25 = 73.125
            Assert.AreEqual(14, GameRules.Payout(10, 0.1f, 1f, 1.4f));    // 14.0 (enano)
            Assert.AreEqual(14, GameRules.Payout(15, 0.1f, 1f, 0.9f));    // 13.5 sube a 14, como Math.round en la web
        }

        // ---- Bebidas ----
        [Test]
        public void IdentifyDrinkIgnoresOrder()
        {
            Assert.AreEqual("clara_citrica", GameRules.IdentifyDrink(new[] { "lemon", "beer" }).id);
            Assert.AreEqual("clara_citrica", GameRules.IdentifyDrink(new[] { "beer", "lemon" }).id);
            Assert.AreEqual("laguna_azul", GameRules.IdentifyDrink(new[] { "ice", "soda", "liquor" }).id);
            Assert.AreEqual("mojito_roble", GameRules.IdentifyDrink(new[] { "ice", "soda", "mint", "liquor" }).id);
        }

        [Test]
        public void IdentifyDrinkReturnsNullForUnknownOrEmpty()
        {
            Assert.IsNull(GameRules.IdentifyDrink(new[] { "beer", "soda" }));
            Assert.IsNull(GameRules.IdentifyDrink(new string[0]));
            Assert.IsNull(GameRules.IdentifyDrink(null));
        }

        [Test]
        public void EveryRecipeIsIdentifiableAndUnique()
        {
            foreach (var r in GameDatabase.Recipes)
                Assert.AreEqual(r.id, GameRules.IdentifyDrink(r.ingredients.AsEnumerable().Reverse()).id);
        }

        [Test]
        public void CanAddIngredientOnlyTowardsUnlockedRecipes()
        {
            var empty = new List<string>();
            Assert.IsTrue(GameRules.CanAddIngredient(empty, "beer", 1));
            Assert.IsFalse(GameRules.CanAddIngredient(empty, "soda", 1));          // la soda llega en la noche 2
            Assert.IsTrue(GameRules.CanAddIngredient(empty, "soda", 2));
            Assert.IsFalse(GameRules.CanAddIngredient(new List<string> { "beer" }, "beer", 1)); // repetido
            Assert.IsTrue(GameRules.CanAddIngredient(new List<string> { "beer" }, "lemon", 1));
            Assert.IsFalse(GameRules.CanAddIngredient(new List<string> { "beer" }, "ice", 1));  // ninguna receta lo permite
        }

        // ---- Pedidos y clientes ----
        [Test]
        public void RecipePoolDoublesTonightsNewRecipes()
        {
            Assert.AreEqual(3, GameRules.BuildRecipePool(1).Count);                  // sin duplicar la noche 1
            int unlocked3 = GameRules.UnlockedRecipes(3).Count;                      // 7
            int new3 = GameDatabase.Recipes.Count(r => r.level == 3);               // 2
            Assert.AreEqual(unlocked3 + new3, GameRules.BuildRecipePool(3).Count);
        }

        [Test]
        public void PickRecipeOnlyReturnsUnlockedRecipes()
        {
            var rng = new Random(1234);
            for (int i = 0; i < 200; i++)
                Assert.LessOrEqual(GameRules.PickRecipe(2, rng).level, 2);
        }

        [Test]
        public void CustomerTypesUnlockByNight()
        {
            Assert.AreEqual(3, GameRules.AvailableCustomerTypes(1).Count);           // abuela, lenador, bardo
            Assert.AreEqual(7, GameRules.AvailableCustomerTypes(5).Count);
        }

        [Test]
        public void MaxPatienceScalesWithCustomerType()
        {
            var grandma = GameDatabase.CustomerTypes.First(t => t.id == "abuela");
            Assert.AreEqual(75f * 1.4f, GameRules.MaxPatience(GameRules.GetNight(1), grandma), 0.001f);
        }
    }
}

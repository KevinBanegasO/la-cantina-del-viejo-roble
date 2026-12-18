using System;
using System.Linq;
using Cantina.Data;
using Cantina.Rules;
using NUnit.Framework;

namespace Cantina.Tests
{
    /// <summary>Tienda entre noches: precios, reroll y mejoras por niveles del taller (solo Unity).</summary>
    public class ShopTests
    {
        [SetUp]
        public void SetUp() => GameDatabase.Reload();

        [Test]
        public void EveryUpgradeHasAPrice()
        {
            foreach (var u in GameDatabase.Upgrades)
                Assert.Greater(Shop.UpgradePrice(u.id), 0, u.id);
        }

        [Test]
        public void BuyingAnUpgradeSpendsGoldAndAppliesIt()
        {
            var s = new RunState { Wallet = 200 };
            Assert.IsTrue(Shop.BuyUpgrade(s, "fast_boots"));
            Assert.AreEqual(200 - Shop.UpgradePrice("fast_boots"), s.Wallet);
            Assert.AreEqual(1.25f, s.SpeedMult, 1e-5f);
        }

        [Test]
        public void CannotBuyWithoutEnoughGold()
        {
            var s = new RunState { Wallet = Shop.UpgradePrice("fast_boots") - 1 };
            Assert.IsFalse(Shop.BuyUpgrade(s, "fast_boots"));
            Assert.AreEqual(Shop.UpgradePrice("fast_boots") - 1, s.Wallet);
            Assert.AreEqual(1f, s.SpeedMult);
        }

        [Test]
        public void UniqueUpgradeCannotBeBoughtTwice()
        {
            var s = new RunState { Wallet = 1000 };
            Assert.IsTrue(Shop.BuyUpgrade(s, "swing_bar"));
            Assert.IsFalse(Shop.BuyUpgrade(s, "swing_bar"));
            Assert.AreEqual(1000 - Shop.UpgradePrice("swing_bar"), s.Wallet);
        }

        [Test]
        public void RerollCostGrowsAndNeedsGold()
        {
            Assert.AreEqual(30, Shop.RerollCost(0));
            Assert.AreEqual(50, Shop.RerollCost(1));
            Assert.AreEqual(70, Shop.RerollCost(2));
            var s = new RunState { Wallet = 49 };
            Assert.IsTrue(Shop.TryReroll(s, 0));
            Assert.AreEqual(19, s.Wallet);
            Assert.IsFalse(Shop.TryReroll(s, 1));
            Assert.AreEqual(19, s.Wallet);
        }

        [Test]
        public void OffersAreDistinctAndRespectLimits()
        {
            var s = new RunState { MaxHands = RunState.MaxHandsCap, CanCrossCounter = true };
            var offers = Shop.Offers(s, new Random(5));
            Assert.AreEqual(3, offers.Count);
            Assert.AreEqual(3, offers.Select(o => o.id).Distinct().Count());
            Assert.IsFalse(offers.Any(o => o.id == "extra_tray" || o.id == "swing_bar"));
        }

        [Test]
        public void WorkshopCostsRiseAndStopAtMaxLevel()
        {
            var s = new RunState { Wallet = 100000 };
            var costs = new System.Collections.Generic.List<int>();
            for (int i = 0; i < Shop.MaxLevel; i++)
            {
                costs.Add(Shop.StatCost(s, WorkshopStat.Speed));
                Assert.IsTrue(Shop.BuyStat(s, WorkshopStat.Speed));
            }
            CollectionAssert.AreEqual(new[] { 60, 90, 135, 200, 305, 455, 685, 1025 }, costs);
            Assert.AreEqual(-1, Shop.StatCost(s, WorkshopStat.Speed));
            Assert.IsFalse(Shop.BuyStat(s, WorkshopStat.Speed));
            Assert.AreEqual(Shop.MaxLevel, s.SpeedLevel);
            Assert.AreEqual(100000 - costs.Sum(), s.Wallet);
        }

        [Test]
        public void WorkshopLevelsApplyTheirEffects()
        {
            var s = new RunState { Wallet = 1000 };
            Shop.BuyStat(s, WorkshopStat.Patience);
            Shop.BuyStat(s, WorkshopStat.Speed);
            Shop.BuyStat(s, WorkshopStat.Tips);
            Shop.BuyStat(s, WorkshopStat.Steady);
            Assert.AreEqual(0.95f, s.PatienceDecayMult, 1e-5f);
            Assert.AreEqual(1.04f, s.SpeedMult, 1e-5f);
            Assert.AreEqual(1.04f, s.TipMult, 1e-5f);
            Assert.AreEqual(0.92f, s.PenaltyMult, 1e-5f);
            Assert.AreEqual(1000 - 4 * 60, s.Wallet);
        }

        [Test]
        public void WorkshopStacksWithBigUpgrades()
        {
            var s = new RunState { Wallet = 1000 };
            Shop.BuyUpgrade(s, "eternal_ice");
            Shop.BuyStat(s, WorkshopStat.Patience);
            Assert.AreEqual(0.8f * 0.95f, s.PatienceDecayMult, 1e-5f);
        }

        [Test]
        public void CloneKeepsEconomyAndIsIndependent()
        {
            var s = new RunState { Wallet = 200 };
            Shop.BuyStat(s, WorkshopStat.Tips);
            var copy = s.Clone();
            Shop.BuyStat(s, WorkshopStat.Tips);
            Assert.AreEqual(1, copy.TipLevel);
            Assert.AreEqual(140, copy.Wallet);
            Assert.AreEqual(2, s.TipLevel);
        }

        [Test]
        public void StackableUpgradesHaveACapAndPriceRises()
        {
            var s = new RunState { Wallet = 100000 };
            int first = Shop.PriceFor("fast_boots", s);
            Assert.AreEqual(Shop.UpgradePrice("fast_boots"), first);
            for (int i = 0; i < UpgradeEffects.MaxStack; i++)
            {
                Assert.IsTrue(Shop.BuyUpgrade(s, "fast_boots"), "compra " + i);
            }
            Assert.AreEqual(UpgradeEffects.MaxStack, s.BootsCount);
            Assert.IsFalse(UpgradeEffects.CanAppear("fast_boots", s));
            Assert.IsFalse(Shop.BuyUpgrade(s, "fast_boots"));
            Assert.AreEqual(1.25f * 1.25f * 1.25f, s.SpeedMult, 1e-4f);
        }

        [Test]
        public void PriceGrowsSeventyFivePercentOfBasePerPurchase()
        {
            var s = new RunState { Wallet = 100000 };
            int basePrice = Shop.UpgradePrice("generous_tips");
            Shop.BuyUpgrade(s, "generous_tips");
            Assert.AreEqual((int)(Math.Round(basePrice * 1.75 / 5.0) * 5.0), Shop.PriceFor("generous_tips", s));
            Shop.BuyUpgrade(s, "generous_tips");
            Assert.AreEqual((int)(Math.Round(basePrice * 2.5 / 5.0) * 5.0), Shop.PriceFor("generous_tips", s));
        }

        [Test]
        public void FreshRunKeepsUpgradesButResetsTheRunStats()
        {
            var meta = new RunState { Wallet = 500, Money = 900, TotalServed = 40, Night = 9, BellCharges = 0 };
            Shop.BuyUpgrade(meta, "calm_bell");
            Shop.BuyStat(meta, WorkshopStat.Speed);
            meta.BellCharges = 0;                         // la campana se gasto en la partida anterior
            var run = RunState.FreshRun(meta);
            Assert.AreEqual(1, run.Night);
            Assert.AreEqual(0, run.Wallet);
            Assert.AreEqual(0, run.Money);
            Assert.AreEqual(0, run.TotalServed);
            Assert.AreEqual(1, run.BellCharges);          // vuelve a tener la campana comprada
            Assert.AreEqual(1, run.SpeedLevel);
            Assert.AreEqual(1.04f, run.SpeedMult, 1e-5f);
            Assert.AreEqual(9, meta.Night);               // no toca el original
        }

        [Test]
        public void ProgressSavesKeptUpgrades()
        {
            string path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "cantina_meta_" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                var p = new ProgressData();
                p.meta.Wallet = 1000;
                Shop.BuyUpgrade(p.meta, "swing_bar");
                Shop.BuyStat(p.meta, WorkshopStat.Patience);
                p.RecordBest(7);
                p.runs = 2;
                p.Save(path);
                var loaded = ProgressData.Load(path);
                Assert.IsTrue(loaded.meta.CanCrossCounter);
                Assert.AreEqual(1, loaded.meta.PatienceLevel);
                Assert.AreEqual(0.95f, loaded.meta.PatienceDecayMult, 1e-5f);
                Assert.AreEqual(7, loaded.bestNight);
                Assert.AreEqual(2, loaded.runs);
                Assert.AreEqual(2, Shop.TotalOwned(loaded.meta));
            }
            finally { if (System.IO.File.Exists(path)) System.IO.File.Delete(path); }
        }

        [Test]
        public void BestNightNeverGoesDown()
        {
            var p = new ProgressData();
            p.RecordBest(5); p.RecordBest(3);
            Assert.AreEqual(5, p.bestNight);
        }

        // ---- Ingredientes y recetas con oro ----
        [Test]
        public void NightOneItemsComeFree()
        {
            var s = new RunState();
            foreach (var i in GameDatabase.Ingredients.Where(i => i.level <= 1)) Assert.IsTrue(Shop.OwnsIngredient(s, i), i.id);
            foreach (var r in GameDatabase.Recipes.Where(r => r.level <= 1)) Assert.IsTrue(Shop.OwnsRecipe(s, r), r.id);
            Assert.IsFalse(Shop.OwnsIngredient(s, GameDatabase.GetIngredient("soda")));
            Assert.IsFalse(Shop.OwnsRecipe(s, GameDatabase.Recipes.First(r => r.id == "limonada")));
            CollectionAssert.AreEquivalent(new[] { "jarra_dorada", "clara_citrica", "cuba_fuego" }, Shop.OwnedRecipes(s).Select(r => r.id));
        }

        [Test]
        public void PricesFollowTheFormulas()
        {
            Assert.AreEqual(50, Shop.IngredientPrice(GameDatabase.GetIngredient("soda")));
            Assert.AreEqual(150, Shop.IngredientPrice(GameDatabase.GetIngredient("mint")));
            Assert.AreEqual(200, Shop.IngredientPrice(GameDatabase.GetIngredient("honey")));
            Assert.AreEqual(90, Shop.RecipePrice(GameDatabase.Recipes.First(r => r.id == "limonada")));       // 22 x 4 = 88 -> 90
            Assert.AreEqual(200, Shop.RecipePrice(GameDatabase.Recipes.First(r => r.id == "nectar_reina")));  // 50 x 4
            Assert.AreEqual(0, Shop.RecipePrice(GameDatabase.Recipes.First(r => r.id == "jarra_dorada")));
        }

        [Test]
        public void RecipeNeedsItsIngredientsFirst()
        {
            var s = new RunState { Wallet = 1000 };
            var limonada = GameDatabase.Recipes.First(r => r.id == "limonada");        // soda + lemon
            Assert.IsFalse(Shop.CanBuyRecipe(s, limonada));
            CollectionAssert.AreEqual(new[] { "soda" }, Shop.MissingIngredients(s, limonada).Select(i => i.id));
            Assert.IsFalse(Shop.BuyRecipe(s, limonada));
            Assert.AreEqual(1000, s.Wallet);

            Assert.IsTrue(Shop.BuyIngredient(s, GameDatabase.GetIngredient("soda")));
            Assert.AreEqual(950, s.Wallet);
            Assert.IsTrue(Shop.BuyRecipe(s, limonada));
            Assert.AreEqual(950 - 90, s.Wallet);
            Assert.IsTrue(Shop.OwnsRecipe(s, limonada));
            Assert.IsFalse(Shop.BuyRecipe(s, limonada));                                // no se compra dos veces
        }

        [Test]
        public void CannotBuyWithoutGold()
        {
            var s = new RunState { Wallet = 49 };
            Assert.IsFalse(Shop.BuyIngredient(s, GameDatabase.GetIngredient("soda")));
            Assert.AreEqual(49, s.Wallet);
            Assert.IsFalse(Shop.OwnsIngredient(s, GameDatabase.GetIngredient("soda")));
        }

        [Test]
        public void OrdersAndMixingOnlyUseOwnedRecipes()
        {
            var s = new RunState { Wallet = 1000 };
            Shop.BuyIngredient(s, GameDatabase.GetIngredient("soda"));
            var owned = Shop.OwnedRecipes(s);
            Assert.IsFalse(owned.Any(r => r.id == "limonada"));                          // tiene la soda pero no la receta
            Assert.IsFalse(GameRules.CanAddIngredient(new[] { "lemon" }, "soda", owned));
            Shop.BuyRecipe(s, GameDatabase.Recipes.First(r => r.id == "limonada"));
            owned = Shop.OwnedRecipes(s);
            Assert.IsTrue(owned.Any(r => r.id == "limonada"));
            Assert.IsTrue(GameRules.CanAddIngredient(new[] { "lemon" }, "soda", owned));
            var rng = new Random(3);
            for (int i = 0; i < 50; i++) CollectionAssert.Contains(owned, GameRules.PickRecipe(owned, rng));
        }

        [Test]
        public void PurchasedItemsSurviveCloneAndSave()
        {
            var s = new RunState { Wallet = 1000 };
            Shop.BuyIngredient(s, GameDatabase.GetIngredient("soda"));
            var copy = s.Clone();
            Shop.BuyIngredient(s, GameDatabase.GetIngredient("mint"));
            Assert.AreEqual(1, copy.Owned.Count);                                         // la lista no se comparte
            Assert.AreEqual(2, s.Owned.Count);

            string path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "cantina_owned_" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                var p = new ProgressData { meta = s };
                p.Save(path);
                var loaded = ProgressData.Load(path);
                CollectionAssert.AreEqual(new[] { "soda", "mint" }, loaded.meta.Owned);
                Assert.IsTrue(RunState.FreshRun(loaded.meta).Owned.Contains("mint"));     // y se conservan al empezar otra partida
            }
            finally { if (System.IO.File.Exists(path)) System.IO.File.Delete(path); }
        }

        [Test]
        public void EveryRecipeIconHasATexture()
        {
            foreach (var r in GameDatabase.Recipes)
            {
                var tex = Cantina.Game.RecipeIcons.GetTexture(r);
                Assert.IsNotNull(tex, r.id);
                Assert.IsTrue(tex.GetPixels().Any(c => c.a > 0.5f), r.id);               // dibuja algo
            }
        }
    }
}

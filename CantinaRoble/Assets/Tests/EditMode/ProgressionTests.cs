using System;
using System.IO;
using System.Linq;
using Cantina.Data;
using Cantina.Rules;
using NUnit.Framework;

namespace Cantina.Tests
{
    /// <summary>Mejoras roguelike, estado de la partida y progreso guardado (fase 5), iguales a la web.</summary>
    public class ProgressionTests
    {
        [SetUp]
        public void SetUp() => GameDatabase.Reload();

        // ---- Mejoras ----
        [Test]
        public void EveryUpgradeInTheDataHasAnEffect()
        {
            foreach (var u in GameDatabase.Upgrades)
                Assert.DoesNotThrow(() => UpgradeEffects.Apply(u.id, new RunState()), u.id);
        }

        [Test]
        public void UnknownUpgradeIsRejected()
            => Assert.Throws<ArgumentException>(() => UpgradeEffects.Apply("no_existe", new RunState()));

        [Test]
        public void MultiplierUpgradesStack()
        {
            var s = new RunState();
            UpgradeEffects.Apply("fast_boots", s); UpgradeEffects.Apply("fast_boots", s);
            UpgradeEffects.Apply("eternal_ice", s); UpgradeEffects.Apply("eternal_ice", s);
            UpgradeEffects.Apply("generous_tips", s);
            Assert.AreEqual(1.5625f, s.SpeedMult, 0.0001f);
            Assert.AreEqual(0.64f, s.PatienceDecayMult, 0.0001f);
            Assert.AreEqual(1.3f, s.TipMult, 0.0001f);
        }

        [Test]
        public void ExtraTrayStopsAtFourHands()
        {
            var s = new RunState();
            Assert.IsTrue(UpgradeEffects.CanAppear("extra_tray", s));
            UpgradeEffects.Apply("extra_tray", s);
            UpgradeEffects.Apply("extra_tray", s);
            Assert.AreEqual(4, s.MaxHands);
            Assert.IsFalse(UpgradeEffects.CanAppear("extra_tray", s));
            UpgradeEffects.Apply("extra_tray", s);
            Assert.AreEqual(4, s.MaxHands);
        }

        [Test]
        public void SwingBarAppearsOnlyOnce()
        {
            var s = new RunState();
            Assert.IsTrue(UpgradeEffects.CanAppear("swing_bar", s));
            UpgradeEffects.Apply("swing_bar", s);
            Assert.IsTrue(s.CanCrossCounter);
            Assert.IsFalse(UpgradeEffects.CanAppear("swing_bar", s));
        }

        [Test]
        public void CalmBellAddsACharge()
        {
            var s = new RunState();
            UpgradeEffects.Apply("calm_bell", s); UpgradeEffects.Apply("calm_bell", s);
            Assert.AreEqual(2, s.BellCharges);
        }

        [Test]
        public void PickChoicesGivesThreeDistinctEligibleUpgrades()
        {
            var s = new RunState { MaxHands = 4, CanCrossCounter = true };   // bandeja y barra ya no pueden salir
            var rng = new Random(5);
            for (int i = 0; i < 100; i++)
            {
                var picks = UpgradeEffects.PickChoices(s, rng);
                Assert.AreEqual(3, picks.Count);
                Assert.AreEqual(3, picks.Select(p => p.id).Distinct().Count());
                CollectionAssert.DoesNotContain(picks.Select(p => p.id), "extra_tray");
                CollectionAssert.DoesNotContain(picks.Select(p => p.id), "swing_bar");
            }
        }

        [Test]
        public void CloneIsIndependent()
        {
            var a = new RunState { Money = 50 };
            var b = a.Clone();
            UpgradeEffects.Apply("fast_boots", b);
            b.Money = 99;
            Assert.AreEqual(50, a.Money);
            Assert.AreEqual(1f, a.SpeedMult);
        }

        // ---- Progreso ----
        [Test]
        public void FinishingANightUnlocksTheNextAndKeepsBestStars()
        {
            var p = new ProgressData();
            p.RecordNight(1, 2, 6);
            Assert.AreEqual(2, p.unlocked);
            Assert.AreEqual(2, p.StarsFor(1));
            p.RecordNight(1, 1, 6);                       // repetir con peor resultado no baja las estrellas
            Assert.AreEqual(2, p.StarsFor(1));
            p.RecordNight(1, 3, 6);
            Assert.AreEqual(3, p.StarsFor(1));
            Assert.AreEqual(2, p.unlocked);               // y no retrocede lo desbloqueado
        }

        [Test]
        public void UnlockedNeverPassesTheLastNightAndEndlessIsNotSaved()
        {
            var p = new ProgressData();
            p.RecordNight(6, 3, 6);
            Assert.AreEqual(6, p.unlocked);
            p.RecordNight(7, 3, 6);
            Assert.AreEqual(6, p.unlocked);
            Assert.AreEqual(0, p.StarsFor(7));
            Assert.AreEqual(3, p.TotalStars);
        }

        [Test]
        public void ProgressSurvivesSaveAndLoad()
        {
            var path = Path.Combine(Path.GetTempPath(), "cantina_progress_test_" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                var p = new ProgressData();
                p.RecordNight(1, 3, 6); p.RecordNight(2, 1, 6);
                p.Save(path);

                var loaded = ProgressData.Load(path);
                Assert.AreEqual(3, loaded.unlocked);
                Assert.AreEqual(3, loaded.StarsFor(1));
                Assert.AreEqual(1, loaded.StarsFor(2));
            }
            finally { if (File.Exists(path)) File.Delete(path); }
        }

        [Test]
        public void MissingOrBrokenSaveStartsFresh()
        {
            var missing = Path.Combine(Path.GetTempPath(), "cantina_no_existe_" + Guid.NewGuid().ToString("N") + ".json");
            Assert.AreEqual(1, ProgressData.Load(missing).unlocked);

            var broken = Path.Combine(Path.GetTempPath(), "cantina_roto_" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                File.WriteAllText(broken, "esto no es json {{{");
                Assert.AreEqual(1, ProgressData.Load(broken).unlocked);
            }
            finally { if (File.Exists(broken)) File.Delete(broken); }
        }
    }
}

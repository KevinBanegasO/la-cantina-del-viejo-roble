using System;
using Cantina.Data;
using Cantina.Rules;
using NUnit.Framework;

namespace Cantina.Tests
{
    /// <summary>Reglas de llegada de clientes y fin de noche (fase 4), con los mismos limites que la web.</summary>
    public class NightRulesTests
    {
        [SetUp]
        public void SetUp() => GameDatabase.Reload();

        [Test]
        public void SpawnDelayIsNightSpawnPlusUpToOneAndAHalfSeconds()
        {
            var night = GameRules.GetNight(1);
            var rng = new Random(1);
            for (int i = 0; i < 200; i++)
            {
                float d = GameRules.NextSpawnDelay(night, rng);
                Assert.GreaterOrEqual(d, night.spawn);
                Assert.Less(d, night.spawn + 1.5f);
            }
        }

        [Test]
        public void GroupSizeRespectsSeatsMaxGroupAndRoom()
        {
            var rng = new Random(2);
            for (int i = 0; i < 300; i++)
            {
                int size = GameRules.GroupSize(seats: 3, maxGroup: 3, room: 2, rng);
                Assert.That(size, Is.InRange(0, 2), "no puede pasar del aforo libre");
                size = GameRules.GroupSize(seats: 4, maxGroup: 3, room: 8, rng);
                Assert.That(size, Is.InRange(2, 3), "entre 2 y maxGroup");
            }
        }

        [Test]
        public void GroupSizeIsAlwaysTwoWhenMaxGroupIsTwo()
        {
            var rng = new Random(3);
            for (int i = 0; i < 50; i++)
                Assert.AreEqual(2, GameRules.GroupSize(seats: 4, maxGroup: 2, room: 4, rng));
        }

        [Test]
        public void UrgencyStartsBelow28Percent()
        {
            // No se prueba el 28 % exacto: con float, 28/100 puede quedar un pelo por debajo de 0.28f
            Assert.IsFalse(GameRules.IsUrgent(30f, 100f));
            Assert.IsTrue(GameRules.IsUrgent(27f, 100f));
            Assert.IsFalse(GameRules.IsUrgent(0f, 0f));
        }

        [Test]
        public void NightKeepsRunningWhileTimeRemains()
        {
            Assert.AreEqual(GameRules.NightStatus.Playing, GameRules.EvaluateNight(10f, 999f, 70f));
        }

        [Test]
        public void NightEndsAtZeroAndDependsOnQuota()
        {
            Assert.AreEqual(GameRules.NightStatus.Passed, GameRules.EvaluateNight(0f, 70f, 70f));
            Assert.AreEqual(GameRules.NightStatus.FailedQuota, GameRules.EvaluateNight(0f, 69f, 70f));
        }

        [Test]
        public void HouseTakesItsQuotaBeforeThePlayerKeepsGold()
        {
            Assert.AreEqual(0, GameRules.KeptGold(0, 70f));
            Assert.AreEqual(0, GameRules.KeptGold(69, 70f));
            Assert.AreEqual(0, GameRules.KeptGold(70, 70f));
            Assert.AreEqual(183, GameRules.KeptGold(253, 70f));
            Assert.AreEqual(328, GameRules.KeptGold(478, 150f));
            Assert.AreEqual(70, GameRules.QuotaLeft(0, 70f));
            Assert.AreEqual(1, GameRules.QuotaLeft(69, 70f));
            Assert.AreEqual(0, GameRules.QuotaLeft(253, 70f));
        }

        [Test]
        public void WithoutClockTheQuotaIsNotTaken()
        {
            Assert.AreEqual(74, GameRules.KeptGold(74, 70f, noClock: true));
            Assert.AreEqual(0, GameRules.QuotaLeft(10, 70f, noClock: true));
        }

        [Test]
        public void EveryNightLeavesGoldFromTwoStarsOn()
        {
            for (int n = 1; n <= 20; n++)
            {
                float quota = GameRules.GetNight(n).quota;
                Assert.Greater(GameRules.KeptGold((int)System.Math.Ceiling(quota * 1.3), quota), 0, "noche " + n);
            }
        }

        [Test]
        public void WithoutClockNightEndsAsSoonAsQuotaIsReached()
        {
            Assert.AreEqual(GameRules.NightStatus.Passed, GameRules.EvaluateNight(50f, 70f, 70f, noClock: true));
            Assert.AreEqual(GameRules.NightStatus.Playing, GameRules.EvaluateNight(50f, 10f, 70f, noClock: true));
        }
    }
}

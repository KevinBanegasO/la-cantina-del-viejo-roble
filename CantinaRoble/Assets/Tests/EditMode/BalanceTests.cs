using System.Linq;
using Cantina.Data;
using Cantina.Rules;
using NUnit.Framework;

namespace Cantina.Tests
{
    /// <summary>
    /// Paridad de equilibrio con la version web: cuotas, paciencias, llegadas y propinas
    /// copiadas a mano de web/src/js/data/levels.js y customers.js. Si alguien cambia el balance
    /// en la web, esta prueba avisa de que Unity (y esta tabla) hay que revisarlos a proposito.
    /// </summary>
    public class BalanceTests
    {
        [SetUp]
        public void SetUp() => GameDatabase.Reload();

        // time, quota, patience, spawn, maxCustomers, maxGroup, stoolPenalty, brawlPenalty, showHints
        static readonly object[][] Nights =
        {
            new object[] { 1, 90f,  70f, 75f, 9.0f,  2, 2,  6, 10, true  },
            new object[] { 2, 90f, 150f, 55f, 7.5f,  4, 2,  8, 14, true  },
            new object[] { 3, 90f, 230f, 44f, 6.5f,  6, 3, 10, 18, true  },
            new object[] { 4, 90f, 270f, 38f, 6.0f,  8, 3, 12, 22, false },
            new object[] { 5, 90f, 320f, 34f, 5.5f,  8, 3, 12, 22, false },
            new object[] { 6, 100f, 380f, 31f, 5.0f, 10, 4, 12, 22, false },
        };

        [Test]
        public void SixNightsMatchTheWeb()
        {
            Assert.AreEqual(Nights.Length, GameDatabase.Nights.Count);
            foreach (var r in Nights)
            {
                var n = GameRules.GetNight((int)r[0]);
                string tag = "noche " + r[0];
                Assert.AreEqual((float)r[1], n.time, 0.001f, tag + " tiempo");
                Assert.AreEqual((float)r[2], n.quota, 0.001f, tag + " cuota");
                Assert.AreEqual((float)r[3], n.patience, 0.001f, tag + " paciencia");
                Assert.AreEqual((float)r[4], n.spawn, 0.001f, tag + " llegadas");
                Assert.AreEqual((int)r[5], n.maxCustomers, tag + " aforo");
                Assert.AreEqual((int)r[6], n.maxGroup, tag + " grupo");
                Assert.AreEqual((float)(int)r[7], n.stoolPenalty, 0.001f, tag + " taburete");
                Assert.AreEqual((float)(int)r[8], n.brawlPenalty, 0.001f, tag + " pelea");
                Assert.AreEqual((bool)r[9], n.showHints, tag + " pistas");
            }
        }

        // id, nivel, multiplicador de paciencia, multiplicador de propina
        static readonly object[][] Types =
        {
            new object[] { "abuela",   1, 1.4f, 0.9f  },
            new object[] { "lenador",  1, 1.0f, 1.0f  },
            new object[] { "bardo",    1, 1.0f, 1.25f },
            new object[] { "enano",    2, 0.8f, 1.4f  },
            new object[] { "mercader", 3, 0.9f, 1.5f  },
            new object[] { "bruja",    4, 1.0f, 1.2f  },
            new object[] { "pirata",   5, 0.9f, 1.3f  },
        };

        [Test]
        public void CustomerTypesMatchTheWeb()
        {
            Assert.AreEqual(Types.Length, GameDatabase.CustomerTypes.Count);
            foreach (var r in Types)
            {
                var t = GameDatabase.CustomerTypes.FirstOrDefault(x => x.id == (string)r[0]);
                Assert.IsNotNull(t, (string)r[0]);
                Assert.AreEqual((int)r[1], t.level, (string)r[0] + " nivel");
                Assert.AreEqual((float)r[2], t.patience, 0.001f, (string)r[0] + " paciencia");
                Assert.AreEqual((float)r[3], t.tip, 0.001f, (string)r[0] + " propina");
            }
        }

        [Test]
        public void WorstCasePatienceOnLastNightIsAboutTwentyFiveSeconds()
        {
            // Peor caso jugable: la paciencia de la noche 6 por el cliente mas impaciente (enano).
            var night = GameRules.GetNight(6);
            var dwarf = GameDatabase.CustomerTypes.First(x => x.id == "enano");
            Assert.AreEqual(24.8f, GameRules.MaxPatience(night, dwarf), 0.001f);
        }
    }
}

using System.Linq;
using Cantina.Rules;
using NUnit.Framework;
using UnityEngine;

namespace Cantina.Tests
{
    public class GridPathTests
    {
        const float W = 400f, H = 300f;

        static bool Open(Vector2 p) => p.x > 5f && p.x < W - 5f && p.y > 5f && p.y < H - 5f;
        // Muro vertical en x 185..215 con un hueco abajo (y > 250). Es mas ancho que una celda (20 px) y no coincide con
        // los centros de celda (190 y 210), que es lo unico que la rejilla comprueba: con 190..210 quedaban abiertos.
        static bool Wall(Vector2 p) => Open(p) && !(p.x > 185f && p.x < 215f && p.y < 250f);

        [Test]
        public void OpenFieldGivesDirectPath()
        {
            var path = GridPath.Find(new Vector2(30, 30), new Vector2(350, 200), Open, W, H);
            Assert.IsNotNull(path);
            Assert.AreEqual(1, path.Count, "sin obstaculos basta un tramo recto");
            Assert.AreEqual(350f, path[0].x, 0.01f);
        }

        [Test]
        public void PathGoesAroundAnObstacleAndNeverStepsOnIt()
        {
            var path = GridPath.Find(new Vector2(60, 100), new Vector2(340, 100), Wall, W, H);
            Assert.IsNotNull(path);
            Assert.Greater(path.Count, 1);
            var from = new Vector2(60, 100);
            foreach (var p in path)
            {
                for (float t = 0; t <= 1f; t += 0.02f) Assert.IsTrue(Wall(Vector2.Lerp(from, p, t)), $"pisa el muro entre {from} y {p}");
                from = p;
            }
            Assert.IsTrue(path.Any(p => p.y > 240f), "debe pasar por el hueco");
        }

        [Test]
        public void GoalInsideAnObstacleEndsAtTheNearestWalkablePoint()
        {
            var path = GridPath.Find(new Vector2(60, 100), new Vector2(200, 100), Wall, W, H);
            Assert.IsNotNull(path);
            Assert.IsTrue(Wall(path.Last()));
            Assert.Less(Vector2.Distance(path.Last(), new Vector2(200, 100)), 40f);
        }

        [Test]
        public void ClosedOffGoalGivesNoPath()
        {
            bool Closed(Vector2 p) => Open(p) && !(p.x > 185f && p.x < 215f);        // muro completo
            Assert.IsNull(GridPath.Find(new Vector2(60, 100), new Vector2(340, 100), Closed, W, H));
        }

        [Test]
        public void SameCellReturnsTheGoalItself()
        {
            var path = GridPath.Find(new Vector2(30, 30), new Vector2(34, 33), Open, W, H);
            Assert.AreEqual(1, path.Count);
            Assert.AreEqual(34f, path[0].x, 0.01f);
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using Cantina.Data;
using Cantina.Game;
using NUnit.Framework;
using UnityEngine;

namespace Cantina.Tests
{
    /// <summary>
    /// Los esqueletos (Resources/Rig) los genera herramientas/arte/cortar.py. Si falta un personaje, una vista o una pieza,
    /// o un recorte se sale de su atlas, el juego lo dibujaria mal sin dar ningun error: aqui salta.
    /// </summary>
    public class RigTests
    {
        static IEnumerable<string> People()
        {
            GameDatabase.Reload();
            return GameDatabase.CustomerTypes.Select(c => "cliente_" + c.id).Append("jugador");
        }

        [Test]
        public void EveryCharacterHasThreeViewsWithItsPieces()
        {
            foreach (var id in People())
            {
                var c = RigLibrary.Get(id);
                Assert.IsNotNull(c, "Falta el esqueleto de " + id);
                CollectionAssert.AreEquivalent(new[] { "f", "l", "e" }, c.vistas.Select(v => v.v).ToArray(), id);
                foreach (var v in c.vistas)
                {
                    var names = v.piezas.Select(p => p.n).ToList();
                    CollectionAssert.AllItemsAreUnique(names, id + " " + v.v);
                    var needed = v.v == "l" ? new[] { "body", "head", "arm", "legN", "legF", "parpadeo", "feliz" }
                        : v.v == "f" ? new[] { "body", "head", "armL", "armR", "legL", "legR", "parpadeo", "feliz" }
                        : new[] { "body", "head", "armL", "armR", "legL", "legR" };
                    foreach (var n in needed) CollectionAssert.Contains(names, n, id + " " + v.v);
                }
            }
        }

        [Test]
        public void CatHasTailAndEyes()
        {
            var names = RigLibrary.Get("gato").vistas.Single().piezas.Select(p => p.n).ToList();
            foreach (var n in new[] { "body", "head", "cola", "parpadeo", "feliz" }) CollectionAssert.Contains(names, n);
        }

        [Test]
        public void PiecesFitInTheirAtlas()
        {
            foreach (var id in People().Append("gato"))
            {
                var tex = Resources.Load<Texture2D>("Rig/" + id);
                Assert.IsNotNull(tex, "Falta el atlas de " + id);
                foreach (var v in RigLibrary.Get(id).vistas)
                    foreach (var p in v.piezas)
                    {
                        Assert.IsTrue(p.w > 0 && p.h > 0 && p.x >= 0 && p.y >= 0 && p.x + p.w <= tex.width && p.y + p.h <= tex.height, $"{id} {v.v} {p.n} se sale del atlas {tex.width}x{tex.height}");
                        Assert.IsNotNull(RigLibrary.GetSprite(RigLibrary.Get(id), v, p, CharacterRig.Unit), $"{id} {v.v} {p.n}");
                    }
            }
        }

        [Test]
        public void EveryCharacterHasAPortrait()
        {
            foreach (var id in People().Append("gato")) Assert.IsNotNull(Resources.Load<Texture2D>("UI/Art/retrato_" + id), "Falta el retrato de " + id);
        }

        [Test]
        public void RecipeNamesSplitInTwoLines()
        {
            Assert.AreEqual("Limonada\nFresca", OrderBubble.TwoLines("Limonada Fresca"));
            Assert.AreEqual("Abrazo del\nAbuelo", OrderBubble.TwoLines("Abrazo del Abuelo"));
            Assert.AreEqual("Mojito", OrderBubble.TwoLines("Mojito"));
            Assert.AreEqual("", OrderBubble.TwoLines(""));
        }

        [Test]
        public void FontsHaveSpanishLetters()
        {
            foreach (var name in new[] { "Bangers", "Inter-SemiBold" })
            {
                var f = Resources.Load<Font>("Fonts/" + name);
                Assert.IsNotNull(f, name);
                foreach (char ch in "áéíóúñüÁÉÍÓÚÑ¡¿$%+·") Assert.IsTrue(f.HasCharacter(ch), name + " no tiene " + ch);
            }
        }
    }
}

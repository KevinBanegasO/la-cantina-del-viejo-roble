using System.Linq;
using Cantina.Data;
using NUnit.Framework;

namespace Cantina.Tests
{
    /// <summary>Comprueba que los JSON exportados de la version web se cargan completos y son coherentes.</summary>
    public class DataTests
    {
        [SetUp]
        public void SetUp() => GameDatabase.Reload();

        [Test]
        public void LoadsExpectedCounts()
        {
            Assert.AreEqual(7, GameDatabase.Ingredients.Count);
            Assert.AreEqual(13, GameDatabase.Recipes.Count);
            Assert.AreEqual(6, GameDatabase.Nights.Count);
            Assert.AreEqual(6, GameDatabase.Upgrades.Count);
            Assert.AreEqual(7, GameDatabase.CustomerTypes.Count);
            Assert.AreEqual(6, GameDatabase.CustomerShirtColors.Count);
        }

        [Test]
        public void LayoutMatchesTheWebHall()
        {
            var layout = GameDatabase.Layout;
            Assert.AreEqual(1000f, layout.canvas.width);
            Assert.AreEqual(600f, layout.canvas.height);
            Assert.AreEqual(3, layout.stools.Length);
            Assert.AreEqual(4, layout.tables.Length);
            Assert.AreEqual(14, layout.tables.Sum(t => t.seats));
            Assert.AreEqual(235f, layout.trashCan.x);
            Assert.AreEqual(22f, layout.trashCan.radius);
        }

        [Test]
        public void EveryRecipeUsesKnownIngredientsUnlockedByItsNight()
        {
            foreach (var recipe in GameDatabase.Recipes)
            {
                Assert.IsNotEmpty(recipe.ingredients, recipe.id);
                foreach (var id in recipe.ingredients)
                {
                    var ingredient = GameDatabase.GetIngredient(id);
                    Assert.IsNotNull(ingredient, $"{recipe.id}: ingrediente desconocido '{id}'");
                    Assert.LessOrEqual(ingredient.level, recipe.level, $"{recipe.id} usa '{id}' antes de que se desbloquee");
                }
            }
        }

        [Test]
        public void RecipeAndIngredientIdsAreUnique()
        {
            Assert.AreEqual(GameDatabase.Recipes.Count, GameDatabase.Recipes.Select(r => r.id).Distinct().Count());
            Assert.AreEqual(GameDatabase.Ingredients.Count, GameDatabase.Ingredients.Select(i => i.id).Distinct().Count());
            Assert.AreEqual(GameDatabase.Ingredients.Count, GameDatabase.Ingredients.Select(i => i.@short).Distinct().Count());
        }

        [Test]
        public void CustomersHaveLinesAndNames()
        {
            foreach (var type in GameDatabase.CustomerTypes)
            {
                Assert.IsNotEmpty(type.names, type.id);
                Assert.IsNotEmpty(type.greet, type.id);
                Assert.IsNotEmpty(type.thanks, type.id);
                Assert.IsNotEmpty(type.angry, type.id);
                Assert.Greater(type.patience, 0f, type.id);
            }
        }

        [Test]
        public void ColorsParse()
        {
            var beer = GameDatabase.GetIngredient("beer");
            Assert.AreEqual(0xf5 / 255f, beer.Color.r, 0.002f);
            Assert.AreEqual(0x9e / 255f, beer.Color.g, 0.002f); // #f59e0b
        }

        [Test]
        public void CanvasSpaceRoundTrips()
        {
            Assert.AreEqual(0f, CanvasSpace.ToWorld(500f, 300f).x, 1e-5f);
            Assert.AreEqual(0f, CanvasSpace.ToWorld(500f, 300f).y, 1e-5f);
            Assert.AreEqual(-5f, CanvasSpace.ToWorld(0f, 0f).x, 1e-5f);
            Assert.AreEqual(3f, CanvasSpace.ToWorld(0f, 0f).y, 1e-5f);
            var back = CanvasSpace.ToCanvas(CanvasSpace.ToWorld(235f, 555f));
            Assert.AreEqual(235f, back.x, 1e-3f);
            Assert.AreEqual(555f, back.y, 1e-3f);
        }
    }
}

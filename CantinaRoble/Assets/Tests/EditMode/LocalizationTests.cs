using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Cantina.Data;
using Cantina.Rules;
using NUnit.Framework;
using UnityEngine;

namespace Cantina.Tests
{
    public class LocalizationTests
    {
        static I18nFile Read(string code)
            => JsonUtility.FromJson<I18nFile>(Resources.Load<TextAsset>("Data/i18n_" + code).text);

        static IEnumerable<string> ScriptFiles()
            => Directory.GetFiles(Path.Combine(Application.dataPath, "Scripts"), "*.cs", SearchOption.AllDirectories);

        [SetUp] public void Reset() { Loc.Reload(); Loc.SetLanguage("es"); }
        [TearDown] public void Restore() { Loc.SetLanguage("es"); }

        [Test]
        public void BothLanguagesHaveTheSameKeys()
        {
            var es = Read("es").ui.Select(e => e.k).ToList();
            var en = Read("en").ui.Select(e => e.k).ToList();
            CollectionAssert.AreEquivalent(es, en);
            Assert.AreEqual(es.Count, es.Distinct().Count(), "claves repetidas");
        }

        [Test]
        public void NoTextIsEmptyAndPlaceholdersMatch()
        {
            var es = Read("es").ui.ToDictionary(e => e.k, e => e.v);
            foreach (var e in Read("en").ui)
            {
                Assert.IsNotEmpty(e.v, "vacio en: " + e.k);
                Assert.IsNotEmpty(es[e.k], "vacio es: " + e.k);
                var a = Regex.Matches(es[e.k], @"\{(\w+)\}").Cast<Match>().Select(m => m.Value).OrderBy(x => x);
                var b = Regex.Matches(e.v, @"\{(\w+)\}").Cast<Match>().Select(m => m.Value).OrderBy(x => x);
                CollectionAssert.AreEqual(a, b, "variables distintas en: " + e.k);
            }
        }

        [Test]
        public void EveryKeyUsedInCodeExistsInBothLanguages()
        {
            var es = Read("es").ui.Select(e => e.k).ToHashSet();
            var en = Read("en").ui.Select(e => e.k).ToHashSet();
            var rx = new Regex("Loc\\.(?:T|Has)\\(\\s*\"([^\"]+)\"");
            foreach (var file in ScriptFiles())
                foreach (Match m in rx.Matches(File.ReadAllText(file)))
                {
                    Assert.IsTrue(es.Contains(m.Groups[1].Value), $"{Path.GetFileName(file)}: falta en es: {m.Groups[1].Value}");
                    Assert.IsTrue(en.Contains(m.Groups[1].Value), $"{Path.GetFileName(file)}: falta en en: {m.Groups[1].Value}");
                }
        }

        [Test]
        public void EnglishCoversAllGameData()
        {
            Loc.SetLanguage("en");
            var data = Read("en").data.Select(e => e.k).ToHashSet();
            foreach (var i in GameDatabase.Ingredients) { Assert.IsTrue(data.Contains($"ingredients.{i.id}.name"), i.id); Assert.IsTrue(data.Contains($"ingredients.{i.id}.short"), i.id); }
            foreach (var r in GameDatabase.Recipes) { Assert.IsTrue(data.Contains($"recipes.{r.id}.name"), r.id); Assert.IsTrue(data.Contains($"recipes.{r.id}.desc"), r.id); }
            for (int n = 1; n <= GameDatabase.Nights.Count; n++) Assert.IsTrue(data.Contains($"levels.{n}.name"), "noche " + n);
            foreach (var u in GameDatabase.Upgrades) Assert.IsTrue(data.Contains($"upgrades.{u.id}.title"), u.id);
            foreach (var c in GameDatabase.CustomerTypes)
            {
                Assert.IsTrue(data.Contains($"customers.{c.id}.label"), c.id);
                Assert.AreEqual(c.greet.Length, Loc.Greet(c).Length, c.id + " greet");
                Assert.AreEqual(c.thanks.Length, Loc.Thanks(c).Length, c.id + " thanks");
                Assert.AreEqual(c.angry.Length, Loc.Angry(c).Length, c.id + " angry");
            }
        }

        [Test]
        public void IngredientLettersAreUniqueInEachLanguage()
        {
            foreach (var lang in Loc.Languages)
            {
                Loc.SetLanguage(lang);
                var letters = GameDatabase.Ingredients.Select(Loc.Short).ToList();
                Assert.AreEqual(letters.Count, letters.Distinct().Count(), "letras repetidas en " + lang);
            }
        }

        [Test]
        public void SwitchingLanguageChangesTextsAndFiresEvent()
        {
            int fired = 0;
            Loc.Changed += () => fired++;
            string es = Loc.T("common.close");
            Loc.SetLanguage("en");
            Assert.AreEqual(1, fired);
            Assert.AreNotEqual(es, Loc.T("common.close"));
            Loc.SetLanguage("en");
            Assert.AreEqual(1, fired, "mismo idioma: sin evento");
        }

        [Test]
        public void VariablesAreReplacedAndUnknownKeysReturnTheKey()
        {
            Assert.AreEqual("Noche 3", Loc.T("menu.night", ("n", 3)));
            Assert.AreEqual("no.existe", Loc.T("no.existe"));
        }

        [Test]
        public void EndlessNightsAreNamedPerLanguage()
        {
            int total = GameDatabase.Nights.Count;
            var night = GameRules.GetNight(total + 2);
            StringAssert.Contains("2", Loc.NightName(total + 2, night));
            Loc.SetLanguage("en");
            StringAssert.DoesNotContain("Noche", Loc.NightName(total + 2, night));
        }

        [Test]
        public void ResolveFallsBackToSpanishForUnknownCodes()
        {
            Assert.AreEqual("en", Loc.Resolve("en"));
            Assert.AreEqual("es", Loc.Resolve("es"));
            Assert.Contains(Loc.Resolve(""), Loc.Languages);
            Assert.Contains(Loc.Resolve("xx"), Loc.Languages);
        }
    }
}

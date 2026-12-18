using System;
using System.IO;
using Cantina.Rules;
using NUnit.Framework;

namespace Cantina.Tests
{
    public class SettingsTests
    {
        static string TempPath() => Path.Combine(Path.GetTempPath(), "cantina_settings_test_" + Guid.NewGuid().ToString("N") + ".json");

        [Test]
        public void DefaultsAreAudibleAndWithClock()
        {
            var s = new GameSettings();
            Assert.Greater(s.musicVolume, 0);
            Assert.Greater(s.sfxVolume, 0);
            Assert.IsFalse(s.noClock);
        }

        [Test]
        public void ClampKeepsVolumesInRange()
        {
            var s = new GameSettings { musicVolume = 99, sfxVolume = -4 };
            s.Clamp();
            Assert.AreEqual(GameSettings.MaxVolume, s.musicVolume);
            Assert.AreEqual(0, s.sfxVolume);
            Assert.AreEqual(1f, s.MusicGain, 0.0001f);
            Assert.AreEqual(0f, s.SfxGain, 0.0001f);
        }

        [Test]
        public void SettingsSurviveSaveAndLoad()
        {
            var path = TempPath();
            try
            {
                new GameSettings { musicVolume = 3, sfxVolume = 10, noClock = true }.Save(path);
                var loaded = GameSettings.Load(path);
                Assert.AreEqual(3, loaded.musicVolume);
                Assert.AreEqual(10, loaded.sfxVolume);
                Assert.IsTrue(loaded.noClock);
            }
            finally { if (File.Exists(path)) File.Delete(path); }
        }

        [Test]
        public void MissingFileGivesDefaults()
        {
            var s = GameSettings.Load(TempPath());
            Assert.AreEqual(new GameSettings().musicVolume, s.musicVolume);
        }

        [Test]
        public void OutOfRangeValuesInTheFileAreClampedOnLoad()
        {
            var path = TempPath();
            try
            {
                File.WriteAllText(path, "{\"musicVolume\":50,\"sfxVolume\":-2,\"noClock\":false}");
                var s = GameSettings.Load(path);
                Assert.AreEqual(GameSettings.MaxVolume, s.musicVolume);
                Assert.AreEqual(0, s.sfxVolume);
            }
            finally { if (File.Exists(path)) File.Delete(path); }
        }
    }
}

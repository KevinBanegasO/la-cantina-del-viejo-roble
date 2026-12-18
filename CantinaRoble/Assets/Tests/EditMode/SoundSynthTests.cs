using System.Linq;
using Cantina.Audio;
using NUnit.Framework;

namespace Cantina.Tests
{
    public class SoundSynthTests
    {
        static void AssertAudible(float[] d, string what)
        {
            Assert.Greater(d.Length, 100, what + ": vacio");
            Assert.IsFalse(d.Any(float.IsNaN), what + ": NaN");
            float peak = SoundSynth.Peak(d);
            Assert.Greater(peak, 0.005f, what + ": silencio");
            Assert.LessOrEqual(peak, 1.0f, what + ": satura");
        }

        [Test]
        public void EveryEffectIsAudibleAndWithinRange()
        {
            AssertAudible(SoundSynth.Bottle(), "botella");
            AssertAudible(SoundSynth.Coin(), "monedas");
            AssertAudible(SoundSynth.Bell(), "campana");
            AssertAudible(SoundSynth.Brawl(), "pelea");
            AssertAudible(SoundSynth.Voice(), "voz");
            AssertAudible(SoundSynth.Meow(), "maullido");
            AssertAudible(SoundSynth.Trash(), "basura");
        }

        [Test]
        public void LengthsMatchTheWeb()
        {
            Assert.AreEqual(0.14f, SoundSynth.Bottle().Length / (float)SoundSynth.SampleRate, 0.005f);
            Assert.AreEqual(0.75f, SoundSynth.Bell().Length / (float)SoundSynth.SampleRate, 0.005f);
            Assert.AreEqual(0.36f, SoundSynth.Brawl().Length / (float)SoundSynth.SampleRate, 0.005f);
        }

        [Test]
        public void PitchChangesTheSound()
        {
            CollectionAssert.AreNotEqual(SoundSynth.Bottle(440f), SoundSynth.Bottle(880f));
            CollectionAssert.AreNotEqual(SoundSynth.Bell(880f), SoundSynth.Bell(1500f));
            CollectionAssert.AreNotEqual(SoundSynth.Voice(130f), SoundSynth.Voice(420f));
        }

        [Test]
        public void EffectsFadeOut()
        {
            var bell = SoundSynth.Bell();
            float head = bell.Take(2000).Select(x => System.Math.Abs(x)).Max();
            float tail = bell.Skip(bell.Length - 500).Select(x => System.Math.Abs(x)).Max();
            Assert.Less(tail, head * 0.1f, "la campana debe apagarse");
        }

        [Test]
        public void AmbientLayersAreAudible()
        {
            AssertAudible(SoundSynth.Murmur(1), "murmullo");
            AssertAudible(SoundSynth.Crackle(1), "chisporroteo");
            foreach (var f in SoundSynth.LuteScale) AssertAudible(SoundSynth.Pluck(f, 0.05f, 0.45f), "laud " + f);
        }

        [Test]
        public void LuteTunesOnlyUseNotesOfTheScale()
        {
            foreach (var tune in SoundSynth.LuteTunes)
                foreach (var n in tune) Assert.That(n, Is.InRange(-1, SoundSynth.LuteScale.Length - 1));
        }

        [Test]
        public void TempoRisesWithTheNightUpToTheCap()
        {
            Assert.Greater(SoundSynth.BeatSeconds(1), SoundSynth.BeatSeconds(6));
            Assert.AreEqual(60.0 / 124, SoundSynth.BeatSeconds(50), 1e-9);
        }
    }
}

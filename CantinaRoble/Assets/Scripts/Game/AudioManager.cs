using System.Collections.Generic;
using UnityEngine;
using Cantina.Audio;
using Cantina.Rules;

namespace Cantina.Game
{
    /// <summary>
    /// Reproduce el audio del salon: efectos (SoundEvents), musica de laud que cambia con la noche y ambiente (murmullo segun
    /// los clientes sentados y chisporroteo del fuego). Todo se sintetiza al vuelo con SoundSynth; no hay archivos de audio.
    /// Volumenes: efectos = ajuste de efectos; musica y ambiente = ajuste de musica. Musica y ambiente solo suenan mientras se juega.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        SalonController salon;
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        AudioSource[] sfx;
        AudioSource[] lute;
        double[] luteBusyUntil;
        AudioSource murmur, crackle;
        AudioClip[] crackles;
        AudioClip[] plucks;
        AudioClip accent;
        double nextNote;
        int step;
        float nextCrackle;
        float murmurVolume;

        static GameSettings Settings => GameSession.Settings;

        public void Init(SalonController owner)
        {
            salon = owner;
            sfx = Pool(8);
            lute = Pool(10);
            luteBusyUntil = new double[lute.Length];

            murmur = NewSource();
            murmur.loop = true;
            murmur.volume = 0f;
            murmur.clip = MakeClip("murmullo", SoundSynth.Murmur());
            murmur.Play();
            crackle = NewSource();
            crackles = new AudioClip[4];
            for (int i = 0; i < crackles.Length; i++) crackles[i] = MakeClip("fuego" + i, SoundSynth.Crackle(100 + i));

            plucks = new AudioClip[SoundSynth.LuteScale.Length];
            for (int i = 0; i < plucks.Length; i++) plucks[i] = MakeClip("laud" + i, SoundSynth.Pluck(SoundSynth.LuteScale[i], 0.05f, 0.45f));
            accent = MakeClip("laudGrave", SoundSynth.Pluck(SoundSynth.LuteScale[0], 0.07f, 0.9f));

            SoundEvents.Played += OnSound;
        }

        void OnDestroy() => SoundEvents.Played -= OnSound;

        AudioSource NewSource()
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            return s;
        }

        AudioSource[] Pool(int n)
        {
            var pool = new AudioSource[n];
            for (int i = 0; i < n; i++) pool[i] = NewSource();
            return pool;
        }

        static AudioClip MakeClip(string name, float[] samples)
        {
            var clip = AudioClip.Create(name, samples.Length, 1, SoundSynth.SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        AudioClip Clip(string key, System.Func<float[]> make)
        {
            if (!clips.TryGetValue(key, out var clip)) clips[key] = clip = MakeClip(key, make());
            return clip;
        }

        // ---------------------------------------------------------------- efectos

        void OnSound(SoundEvent e, float param)
        {
            AudioClip clip;
            switch (e)
            {
                case SoundEvent.Pour: { float p = param > 0f ? param : 520f; clip = Clip("botella" + (int)p, () => SoundSynth.Bottle(p)); break; }
                case SoundEvent.Bell: { float f = param > 0f ? param : 1180f; clip = Clip("campana" + (int)f, () => SoundSynth.Bell(f)); break; }
                case SoundEvent.Voice: { float p = param > 0f ? param : 200f; clip = Clip("voz" + (int)p, () => SoundSynth.Voice(p)); break; }
                case SoundEvent.Coins: clip = Clip("monedas", SoundSynth.Coin); break;
                case SoundEvent.Brawl: clip = Clip("pelea", SoundSynth.Brawl); break;
                case SoundEvent.Meow: clip = Clip("maullido", SoundSynth.Meow); break;
                default: clip = Clip("basura", SoundSynth.Trash); break;
            }
            float volume = Settings.SfxGain;
            if (volume <= 0f) return;
            var src = FreeSource(sfx);
            src.clip = clip;
            src.volume = volume;
            src.Play();
        }

        static AudioSource FreeSource(AudioSource[] pool)
        {
            foreach (var s in pool) if (!s.isPlaying) return s;
            return pool[0];                                     // todos ocupados: se corta el mas antiguo
        }

        // ---------------------------------------------------------------- musica y ambiente

        void Update()
        {
            float music = Settings.MusicGain;
            bool live = salon.Playing && music > 0f;

            // Murmullo: crece con los clientes sentados; se apaga suave al pausar
            int crowd = 0;
            foreach (var c in salon.Customers) if (c.State == CustomerState.Seated) crowd++;
            float target = live ? (0.02f + crowd * 0.006f) * music : 0f;
            murmurVolume = Mathf.MoveTowards(murmurVolume, target, Time.unscaledDeltaTime * 0.1f);
            murmur.volume = murmurVolume;

            if (live && Time.unscaledTime >= nextCrackle)
            {
                nextCrackle = Time.unscaledTime + 0.1f;
                if (Random.value < 0.3f)
                {
                    crackle.clip = crackles[Random.Range(0, crackles.Length)];
                    crackle.volume = (0.02f + Random.value * 0.03f) * music * 3f;      // la web lo mezcla muy bajo; el clip ya va normalizado
                    crackle.Play();
                }
            }

            double now = AudioSettings.dspTime;
            if (!live) { nextNote = now; return; }
            double beat = SoundSynth.BeatSeconds(salon.night);
            if (nextNote < now) nextNote = now + 0.05;
            while (nextNote < now + 0.25)
            {
                PlayLute(nextNote, music);
                nextNote += beat / 2;
            }
        }

        // Dos melodias que alternan segun la noche; la primera nota de cada compas lleva el bajo
        void PlayLute(double at, float music)
        {
            var tune = SoundSynth.LuteTunes[salon.night % 2];
            int note = tune[step % tune.Length];
            bool accentBeat = step % 8 == 0;
            step++;
            if (accentBeat) Schedule(accent, at, music);
            if (note >= 0) Schedule(plucks[note], at, music);
        }

        void Schedule(AudioClip clip, double at, float volume)
        {
            for (int i = 0; i < lute.Length; i++)
            {
                if (luteBusyUntil[i] > at) continue;
                lute[i].clip = clip;
                lute[i].volume = volume;
                lute[i].PlayScheduled(at);
                luteBusyUntil[i] = at + clip.length;
                return;
            }
        }
    }
}

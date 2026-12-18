using System;
using UnityEngine;

namespace Cantina.Audio
{
    /// <summary>
    /// Sintetizador de los sonidos del juego: portado de web/src/js/audio/soundfx.js (que usa Web Audio), asi suenan igual y no
    /// hacen falta archivos. Genera muestras mono en memoria; AudioManager las convierte en AudioClip. Sin dependencias del motor, se prueba en EditMode.
    /// </summary>
    public static class SoundSynth
    {
        public const int SampleRate = 44100;

        public enum Wave { Sine, Triangle, Saw, Square }

        // Notas del laud de la musica de taberna (soundfx.js: playLute)
        public static readonly float[] LuteScale = { 146.83f, 164.81f, 174.61f, 196f, 220f, 233.08f, 261.63f, 293.66f, 329.63f, 349.23f, 392f, 440f };
        public static readonly int[][] LuteTunes =
        {
            new[] { 4, 7, 9, 7, 6, 4, 3, 4, 4, 7, 9, 10, 9, 7, 6, 3 },
            new[] { 7, -1, 9, 7, 6, 7, 4, -1, 3, 4, 6, -1, 7, 6, 4, 3 }
        };

        // ------------------------------------------------------------ bloques

        static float Osc(Wave wave, double phase)
        {
            double p = phase - Math.Floor(phase);                       // 0..1
            switch (wave)
            {
                case Wave.Triangle: return (float)(p < 0.5 ? 4 * p - 1 : 3 - 4 * p);
                case Wave.Saw: return (float)(2 * p - 1);
                case Wave.Square: return p < 0.5 ? 1f : -1f;
                default: return (float)Math.Sin(2 * Math.PI * p);
            }
        }

        /// <summary>Anade un oscilador a <paramref name="data"/>: frecuencia f0 -> f1 en freqRampTime s (exponencial) y volumen v0 que cae a v1 (exponencial) en volRampTime s.</summary>
        static void AddTone(float[] data, Wave wave, double start, double length,
                            float f0, float f1, double freqRampTime, bool linearFreq,
                            float v0, float v1, double volRampTime)
        {
            int s0 = (int)(start * SampleRate);
            int n = (int)(length * SampleRate);
            double phase = 0;
            for (int i = 0; i < n && s0 + i < data.Length; i++)
            {
                double t = (double)i / SampleRate;
                double ft = freqRampTime <= 0 ? 1 : Math.Min(1, t / freqRampTime);
                double f = linearFreq ? f0 + (f1 - f0) * ft : f0 * Math.Pow(f1 / f0, ft);
                phase += f / SampleRate;
                double vol = v0 * Math.Pow(v1 / v0, Math.Min(1, t / volRampTime));
                data[s0 + i] += Osc(wave, phase) * (float)vol;
            }
        }

        static float[] Buffer(double seconds) => new float[(int)(seconds * SampleRate)];

        // ------------------------------------------------------------ efectos (mismos numeros que la web)

        /// <summary>Botella / servir liquido: seno que sube un 45 % en 90 ms.</summary>
        public static float[] Bottle(float pitch = 520f)
        {
            var d = Buffer(0.14);
            AddTone(d, Wave.Sine, 0, 0.14, pitch, pitch * 1.45f, 0.09, false, 0.18f, 0.001f, 0.14);
            return d;
        }

        /// <summary>Monedas: dos notas de triangulo, la segunda 60 ms despues.</summary>
        public static float[] Coin()
        {
            var d = Buffer(0.06 + 0.28);
            float[] freqs = { 987.77f, 1318.51f };
            for (int i = 0; i < freqs.Length; i++)
                AddTone(d, Wave.Triangle, i * 0.06, 0.28, freqs[i], freqs[i], 0, false, 0.22f, 0.001f, 0.28);
            return d;
        }

        /// <summary>Campana: tres parciales (1, 2,02 y 2,98 veces la frecuencia) que se apagan en 0,75 s.</summary>
        public static float[] Bell(float freq = 1180f)
        {
            var d = Buffer(0.75);
            float[] mult = { 1f, 2.02f, 2.98f };
            for (int i = 0; i < mult.Length; i++)
                AddTone(d, Wave.Sine, 0, 0.75, freq * mult[i], freq * mult[i], 0, false, 0.22f / (i + 1), 0.0008f, 0.75);
            return d;
        }

        /// <summary>Golpe grave de pelea o error: sierra que baja de 140 a 48 Hz.</summary>
        public static float[] Brawl()
        {
            var d = Buffer(0.36);
            AddTone(d, Wave.Saw, 0, 0.36, 140f, 48f, 0.35, false, 0.25f, 0.001f, 0.36);
            return d;
        }

        /// <summary>Voz de cliente: balbuceo de tres notas cortas segun el tono del tipo de cliente.</summary>
        public static float[] Voice(float pitch = 200f)
        {
            var d = Buffer(0.07 * 2 + 0.07);
            float[] mult = { 1f, 1.25f, 1.1f };
            for (int i = 0; i < mult.Length; i++)
                AddTone(d, Wave.Triangle, i * 0.07, 0.07, pitch * mult[i], pitch * mult[i], 0, false, 0.06f, 0.001f, 0.06);
            return d;
        }

        /// <summary>Maullido del gato: seno que sube y baja con ataque suave.</summary>
        public static float[] Meow()
        {
            var d = Buffer(0.55);
            int n = d.Length;
            double phase = 0;
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SampleRate;
                double f = t < 0.18 ? 520 + (880 - 520) * (t / 0.18) : 880 + (480 - 880) * Math.Min(1, (t - 0.18) / (0.5 - 0.18));
                phase += f / SampleRate;
                double vol = t < 0.08 ? 0.001 + (0.11 - 0.001) * (t / 0.08) : 0.11 * Math.Pow(0.001 / 0.11, Math.Min(1, (t - 0.08) / (0.52 - 0.08)));
                d[i] = Osc(Wave.Sine, phase) * (float)vol;
            }
            return d;
        }

        /// <summary>Descarte en la basura: cuadrada que baja de 220 a 95 Hz.</summary>
        public static float[] Trash()
        {
            var d = Buffer(0.15);
            AddTone(d, Wave.Square, 0, 0.15, 220f, 95f, 0.14, false, 0.12f, 0.001f, 0.15);
            return d;
        }

        // ------------------------------------------------------------ musica y ambiente

        /// <summary>Nota pulsada del laud: triangulo con filtro paso bajo a 1800 Hz y caida exponencial.</summary>
        public static float[] Pluck(float freq, float vol, float length)
        {
            var d = Buffer(length + 0.05);
            AddTone(d, Wave.Triangle, 0, length + 0.05, freq, freq, 0, false, vol, 0.001f, length);
            Filter(d, FilterType.LowPass, 1800f, 0.707f);
            return d;
        }

        /// <summary>Murmullo de gente: ruido filtrado en 360 Hz, listo para reproducir en bucle.</summary>
        public static float[] Murmur(double seconds = 3, int seed = 7)
        {
            var d = Noise(seconds, seed);
            Filter(d, FilterType.BandPass, 360f, 0.6f);
            Normalize(d, 1f);
            return d;
        }

        /// <summary>Chisporroteo breve de la chimenea: ruido agudo de 50 ms.</summary>
        public static float[] Crackle(int seed)
        {
            var d = Noise(0.05, seed);
            Filter(d, FilterType.HighPass, 2200f, 0.707f);
            Normalize(d, 1f);
            for (int i = 0; i < d.Length; i++) d[i] *= (float)Math.Pow(0.001, (double)i / SampleRate / 0.04);
            return d;
        }

        static float[] Noise(double seconds, int seed)
        {
            var rng = new System.Random(seed);
            var d = Buffer(seconds);
            for (int i = 0; i < d.Length; i++) d[i] = (float)(rng.NextDouble() * 2 - 1);
            return d;
        }

        // ------------------------------------------------------------ filtros (biquad RBJ)

        public enum FilterType { LowPass, HighPass, BandPass }

        public static void Filter(float[] data, FilterType type, float freq, float q)
        {
            double w0 = 2 * Math.PI * freq / SampleRate, cos = Math.Cos(w0), alpha = Math.Sin(w0) / (2 * q);
            double b0, b1, b2, a0 = 1 + alpha, a1 = -2 * cos, a2 = 1 - alpha;
            switch (type)
            {
                case FilterType.HighPass: b0 = (1 + cos) / 2; b1 = -(1 + cos); b2 = (1 + cos) / 2; break;
                case FilterType.BandPass: b0 = alpha; b1 = 0; b2 = -alpha; break;
                default: b0 = (1 - cos) / 2; b1 = 1 - cos; b2 = (1 - cos) / 2; break;
            }
            double x1 = 0, x2 = 0, y1 = 0, y2 = 0;
            for (int i = 0; i < data.Length; i++)
            {
                double x = data[i];
                double y = (b0 * x + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2) / a0;
                x2 = x1; x1 = x; y2 = y1; y1 = y;
                data[i] = (float)y;
            }
        }

        static void Normalize(float[] d, float peak)
        {
            float max = 0f;
            foreach (var v in d) max = Mathf.Max(max, Mathf.Abs(v));
            if (max < 1e-6f) return;
            float k = peak / max;
            for (int i = 0; i < d.Length; i++) d[i] *= k;
        }

        public static float Peak(float[] d)
        {
            float max = 0f;
            foreach (var v in d) max = Mathf.Max(max, Mathf.Abs(v));
            return max;
        }

        /// <summary>Segundos por pulso de la musica: sube con la noche, con tope de 124 pulsos por minuto (soundfx.js).</summary>
        public static double BeatSeconds(int night) => 60.0 / Math.Min(124, 70 + night * 7);
    }
}

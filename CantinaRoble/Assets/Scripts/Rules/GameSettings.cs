using System;
using System.IO;
using UnityEngine;

namespace Cantina.Rules
{
    /// <summary>
    /// Ajustes y accesibilidad del jugador (core/settings.js en la web), guardados en settings.json.
    /// Los volumenes se guardan ya aunque no suene nada hasta la fase de audio.
    /// </summary>
    [Serializable]
    public class GameSettings
    {
        public const int MaxVolume = 10;
        public static readonly float[] TextScales = { 1f, 1.15f, 1.25f };           // Normal, Grande, Muy grande
        public static readonly float[] PatienceFactors = { 1f, 1.5f, 2f, 0f };      // Normal, 50 % mas, el doble, sin limite (0)

        public string lang = "";            // "" = automatico (idioma del sistema)
        public int musicVolume = 7;         // 0..10
        public int sfxVolume = 8;           // 0..10
        public int textScale;               // indice en TextScales
        public bool highContrast;
        public bool letters = false;        // letras en los ingredientes para no depender del color (opcion de accesibilidad)
        public bool alwaysHints;            // ver los ingredientes de cada pedido en todas las noches
        public bool calm;                   // reducir movimiento y destellos
        public bool captions;               // subtitulos de los sonidos
        public int patience;                // indice en PatienceFactors
        public bool noClock;                // la noche termina al llegar a la cuota
        public int touch;                   // controles tactiles en pantalla: 0 automatico, 1 siempre, 2 nunca

        public float MusicGain => musicVolume / (float)MaxVolume;
        public float SfxGain => sfxVolume / (float)MaxVolume;
        public float TextScale => TextScales[Mathf.Clamp(textScale, 0, TextScales.Length - 1)];
        public float PatienceFactor => PatienceFactors[Mathf.Clamp(patience, 0, PatienceFactors.Length - 1)];

        public void Clamp()
        {
            musicVolume = Mathf.Clamp(musicVolume, 0, MaxVolume);
            sfxVolume = Mathf.Clamp(sfxVolume, 0, MaxVolume);
            textScale = Mathf.Clamp(textScale, 0, TextScales.Length - 1);
            patience = Mathf.Clamp(patience, 0, PatienceFactors.Length - 1);
            touch = Mathf.Clamp(touch, 0, 2);
            if (lang == null) lang = "";
        }

        public static GameSettings Load(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    var s = JsonUtility.FromJson<GameSettings>(File.ReadAllText(path));
                    if (s != null) { s.Clamp(); return s; }
                }
            }
            catch (Exception e) { Debug.LogWarning("[Cantina] No se pudieron leer los ajustes: " + e.Message); }
            return new GameSettings();
        }

        public void Save(string path)
        {
            try
            {
                Clamp();
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, JsonUtility.ToJson(this));
            }
            catch (Exception e) { Debug.LogWarning("[Cantina] No se pudieron guardar los ajustes: " + e.Message); }
        }
    }
}

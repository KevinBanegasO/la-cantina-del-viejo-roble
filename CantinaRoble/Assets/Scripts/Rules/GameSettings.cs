using System;
using System.IO;
using UnityEngine;

namespace Cantina.Rules
{
    /// <summary>
    /// Ajustes del jugador (core/settings.js en la web), guardados en settings.json.
    /// Los volumenes se guardan ya aunque no suene nada hasta la fase 9 (audio); "sin reloj" funciona desde ahora.
    /// </summary>
    [Serializable]
    public class GameSettings
    {
        public const int MaxVolume = 10;

        public int musicVolume = 7;     // 0..10
        public int sfxVolume = 8;       // 0..10
        public bool noClock;            // la noche termina al llegar a la cuota (accesibilidad)

        public float MusicGain => musicVolume / (float)MaxVolume;
        public float SfxGain => sfxVolume / (float)MaxVolume;

        public void Clamp()
        {
            musicVolume = Mathf.Clamp(musicVolume, 0, MaxVolume);
            sfxVolume = Mathf.Clamp(sfxVolume, 0, MaxVolume);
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

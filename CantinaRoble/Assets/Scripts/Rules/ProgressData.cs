using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Cantina.Rules
{
    /// <summary>
    /// Progreso guardado: noche mas alta desbloqueada y mejores estrellas por noche (localStorage en la web).
    /// Las noches del modo infinito no se guardan, igual que en la web.
    /// </summary>
    [Serializable]
    public class ProgressData
    {
        public int unlocked = 1;
        public int[] stars = new int[0];

        public int StarsFor(int night) => night >= 1 && night <= stars.Length ? stars[night - 1] : 0;
        public int TotalStars => stars.Sum();

        public void RecordNight(int night, int earnedStars, int totalNights)
        {
            if (night < 1 || night > totalNights) return;
            if (stars.Length < totalNights) Array.Resize(ref stars, totalNights);
            stars[night - 1] = Math.Max(stars[night - 1], earnedStars);
            unlocked = Math.Max(unlocked, Math.Min(totalNights, night + 1));
        }

        public static ProgressData Load(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    var data = JsonUtility.FromJson<ProgressData>(File.ReadAllText(path));
                    if (data != null && data.unlocked >= 1)
                    {
                        if (data.stars == null) data.stars = new int[0];
                        return data;
                    }
                }
            }
            catch (Exception e) { Debug.LogWarning("[Cantina] No se pudo leer el progreso: " + e.Message); }
            return new ProgressData();
        }

        public void Save(string path)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, JsonUtility.ToJson(this));
            }
            catch (Exception e) { Debug.LogWarning("[Cantina] No se pudo guardar el progreso: " + e.Message); }
        }
    }
}

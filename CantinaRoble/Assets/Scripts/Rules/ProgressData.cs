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

        // Progreso entre partidas (solo Unity): al perder se empieza de nuevo en la noche 1 pero se conservan las mejoras
        public RunState meta = new RunState();    // mejoras compradas (el oro, la noche y lo servido se ponen a cero al empezar)
        public int bestNight;                     // noche mas alta superada en cualquier partida
        public int runs;                          // partidas terminadas (perdidas)

        public void RecordBest(int night) => bestNight = Math.Max(bestNight, night);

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
                        if (data.meta == null) data.meta = new RunState();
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

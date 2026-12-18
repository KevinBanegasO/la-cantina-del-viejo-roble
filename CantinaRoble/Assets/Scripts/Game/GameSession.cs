using System.IO;
using UnityEngine;
using Cantina.Rules;

namespace Cantina.Game
{
    /// <summary>Datos que sobreviven al recargar la escena entre pantallas: partida en curso, copia para reintentar y progreso.</summary>
    public static class GameSession
    {
        public static RunState Run = new RunState();
        public static RunState Snapshot = new RunState();     // estado al empezar la noche, para reintentarla
        public static SalonPhase NextPhase = SalonPhase.Menu;  // pantalla con la que arranca la escena al cargarse

        static ProgressData progress;
        static GameSettings settings;

        public static string ProgressPath => Path.Combine(Application.persistentDataPath, "progress.json");
        public static ProgressData Progress => progress ?? (progress = ProgressData.Load(ProgressPath));
        public static void SaveProgress() => Progress.Save(ProgressPath);

        /// <summary>Partida nueva: noche 1 con las mejoras conservadas.</summary>
        public static RunState NewRunState() => RunState.FreshRun(Progress.meta);

        /// <summary>Guarda las mejoras de la partida actual para conservarlas aunque se pierda o se cierre el juego.</summary>
        public static void SaveMeta()
        {
            Progress.meta = Run.Clone();
            SaveProgress();
        }

        public static string SettingsPath => Path.Combine(Application.persistentDataPath, "settings.json");
        public static GameSettings Settings => settings ?? (settings = GameSettings.Load(SettingsPath));
        public static void SaveSettings() => Settings.Save(SettingsPath);

        // Con "Enter Play Mode sin recargar dominio" los estaticos sobrevivirian entre ejecuciones
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Run = new RunState();
            Snapshot = new RunState();
            NextPhase = SalonPhase.Menu;
            progress = null;
            settings = null;
        }
    }
}

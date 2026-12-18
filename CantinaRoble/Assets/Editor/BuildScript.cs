using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Cantina.EditorTools
{
    /// <summary>
    /// Menu Cantina > Construir para Windows. Construye solo la escena Salon (Build Settings tenia SampleScene)
    /// y deja el resultado en CantinaRoble/Builds/Windows/. El resumen sale en la consola y en Logs/Editor.log
    /// con el prefijo "[Cantina] Build".
    /// </summary>
    public static class BuildScript
    {
        const string ScenePath = "Assets/Scenes/Salon.unity";
        const string OutputDir = "Builds/Windows";
        const string ExeName = "LaCantinaDelViejoRoble.exe";

        [MenuItem("Cantina/Construir para Windows")]
        public static void BuildWindows()
        {
            if (!File.Exists(ScenePath))
            {
                Debug.LogError("[Cantina] Build: no existe " + ScenePath + ". Usa Cantina > Crear escena Salon.");
                return;
            }

            // Que Build Settings coincida con lo que se construye (solo el salon).
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            Directory.CreateDirectory(OutputDir);
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = Path.Combine(OutputDir, ExeName),
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            var s = report.summary;
            if (s.result == BuildResult.Succeeded)
                Debug.Log($"[Cantina] Build OK: {s.outputPath} ({s.totalSize / (1024 * 1024)} MB, {s.totalTime.TotalSeconds:0} s, {s.totalWarnings} avisos)");
            else
                Debug.LogError($"[Cantina] Build FALLIDA: {s.result} ({s.totalErrors} errores, {s.totalWarnings} avisos). Mira Logs/Editor.log.");
        }
    }
}

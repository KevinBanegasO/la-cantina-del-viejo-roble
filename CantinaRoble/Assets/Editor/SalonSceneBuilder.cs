using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Cantina.Game;

namespace Cantina.EditorTools
{
    /// <summary>Menu Cantina > Crear escena Salon: genera (o abre) Assets/Scenes/Salon.unity y la anade a Build Settings.</summary>
    public static class SalonSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/Salon.unity";

        [MenuItem("Cantina/Crear escena Salon")]
        public static void CreateOrOpen()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            if (File.Exists(ScenePath))
            {
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                Debug.Log("[Cantina] Escena Salon ya existia: abierta.");
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = new GameObject("Main Camera") { tag = "MainCamera" };
            cam.AddComponent<Camera>();
            cam.AddComponent<AudioListener>();

            new GameObject("SalonController").AddComponent<SalonController>();

            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);

            var scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.All(s => s.path != ScenePath))
            {
                scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }
            Debug.Log("[Cantina] Escena Salon creada en " + ScenePath + ". Pulsa Play.");
        }
    }
}

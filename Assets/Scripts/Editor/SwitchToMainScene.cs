using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace DefaultNamespace
{
    [InitializeOnLoad]
    public class SwitchToMainScene
    {
        static SwitchToMainScene()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode)
            {
                // Get the first scene from the build settings
                var scenes = EditorBuildSettings.scenes;
                if (scenes.Length == 0)
                {
                    return; // No scenes in build settings
                }

                var firstScenePath = scenes[0].path;
                var currentScene = SceneManager.GetActiveScene();

                // Check if the current scene is not the first scene in build settings
                if (currentScene.path != firstScenePath)
                {
                    // Save current scene if it has changes
                    if (currentScene.isDirty)
                    {
                        EditorSceneManager.SaveScene(currentScene);
                    }

                    // Switch to the first scene
                    EditorSceneManager.OpenScene(firstScenePath);
                }
            }
        }
    }
}

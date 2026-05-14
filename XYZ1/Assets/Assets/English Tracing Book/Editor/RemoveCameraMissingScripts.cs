using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace IndieStudio.EnglishTracingBook.Editors
{
    [InitializeOnLoad]
    public class RemoveCameraMissingScripts
    {
        static RemoveCameraMissingScripts()
        {
            EditorSceneManager.sceneOpened -= OnSceneOpened;
            EditorSceneManager.sceneOpened += OnSceneOpened;
        }

        private static void OnSceneOpened(Scene scene, OpenSceneMode mode)
        {
            var allObjects = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);

            foreach (var obj in allObjects)
            {
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(obj.gameObject);
            }
        }
    }
}

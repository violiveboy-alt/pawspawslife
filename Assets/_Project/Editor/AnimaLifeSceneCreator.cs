#nullable enable
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AnimaLife.Presentation.Editor
{
    public static class AnimaLifeSceneCreator
    {
        [MenuItem("AnimaLife/Create Demo World")]
        public static void CreateDemoWorld()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject root = new GameObject("AnimaLife World");
            root.AddComponent<AnimaLifeBootstrap>();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, "Assets/_Project/Scenes/AnimaLifeDemo.unity");
            Selection.activeGameObject = root;
            Debug.Log("AnimaLife demo scene created. Press Play to simulate residents.");
        }
    }
}
#endif

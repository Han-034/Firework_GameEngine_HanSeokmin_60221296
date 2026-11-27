using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
static class FireworksStartScene
{
    static FireworksStartScene()
    {
        EditorApplication.delayCall += () =>
        {
            EditorSceneManager.playModeStartScene =
                AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/MainMenuScene.unity");
        };
    }
}

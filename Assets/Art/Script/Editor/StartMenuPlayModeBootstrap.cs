using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public static class StartMenuPlayModeBootstrap
{
    private const string StartMenuScenePath = "Assets/Scenes/StartMenu.unity";

    static StartMenuPlayModeBootstrap()
    {
        SceneAsset startMenuScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(StartMenuScenePath);

        if (startMenuScene != null)
            EditorSceneManager.playModeStartScene = startMenuScene;
    }
}

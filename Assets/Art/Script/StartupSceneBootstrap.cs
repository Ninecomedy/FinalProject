using UnityEngine;
using UnityEngine.SceneManagement;

public static class StartupSceneBootstrap
{
    private const string StartMenuSceneName = "StartMenu";
    private const string StartMenuScenePath = "Assets/Scenes/StartMenu.unity";
    private static bool hasEnsuredStartMenu;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureStartMenuLoadsFirst()
    {
        if (hasEnsuredStartMenu)
            return;

        hasEnsuredStartMenu = true;
        Scene activeScene = SceneManager.GetActiveScene();

        if (!activeScene.IsValid())
            return;

        if (activeScene.name == StartMenuSceneName || activeScene.path == StartMenuScenePath)
            return;

        int buildIndex = SceneUtility.GetBuildIndexByScenePath(StartMenuScenePath);

        if (buildIndex < 0)
        {
            Debug.LogWarning("StartMenu scene is missing from Build Settings.");
            return;
        }

        SceneManager.LoadScene(buildIndex);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class VictorySceneController : MonoBehaviour
{
    private const string StartMenuSceneName = "StartMenu";
    private const string StartMenuScenePath = "Assets/Scenes/StartMenu.unity";
    private bool isLoading;

    private void OnGUI()
    {
        Rect labelRect = new Rect(0f, Screen.height * 0.36f, Screen.width, 80f);
        GUIStyle labelStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Max(20, Mathf.RoundToInt(Screen.height * 0.04f)),
            normal = { textColor = Color.white }
        };

        GUI.Label(labelRect, "You defeated all 3 monsters", labelStyle);

        Rect buttonRect = GetMenuButtonRect();
        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = Mathf.Max(22, Mathf.RoundToInt(buttonRect.height * 0.32f)),
            alignment = TextAnchor.MiddleCenter
        };

        if (GUI.Button(buttonRect, "Back To Menu", buttonStyle))
            TryLoadStartMenu();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame))
            TryLoadStartMenu();

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && IsPointerInsideButton(mouse.position.ReadValue()))
            TryLoadStartMenu();

        Touchscreen touchscreen = Touchscreen.current;
        if (touchscreen != null && touchscreen.primaryTouch.press.wasPressedThisFrame && IsPointerInsideButton(touchscreen.primaryTouch.position.ReadValue()))
            TryLoadStartMenu();
    }

    private Rect GetMenuButtonRect()
    {
        float buttonWidth = Mathf.Min(360f, Screen.width * 0.48f);
        float buttonHeight = Mathf.Min(90f, Screen.height * 0.12f);
        return new Rect(
            (Screen.width - buttonWidth) * 0.5f,
            Screen.height * 0.56f,
            buttonWidth,
            buttonHeight
        );
    }

    private bool IsPointerInsideButton(Vector2 screenPosition)
    {
        Vector2 guiPosition = new Vector2(screenPosition.x, Screen.height - screenPosition.y);
        return GetMenuButtonRect().Contains(guiPosition);
    }

    private void TryLoadStartMenu()
    {
        if (isLoading)
            return;

        isLoading = true;
        LoadStartMenu();
    }

    private static void LoadStartMenu()
    {
        int buildIndex = SceneUtility.GetBuildIndexByScenePath(StartMenuScenePath);

        if (buildIndex >= 0)
        {
            SceneManager.LoadScene(buildIndex);
            return;
        }

        Debug.LogWarning("StartMenu scene is not in Build Settings by path, trying by scene name instead.");
        SceneManager.LoadScene(StartMenuSceneName);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    private const string MainSceneName = "Main";
    private const string MainScenePath = "Assets/Art/Main.unity";
    private bool isLoading;

    private void OnGUI()
    {
        Rect buttonRect = GetPlayButtonRect();

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = Mathf.Max(24, Mathf.RoundToInt(buttonRect.height * 0.35f)),
            alignment = TextAnchor.MiddleCenter
        };

        if (GUI.Button(buttonRect, "Play", buttonStyle))
            TryLoadMainScene();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame))
            TryLoadMainScene();

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && IsPointerInsideButton(mouse.position.ReadValue()))
            TryLoadMainScene();

        Touchscreen touchscreen = Touchscreen.current;
        if (touchscreen != null && touchscreen.primaryTouch.press.wasPressedThisFrame && IsPointerInsideButton(touchscreen.primaryTouch.position.ReadValue()))
            TryLoadMainScene();
    }

    private Rect GetPlayButtonRect()
    {
        float buttonWidth = Mathf.Min(320f, Screen.width * 0.45f);
        float buttonHeight = Mathf.Min(90f, Screen.height * 0.12f);
        return new Rect(
            (Screen.width - buttonWidth) * 0.5f,
            (Screen.height - buttonHeight) * 0.5f,
            buttonWidth,
            buttonHeight
        );
    }

    private bool IsPointerInsideButton(Vector2 screenPosition)
    {
        Vector2 guiPosition = new Vector2(screenPosition.x, Screen.height - screenPosition.y);
        return GetPlayButtonRect().Contains(guiPosition);
    }

    private void TryLoadMainScene()
    {
        if (isLoading)
            return;

        isLoading = true;
        LoadMainScene();
    }

    private static void LoadMainScene()
    {
        int buildIndex = SceneUtility.GetBuildIndexByScenePath(MainScenePath);

        if (buildIndex >= 0)
        {
            SceneManager.LoadScene(buildIndex);
            return;
        }

        Debug.LogWarning("Main scene is not in Build Settings by path, trying by scene name instead.");
        SceneManager.LoadScene(MainSceneName);
    }
}

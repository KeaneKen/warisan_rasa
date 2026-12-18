using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Goes back to the menu scene from a UI button (OnClick) or from the Android back button.
public class BackToMenu : MonoBehaviour
{
    public const string DefaultMenuSceneName = "MainAppUI";

    [Tooltip("Scene to open. It must be in File > Build Profiles > Scene List.")]
    public string menuSceneName = DefaultMenuSceneName;

    void Update()
    {
        // The Input System reports the Android back button as the Escape key of the Keyboard device.
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            GoBackToMenu();
        }
    }

    public void GoBackToMenu()
    {
        if (string.IsNullOrWhiteSpace(menuSceneName))
        {
            Debug.LogWarning($"BackToMenu on '{name}': menuSceneName is empty. Fill it in the Inspector.", this);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(menuSceneName))
        {
            Debug.LogWarning(
                $"BackToMenu on '{name}': scene '{menuSceneName}' is not in the Build Settings scene list. " +
                "Add it in File > Build Profiles > Scene List.", this);
            return;
        }

        SceneManager.LoadScene(menuSceneName);
    }
}

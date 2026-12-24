using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>F4 switches between full screen and a 4:3 window, to show the UI adapting.</summary>
public class AspectToggle : MonoBehaviour
{
    private bool fourByThree;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        DontDestroyOnLoad(new GameObject(nameof(AspectToggle), typeof(AspectToggle)));
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.f4Key.wasPressedThisFrame) return;

        fourByThree = !fourByThree;
        Resolution screen = Screen.currentResolution;

        if (fourByThree)
        {
            int height = Mathf.RoundToInt(screen.height * 0.8f);
            Screen.SetResolution(height * 4 / 3, height, FullScreenMode.Windowed);
        }
        else
        {
            Screen.SetResolution(screen.width, screen.height, FullScreenMode.FullScreenWindow);
        }
    }
}

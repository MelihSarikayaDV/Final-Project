using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Play, Settings and Quit.</summary>
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private CanvasGroup menuGroup;
    [SerializeField] private SettingsPanel settingsPanel;
    [SerializeField] private SceneFader fader;

    private void Start()
    {
        settingsPanel.gameObject.SetActive(false);
        playButton.onClick.AddListener(() => fader.LoadScene("Game"));
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(QuitGame);
        settingsPanel.Closed += () => menuGroup.interactable = true;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) settingsPanel.Close();
    }

    private void OpenSettings()
    {
        menuGroup.interactable = false;
        settingsPanel.Open();
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

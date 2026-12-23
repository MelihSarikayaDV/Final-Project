using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Freezes the game and offers Resume, Settings and Main Menu.</summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private RectTransform window;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private SettingsPanel settingsPanel;
    [SerializeField] private SceneFader fader;

    public bool IsPaused { get; private set; }

    private void Awake()
    {
        resumeButton.onClick.AddListener(Resume);
        settingsButton.onClick.AddListener(OpenSettings);
        mainMenuButton.onClick.AddListener(() => fader.LoadScene("MainMenu"));
        settingsPanel.Closed += () => group.interactable = true;
    }

    /// <summary>ESC: close settings first, otherwise toggle pause.</summary>
    public void HandleEscape()
    {
        if (settingsPanel.IsOpen) settingsPanel.Close();
        else if (IsPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        if (IsPaused) return;

        IsPaused = true;
        Time.timeScale = 0f;
        gameObject.SetActive(true);
        group.DOKill();
        window.DOKill();
        group.alpha = 0f;
        group.interactable = true;
        window.localScale = Vector3.one * 0.8f;
        group.DOFade(1f, 0.2f).SetUpdate(true);
        window.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    private void Resume()
    {
        if (!IsPaused) return;

        IsPaused = false;
        Time.timeScale = 1f;
        group.interactable = false;
        group.DOKill();
        group.DOFade(0f, 0.15f).SetUpdate(true).OnComplete(() => gameObject.SetActive(false));
    }

    private void OpenSettings()
    {
        group.interactable = false;
        settingsPanel.Open();
    }
}

using System;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Settings window with animated open and close.</summary>
public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private RectTransform window;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text volumeValueText;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Button backButton;

    public bool IsOpen { get; private set; }
    public event Action Closed;

    private bool initialized;

    private void Initialize()
    {
        if (initialized) return;
        initialized = true;

        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(QualitySettings.names.ToList());
        volumeSlider.SetValueWithoutNotify(GameSettings.Volume);
        musicToggle.SetIsOnWithoutNotify(GameSettings.MusicOn);
        qualityDropdown.SetValueWithoutNotify(GameSettings.Quality);
        ShowVolume(GameSettings.Volume);

        volumeSlider.onValueChanged.AddListener(value =>
        {
            GameSettings.Volume = value;
            ShowVolume(value);
            volumeValueText.transform.DOKill(true);
            volumeValueText.transform.DOPunchScale(Vector3.one * 0.2f, 0.15f).SetUpdate(true);
        });
        musicToggle.onValueChanged.AddListener(value => GameSettings.MusicOn = value);
        qualityDropdown.onValueChanged.AddListener(value => GameSettings.Quality = value);
        backButton.onClick.AddListener(Close);
    }

    public void Open()
    {
        gameObject.SetActive(true);
        Initialize();
        IsOpen = true;
        group.DOKill();
        window.DOKill();
        group.alpha = 0f;
        group.interactable = true;
        window.localScale = Vector3.one * 0.8f;
        group.DOFade(1f, 0.25f).SetUpdate(true);
        window.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void Close()
    {
        if (!IsOpen) return;

        IsOpen = false;
        group.interactable = false;
        group.DOKill();
        window.DOKill();
        window.DOScale(0.85f, 0.15f).SetEase(Ease.InBack).SetUpdate(true);
        group.DOFade(0f, 0.15f).SetUpdate(true).OnComplete(() =>
        {
            gameObject.SetActive(false);
            PlayerPrefs.Save();
            Closed?.Invoke();
        });
    }

    private void ShowVolume(float value)
    {
        volumeValueText.text = $"{Mathf.RoundToInt(value * 100f)}%";
    }
}

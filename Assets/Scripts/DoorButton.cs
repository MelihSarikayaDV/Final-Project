using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One apartment door on the floor.</summary>
public class DoorButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image image;
    [SerializeField] private TMP_Text numberText;
    [SerializeField] private RectTransform content;
    [SerializeField] private Color idleColor;
    [SerializeField] private Color correctColor;
    [SerializeField] private Color wrongColor;

    private Tween peek;

    public string Number => numberText.text;
    public bool IsOpen => numberText.enabled;
    public event Action<DoorButton> Clicked;

    private void Awake()
    {
        button.onClick.AddListener(() => Clicked?.Invoke(this));
    }

    public void SetNumber(string number)
    {
        numberText.text = number;
        content.DOKill(true);
        content.DOPunchScale(Vector3.one * 0.06f, 0.2f).SetLink(gameObject);
    }

    /// <summary>Opens or hides the number on the plate.</summary>
    public void ShowNumber(bool visible)
    {
        peek?.Kill();
        numberText.enabled = visible;
        if (!visible) return;

        content.DOKill(true);
        content.DOPunchScale(Vector3.one * 0.06f, 0.2f).SetLink(gameObject);
    }

    /// <summary>Shows the number for a moment, then hides it again.</summary>
    public void Peek(float seconds)
    {
        ShowNumber(true);
        peek = DOVirtual.DelayedCall(seconds, () => ShowNumber(false), false).SetLink(gameObject);
    }

    public void ShowCorrect()
    {
        Flash(correctColor);
    }

    public void ShowWrong()
    {
        Flash(wrongColor);
        content.DOKill(true);
        content.DOShakeAnchorPos(0.4f, new Vector2(22f, 0f), 30).SetLink(gameObject);
    }

    private void Flash(Color color)
    {
        image.DOKill();
        image.color = color;
        image.DOColor(idleColor, 0.5f).SetDelay(0.15f).SetLink(gameObject);
    }
}

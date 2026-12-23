using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Cross-fades the "on" look of a switch style toggle.</summary>
public class SwitchView : MonoBehaviour
{
    [SerializeField] private Toggle toggle;
    [SerializeField] private CanvasGroup onGroup;

    private void OnEnable()
    {
        onGroup.alpha = toggle.isOn ? 1f : 0f;
        toggle.onValueChanged.AddListener(Show);
    }

    // The saved value is applied after OnEnable, so sync once more on the first frame.
    private void Start()
    {
        onGroup.alpha = toggle.isOn ? 1f : 0f;
    }

    private void OnDisable()
    {
        toggle.onValueChanged.RemoveListener(Show);
        onGroup.DOKill();
    }

    private void Show(bool on)
    {
        onGroup.DOKill();
        onGroup.DOFade(on ? 1f : 0f, 0.15f).SetUpdate(true);
        transform.DOKill(true);
        transform.DOPunchScale(Vector3.one * 0.12f, 0.2f).SetUpdate(true);
    }
}

using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Logo animation, loading bar, done punch, then Main Menu.</summary>
public class SplashController : MonoBehaviour
{
    [SerializeField] private RectTransform logo;
    [SerializeField] private CanvasGroup logoGroup;
    [SerializeField] private Image barFill;
    [SerializeField] private RectTransform bar;
    [SerializeField] private TMP_Text loadingText;
    [SerializeField] private SceneFader fader;
    [SerializeField] private float loadSeconds = 2.5f;

    private void Start()
    {
        logo.localScale = Vector3.one * 0.6f;
        logoGroup.alpha = 0f;
        barFill.fillAmount = 0f;

        Sequence sequence = DOTween.Sequence().SetLink(gameObject);
        sequence.Append(logo.DOScale(1f, 0.8f).SetEase(Ease.OutBack));
        sequence.Join(logoGroup.DOFade(1f, 0.8f));
        sequence.Append(barFill.DOFillAmount(1f, loadSeconds).SetEase(Ease.InOutSine)
            .OnUpdate(() => loadingText.text = $"LOADING  /  {Mathf.RoundToInt(barFill.fillAmount * 100f)}%"));
        sequence.AppendCallback(() => loadingText.text = "READY");
        sequence.Append(bar.DOPunchScale(new Vector3(0.08f, 0.8f, 0f), 0.4f));
        sequence.Join(logo.DOPunchScale(Vector3.one * 0.1f, 0.4f));
        sequence.AppendInterval(0.3f);
        sequence.AppendCallback(() => fader.LoadScene("MainMenu"));
    }
}

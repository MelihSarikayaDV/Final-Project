using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Result screen for both win and loss.</summary>
public class GameOverPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private RectTransform window;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text deliveryText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private SceneFader fader;
    [SerializeField] private Color winColor;
    [SerializeField] private Color loseColor;

    private void Awake()
    {
        restartButton.onClick.AddListener(() => fader.LoadScene("Game"));
        mainMenuButton.onClick.AddListener(() => fader.LoadScene("MainMenu"));
    }

    public void Show(bool won, int score, int deliveries, int goal)
    {
        gameObject.SetActive(true);
        resultText.text = won ? "Shift Complete" : "You Didn't Make It Out";
        resultText.color = won ? winColor : loseColor;
        deliveryText.text = $"Deliveries  {deliveries} / {goal}";
        scoreText.text = "0";
        group.alpha = 0f;
        window.localScale = Vector3.one * 0.5f;

        group.DOFade(1f, 0.4f).SetLink(gameObject);
        window.DOScale(1f, 0.5f).SetEase(Ease.OutBack).SetLink(gameObject);
        DOVirtual.Int(0, score, 0.8f, value => scoreText.text = value.ToString()).SetDelay(0.3f).SetLink(gameObject);
    }
}

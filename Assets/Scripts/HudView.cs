using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Order card, score, timer, lives and delivery counter.</summary>
public class HudView : MonoBehaviour
{
    [SerializeField] private RectTransform orderCard;
    [SerializeField] private TMP_Text orderText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private Image timeFill;
    [SerializeField] private TMP_Text deliveryText;
    [SerializeField] private Image[] hearts;
    [SerializeField] private Color textColor;
    [SerializeField] private Color alertColor;

    private int lastSecond = -1;

    public void ShowOrder(string apartment)
    {
        orderText.text = $"Apt {apartment}";
        Pop(orderCard);
    }

    public void HideOrder()
    {
        orderText.text = "Apt ??";
        Pop(orderCard);
    }

    public void ShowScore(int score)
    {
        scoreText.text = score.ToString();
        if (score > 0) Pop(scoreText.transform);
    }

    public void ShowDeliveries(int done, int goal)
    {
        deliveryText.text = $"{done} / {goal}";
        if (done > 0) Pop(deliveryText.transform);
    }

    public void ShowTime(float left, float total)
    {
        timeFill.fillAmount = total > 0f ? left / total : 0f;
        int second = Mathf.CeilToInt(left);
        if (second == lastSecond) return;

        lastSecond = second;
        timeText.text = $"{second}s";
        bool urgent = second <= 2;
        timeText.color = urgent ? alertColor : textColor;
        if (urgent) Pop(timeText.transform);
    }

    public void ShowLives(int lives)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            Transform heart = hearts[i].transform;
            heart.DOKill();
            float target = i < lives ? 1f : 0f;
            heart.DOScale(target, 0.3f).SetEase(Ease.InBack).SetLink(heart.gameObject);
        }
    }

    private void Pop(Transform target)
    {
        target.DOKill(true);
        target.DOPunchScale(Vector3.one * 0.2f, 0.25f).SetLink(target.gameObject);
    }
}

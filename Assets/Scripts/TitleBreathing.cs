using DG.Tweening;
using UnityEngine;

/// <summary>Slow looping scale on the menu title.</summary>
public class TitleBreathing : MonoBehaviour
{
    [SerializeField] private float scale = 1.04f;
    [SerializeField] private float halfPeriod = 1.8f;

    private void Start()
    {
        transform.DOScale(scale, halfPeriod).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }
}

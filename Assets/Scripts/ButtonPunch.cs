using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Hover grow and click punch for every button.</summary>
public class ButtonPunch : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private const float HoverScale = 1.05f;

    public void OnPointerEnter(PointerEventData eventData)
    {
        ScaleTo(HoverScale);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ScaleTo(1f);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        transform.DOKill();
        transform.localScale = Vector3.one;
        transform.DOPunchScale(Vector3.one * 0.12f, 0.25f, 8, 0.8f).SetUpdate(true).SetLink(gameObject);
        AudioManager.PlayClick();
    }

    private void ScaleTo(float scale)
    {
        transform.DOKill();
        transform.DOScale(scale, 0.12f).SetUpdate(true).SetLink(gameObject);
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = Vector3.one;
    }
}

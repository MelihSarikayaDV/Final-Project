using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// The title as a taped delivery note. The first "o" of "door" is a peephole:
/// now and then an eye opens in it, looks around, blinks and hides again.
/// </summary>
public class DeliveryNote : MonoBehaviour
{
    [SerializeField] private TMP_Text message;
    [SerializeField] private RectTransform peephole;
    [SerializeField] private RectTransform eye;
    [SerializeField] private RectTransform iris;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private bool appearOnStart = true;

    private Vector3 restScale;
    private float restAngle;

    private void Awake()
    {
        restScale = transform.localScale;
        restAngle = transform.localEulerAngles.z;
        eye.localScale = new Vector3(1f, 0f, 1f);
    }

    private void Start()
    {
        PlacePeephole();
        // Slapped on, then it breathes slowly.
        if (appearOnStart) Appear().OnComplete(Breathe);
        SchedulePeek(1.4f);
    }

    private void Breathe()
    {
        transform.DOScale(restScale * 1.03f, 1.8f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }

    /// <summary>The note is slapped onto the door.</summary>
    public Sequence Appear()
    {
        group.alpha = 0f;
        transform.localScale = restScale * 1.3f;
        transform.localEulerAngles = new Vector3(0f, 0f, restAngle + 8f);

        Sequence slap = DOTween.Sequence().SetLink(gameObject);
        slap.Append(transform.DOScale(restScale, 0.28f).SetEase(Ease.InCubic));
        slap.Join(transform.DOLocalRotate(new Vector3(0f, 0f, restAngle), 0.28f).SetEase(Ease.InCubic));
        slap.Join(group.DOFade(1f, 0.2f));
        slap.Append(transform.DOPunchScale(restScale * 0.05f, 0.25f));
        return slap;
    }

    // Sits the peephole exactly where the hidden "o" was laid out.
    private void PlacePeephole()
    {
        message.ForceMeshUpdate();
        TMP_TextInfo info = message.textInfo;
        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo character = info.characterInfo[i];
            if (character.character != 'o') continue;

            peephole.localPosition = (character.bottomLeft + character.topRight) * 0.5f;
            return;
        }
    }

    private void SchedulePeek(float delay)
    {
        float look = Random.value < 0.5f ? -7f : 7f;

        Sequence peek = DOTween.Sequence().SetLink(gameObject);
        peek.AppendInterval(delay);
        peek.Append(eye.DOScaleY(1f, 0.18f).SetEase(Ease.OutCubic));
        peek.AppendInterval(0.45f);
        peek.Append(iris.DOAnchorPosX(look, 0.2f));
        peek.AppendInterval(0.35f);
        peek.Append(iris.DOAnchorPosX(0f, 0.15f));
        peek.Append(eye.DOScaleY(0.05f, 0.07f));
        peek.Append(eye.DOScaleY(1f, 0.09f));
        peek.AppendInterval(0.5f);
        peek.Append(eye.DOScaleY(0f, 0.1f).SetEase(Ease.InCubic));
        peek.OnComplete(() => SchedulePeek(Random.Range(1.5f, 3.5f)));
    }
}

using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Logo story: a door appears, a parcel is left, the title rises. While loading the door creaks open,
/// then the parcel is taken inside, the door slams and the Main Menu loads.
/// </summary>
public class SplashController : MonoBehaviour
{
    [SerializeField] private RectTransform logo;
    [SerializeField] private CanvasGroup logoGroup;
    [SerializeField] private Image barFill;
    [SerializeField] private RectTransform bar;
    [SerializeField] private TMP_Text loadingText;
    [SerializeField] private SceneFader fader;
    [SerializeField] private float loadSeconds = 2.5f;

    [Header("Logo parts")]
    [SerializeField] private RectTransform doorMark;
    [SerializeField] private CanvasGroup doorGroup;
    [SerializeField] private DoorSwing door;
    [SerializeField] private RectTransform parcel;
    [SerializeField] private CanvasGroup parcelGroup;
    [SerializeField] private Image glow;
    [SerializeField] private RectTransform floorLight;
    [SerializeField] private TMP_Text title;
    [SerializeField] private AudioSource effectSource;
    [SerializeField] private AudioClip thudClip;

    private const float LetterDelay = 0.045f;
    private const float LetterTime = 0.35f;

    private Vector3[][] restVertices;

    private void Start()
    {
        Vector2 doorHome = doorMark.anchoredPosition;
        Vector2 parcelHome = parcel.anchoredPosition;

        logoGroup.alpha = 1f;
        barFill.fillAmount = 0f;
        doorGroup.alpha = 0f;
        doorMark.anchoredPosition = doorHome + Vector2.up * 40f;
        parcelGroup.alpha = 0f;
        parcel.anchoredPosition = parcelHome + Vector2.up * 160f;
        glow.canvasRenderer.SetAlpha(0f);
        floorLight.localScale = new Vector3(0f, 1f, 1f);
        door.Open = 0f;

        title.ForceMeshUpdate();
        TMP_MeshInfo[] meshes = title.textInfo.meshInfo;
        restVertices = new Vector3[meshes.Length][];
        for (int i = 0; i < meshes.Length; i++) restVertices[i] = (Vector3[])meshes[i].vertices.Clone();
        float titleTime = title.textInfo.characterCount * LetterDelay + LetterTime;
        ShowTitle(0f);

        Sequence sequence = DOTween.Sequence().SetLink(gameObject);

        // Door arrives.
        sequence.Append(doorMark.DOAnchorPos(doorHome, 0.45f).SetEase(Ease.OutCubic));
        sequence.Join(doorGroup.DOFade(1f, 0.45f));

        // Parcel is left at the door.
        sequence.Append(parcel.DOAnchorPos(parcelHome, 0.55f).SetEase(Ease.OutBounce));
        sequence.Join(parcelGroup.DOFade(1f, 0.15f));
        sequence.InsertCallback(0.66f, Thud);
        sequence.Append(parcel.DOPunchScale(new Vector3(0.18f, -0.18f, 0f), 0.25f));

        // Title rises letter by letter.
        sequence.Append(DOVirtual.Float(0f, titleTime, titleTime, ShowTitle).SetEase(Ease.Linear));

        // Loading: the door creaks open and light spills out.
        sequence.Append(barFill.DOFillAmount(1f, loadSeconds).SetEase(Ease.InOutSine)
            .OnUpdate(() => loadingText.text = $"LOADING  /  {Mathf.RoundToInt(barFill.fillAmount * 100f)}%"));
        sequence.Join(DOVirtual.Float(0f, 1f, loadSeconds, value =>
        {
            door.Open = value;
            glow.canvasRenderer.SetAlpha(value);
            floorLight.localScale = new Vector3(value, 1f, 1f);
        }).SetEase(Ease.InQuad));

        // Done: parcel is taken in, the door slams.
        sequence.AppendCallback(() => loadingText.text = "READY");
        sequence.Append(parcel.DOAnchorPos(parcelHome + new Vector2(-20f, 26f), 0.35f).SetEase(Ease.InCubic));
        sequence.Join(parcel.DOScale(0.55f, 0.35f));
        sequence.Join(parcelGroup.DOFade(0f, 0.35f).SetEase(Ease.InCubic));
        sequence.Append(DOVirtual.Float(1f, 0f, 0.16f, value =>
        {
            door.Open = value;
            glow.canvasRenderer.SetAlpha(value);
            floorLight.localScale = new Vector3(value, 1f, 1f);
        }).SetEase(Ease.InCubic));
        sequence.AppendCallback(Thud);
        sequence.Append(logo.DOShakeAnchorPos(0.35f, 14f, 30));
        sequence.Join(bar.DOPunchScale(new Vector3(0.08f, 0.8f, 0f), 0.35f));
        sequence.AppendInterval(0.35f);
        sequence.AppendCallback(() => fader.LoadScene("MainMenu"));
    }

    private void Thud() => effectSource.PlayOneShot(thudClip);

    private void ShowTitle(float time)
    {
        TMP_TextInfo info = title.textInfo;
        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo character = info.characterInfo[i];
            if (!character.isVisible) continue;

            float progress = Mathf.Clamp01((time - i * LetterDelay) / LetterTime);
            Vector3 offset = Vector3.down * (40f * (1f - DOVirtual.EasedValue(0f, 1f, progress, Ease.OutBack)));
            int mesh = character.materialReferenceIndex;
            for (int corner = 0; corner < 4; corner++)
            {
                int index = character.vertexIndex + corner;
                info.meshInfo[mesh].vertices[index] = restVertices[mesh][index] + offset;
                info.meshInfo[mesh].colors32[index].a = (byte)(255f * progress);
            }
        }

        title.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices | TMP_VertexDataUpdateFlags.Colors32);
    }
}

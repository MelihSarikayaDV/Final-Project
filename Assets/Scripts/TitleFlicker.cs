using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>Menu title: letters rise in, then flicker now and then like the corridor lamp.</summary>
[RequireComponent(typeof(TMP_Text))]
public class TitleFlicker : MonoBehaviour
{
    private const float LetterDelay = 0.05f;
    private const float LetterTime = 0.4f;
    private const float Rise = 50f;

    private TMP_Text title;
    private Vector3[][] restVertices;
    private float[] brightness;

    private void Start()
    {
        title = GetComponent<TMP_Text>();
        title.ForceMeshUpdate();

        TMP_MeshInfo[] meshes = title.textInfo.meshInfo;
        restVertices = new Vector3[meshes.Length][];
        for (int i = 0; i < meshes.Length; i++) restVertices[i] = (Vector3[])meshes[i].vertices.Clone();

        brightness = new float[title.textInfo.characterCount];
        for (int i = 0; i < brightness.Length; i++) brightness[i] = 1f;

        float introTime = brightness.Length * LetterDelay + LetterTime;
        Draw(0f);
        DOVirtual.Float(0f, introTime, introTime, Draw).SetEase(Ease.Linear).SetLink(gameObject)
            .OnComplete(() => ScheduleFlicker(introTime));
    }

    private void ScheduleFlicker(float introTime)
    {
        // Usually one letter stutters; sometimes the whole title browns out.
        bool wholeTitle = Random.value < 0.3f;
        int letter = Random.Range(0, brightness.Length);
        float dim = wholeTitle ? 0.45f : 0.12f;

        void Set(float value)
        {
            for (int i = 0; i < brightness.Length; i++)
                if (wholeTitle || i == letter) brightness[i] = value;
            Draw(introTime);
        }

        Sequence flicker = DOTween.Sequence().SetLink(gameObject);
        flicker.AppendInterval(Random.Range(1.6f, 4f));
        flicker.AppendCallback(() => Set(dim));
        flicker.AppendInterval(0.07f);
        flicker.AppendCallback(() => Set(1f));
        flicker.AppendInterval(0.09f);
        flicker.AppendCallback(() => Set(dim));
        flicker.AppendInterval(0.05f);
        flicker.Append(DOVirtual.Float(dim, 1f, 0.35f, Set));
        flicker.OnComplete(() => ScheduleFlicker(introTime));
    }

    private void Draw(float time)
    {
        TMP_TextInfo info = title.textInfo;
        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo character = info.characterInfo[i];
            if (!character.isVisible) continue;

            float progress = Mathf.Clamp01((time - i * LetterDelay) / LetterTime);
            Vector3 offset = Vector3.down * (Rise * (1f - DOVirtual.EasedValue(0f, 1f, progress, Ease.OutBack)));
            int mesh = character.materialReferenceIndex;
            for (int corner = 0; corner < 4; corner++)
            {
                int index = character.vertexIndex + corner;
                info.meshInfo[mesh].vertices[index] = restVertices[mesh][index] + offset;
                info.meshInfo[mesh].colors32[index].a = (byte)(255f * progress * brightness[i]);
            }
        }

        title.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices | TMP_VertexDataUpdateFlags.Colors32);
    }
}

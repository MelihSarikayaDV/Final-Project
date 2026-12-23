using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Fades the screen in on start and out before loading a scene.</summary>
[RequireComponent(typeof(CanvasGroup))]
public class SceneFader : MonoBehaviour
{
    private const float Duration = 0.35f;
    private CanvasGroup group;
    private bool loading;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        Time.timeScale = 1f;
        group.alpha = 1f;
        group.blocksRaycasts = false;
        group.DOFade(0f, Duration).SetUpdate(true).SetLink(gameObject);
    }

    public void LoadScene(string sceneName)
    {
        if (loading) return;

        loading = true;
        group.blocksRaycasts = true;
        group.DOKill();
        group.DOFade(1f, Duration).SetUpdate(true).SetLink(gameObject).OnComplete(() => SceneManager.LoadScene(sceneName));
    }
}

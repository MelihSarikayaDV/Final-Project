using UnityEngine;

/// <summary>Music and sound effects that survive scene changes.</summary>
public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource effectSource;
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip correctClip;
    [SerializeField] private AudioClip wrongClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip loseClip;

    private static AudioManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        GameSettings.Apply();
        RefreshMusic();
    }

    public static void RefreshMusic()
    {
        if (instance == null) return;

        if (GameSettings.MusicOn && !instance.musicSource.isPlaying) instance.musicSource.Play();
        else if (!GameSettings.MusicOn) instance.musicSource.Stop();
    }

    public static void PlayClick() => Play(instance != null ? instance.clickClip : null);
    public static void PlayCorrect() => Play(instance != null ? instance.correctClip : null);
    public static void PlayWrong() => Play(instance != null ? instance.wrongClip : null);
    public static void PlayWin() => Play(instance != null ? instance.winClip : null);
    public static void PlayLose() => Play(instance != null ? instance.loseClip : null);

    private static void Play(AudioClip clip)
    {
        if (instance != null && clip != null) instance.effectSource.PlayOneShot(clip);
    }
}

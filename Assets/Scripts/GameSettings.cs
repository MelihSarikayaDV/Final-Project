using UnityEngine;

/// <summary>Saved player options.</summary>
public static class GameSettings
{
    private const string VolumeKey = "MasterVolume";
    private const string MusicKey = "MusicOn";
    private const string QualityKey = "Quality";

    public static float Volume
    {
        get => PlayerPrefs.GetFloat(VolumeKey, 0.8f);
        set
        {
            PlayerPrefs.SetFloat(VolumeKey, value);
            AudioListener.volume = value;
        }
    }

    public static bool MusicOn
    {
        get => PlayerPrefs.GetInt(MusicKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(MusicKey, value ? 1 : 0);
            AudioManager.RefreshMusic();
        }
    }

    public static int Quality
    {
        get => PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());
        set
        {
            PlayerPrefs.SetInt(QualityKey, value);
            QualitySettings.SetQualityLevel(value, true);
        }
    }

    public static void Apply()
    {
        AudioListener.volume = Volume;
        QualitySettings.SetQualityLevel(Mathf.Clamp(Quality, 0, QualitySettings.names.Length - 1), true);
    }
}

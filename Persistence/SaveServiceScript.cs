using UnityEngine;

public static class SaveServiceScript
{
    public const int TotalLevels = 5;

    private const string UnlockedLevelKey = "Chargebound.UnlockedLevel";
    private const string CompletedLevelKey = "Chargebound.CompletedLevel";
    private const string SoundVolumeKey = "Chargebound.SoundVolume";
    private const string MusicVolumeKey = "Chargebound.MusicVolume";

    public static int UnlockedLevel => Mathf.Clamp(PlayerPrefs.GetInt(UnlockedLevelKey, 1), 1, TotalLevels);
    public static int CompletedLevel => Mathf.Clamp(PlayerPrefs.GetInt(CompletedLevelKey, 0), 0, TotalLevels);
    public static int CompletedLevelCount => CompletedLevel;
    public static bool AreAllLevelsCompleted => CompletedLevelCount >= TotalLevels;
    public static float SoundVolume => PlayerPrefs.GetFloat(SoundVolumeKey, 1f);
    public static float MusicVolume => PlayerPrefs.GetFloat(MusicVolumeKey, 1f);

    public static bool IsLevelUnlocked(int level)
    {
        return level >= 1 && level <= UnlockedLevel;
    }

    public static void CompleteLevel(int level)
    {
        int completed = Mathf.Clamp(level, 1, TotalLevels);
        PlayerPrefs.SetInt(CompletedLevelKey, Mathf.Max(CompletedLevel, completed));
        PlayerPrefs.SetInt(UnlockedLevelKey, Mathf.Max(UnlockedLevel, Mathf.Min(completed + 1, TotalLevels)));
        PlayerPrefs.Save();
    }

    public static void ResetLevelProgress()
    {
        PlayerPrefs.SetInt(CompletedLevelKey, 0);
        PlayerPrefs.SetInt(UnlockedLevelKey, 1);
        PlayerPrefs.Save();
    }

    public static void SetSoundVolume(float value)
    {
        PlayerPrefs.SetFloat(SoundVolumeKey, Mathf.Clamp01(value));
        PlayerPrefs.Save();
    }

    public static void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat(MusicVolumeKey, Mathf.Clamp01(value));
        PlayerPrefs.Save();
    }
}

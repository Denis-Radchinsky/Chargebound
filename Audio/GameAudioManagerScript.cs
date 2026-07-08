using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

/// <summary>
/// Синглтон с DontDestroyOnLoad: музыка меню / уровней, UI-клик, громкость из SaveServiceScript.
/// </summary>
public class GameAudioManagerScript : MonoBehaviour
{
    public static GameAudioManagerScript Instance { get; private set; }

    private const string MainMenuScene = "MainMenu";
    private const string SettingsScene = "SettingsMenu";
    private const string LevelSelectScene = "LevelSelectMenu";

    [Header("Mixer (те же параметры, что в SettingsMenuScript)")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string soundVolumeParameter = "SoundVolume";
    [SerializeField] private string musicVolumeParameter = "MusicVolume";

    [Header("Группы микшера (ветки Music / SFX под Master)")]
    [SerializeField] private AudioMixerGroup musicMixerGroup;
    [SerializeField] private AudioMixerGroup sfxMixerGroup;

    [Header("Источники (на этом же объекте или на дочерних — два компонента Audio Source)")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Клипы")]
    [Tooltip("Музыка меню (MusicFon) — между уровнем и меню выбора запускается с начала")]
    [SerializeField] private AudioClip backgroundMusicClip;

    [Tooltip("Индекс = номер уровня (элементы 1…5 используются; элемент 0 не нужен). Пустое = музыку уровня не ставим")]
    [SerializeField] private AudioClip[] levelMusicClips = new AudioClip[6];

    [SerializeField] private AudioClip uiClickClip;

    [SerializeField] private bool playMusicOnStart = true;

    /// <summary>Сцена до последней загрузки (для LevelSelectMenu: рестарт MusicFon только после уровня).</summary>
    private string _previousLoadedSceneName = "";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;

        if (musicSource != null && musicMixerGroup != null)
            musicSource.outputAudioMixerGroup = musicMixerGroup;
        if (sfxSource != null && sfxMixerGroup != null)
            sfxSource.outputAudioMixerGroup = sfxMixerGroup;

        ApplySavedVolumesToMixer();
        StartCoroutine(ReapplyMixerAndSyncMusicNextFrameCoroutine(
            SceneManager.GetActiveScene().name, _previousLoadedSceneName));
    }

    private void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != this || string.IsNullOrEmpty(scene.name))
            return;

        string comingFromScene = _previousLoadedSceneName;
        _previousLoadedSceneName = scene.name;

        ApplySavedVolumesToMixer();
        StartCoroutine(ReapplyMixerAndSyncMusicNextFrameCoroutine(scene.name, comingFromScene));
    }

    private IEnumerator ReapplyMixerAndSyncMusicNextFrameCoroutine(string sceneName, string comingFromScene)
    {
        yield return null;
        ApplySavedVolumesToMixer();

        SyncMusicWithScene(sceneName, comingFromScene);

        yield return null;
        ApplySavedVolumesToMixer();
    }

    private void SyncMusicWithScene(string sceneName, string comingFromScene)
    {
        if (musicSource == null)
            return;

        if (sceneName == LevelSelectScene)
        {
            bool cameFromAnyLevelScene = TryParseLevelSceneName(comingFromScene, out _);
            PlayMenuMusic(forceRestartFromBeginning: cameFromAnyLevelScene);
            return;
        }

        if (TryParseLevelSceneName(sceneName, out int levelIndex))
        {
            PlayLevelMusicForLevel(levelIndex);
            return;
        }

        if (sceneName == MainMenuScene || sceneName == SettingsScene)
            PlayMenuMusic(forceRestartFromBeginning: false);

        return;
    }

    private static bool TryParseLevelSceneName(string sceneName, out int levelOneBased)
    {
        levelOneBased = 0;
        const string prefix = "Level_";
        if (!sceneName.StartsWith(prefix))
            return false;

        string tail = sceneName.Substring(prefix.Length);
        if (!int.TryParse(tail, out int parsed))
            return false;

        levelOneBased = parsed;
        return parsed >= 1 && parsed <= 5;
    }

    private void PlayMenuMusic(bool forceRestartFromBeginning)
    {
        if (!playMusicOnStart || backgroundMusicClip == null || musicSource == null)
            return;

        bool samePlaying = musicSource.isPlaying &&
                           musicSource.clip == backgroundMusicClip;

        if (!forceRestartFromBeginning && samePlaying)
        {
            ApplySavedVolumesToMixer();
            return;
        }

        musicSource.Stop();
        musicSource.clip = backgroundMusicClip;
        musicSource.loop = true;
        musicSource.time = 0f;
        ApplySavedVolumesToMixer();
        musicSource.Play();
    }

    private void PlayLevelMusicForLevel(int levelOneBased)
    {
        AudioClip lvl = null;
        if (levelMusicClips != null && levelOneBased >= 0 && levelOneBased < levelMusicClips.Length)
            lvl = levelMusicClips[levelOneBased];

        if (lvl == null)
        {
            musicSource.Stop();
            musicSource.clip = null;
            return;
        }

        musicSource.Stop();
        musicSource.clip = lvl;
        musicSource.loop = true;
        musicSource.time = 0f;
        ApplySavedVolumesToMixer();
        musicSource.Play();
    }

    /// <summary>
    /// Повторно применить сохранённые громкости (совпадает с SettingsMenuScript).
    /// </summary>
    public void ApplySavedVolumesToMixer()
    {
        if (audioMixer == null)
            return;

        ApplyMixerLinear(soundVolumeParameter, SaveServiceScript.SoundVolume);
        ApplyMixerLinear(musicVolumeParameter, SaveServiceScript.MusicVolume);
    }

    private void ApplyMixerLinear(string parameter, float linear01)
    {
        float db = Mathf.Log10(Mathf.Max(0.0001f, linear01)) * 20f;
        audioMixer.SetFloat(parameter, db);
    }

    public void PlayUiClickSound()
    {
        PlaySfxClip(uiClickClip);
    }

    public void PlaySfxClip(AudioClip clip)
    {
        PlaySfxClip(clip, 1f);
    }

    public void PlaySfxClip(AudioClip clip, float volumeScale)
    {
        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
    }

    public void ConfigureSfxAudioSource(AudioSource source)
    {
        if (source == null)
            return;

        if (sfxMixerGroup != null)
            source.outputAudioMixerGroup = sfxMixerGroup;

        source.playOnAwake = false;
    }

    /// <summary>
    /// Можно вызвать с уровня, если не использовать массив клипов здесь же.
    /// </summary>
    public void PlayLevelMusicClip(AudioClip clip)
    {
        if (musicSource == null)
            return;

        if (clip == null)
        {
            musicSource.Stop();
            musicSource.clip = null;
            return;
        }

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.time = 0f;
        ApplySavedVolumesToMixer();
        musicSource.Play();
    }
}

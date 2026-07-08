using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelPauseMenuScript : MonoBehaviour
{
    [Header("Pause UI")]
    [SerializeField] private GameObject pauseWindow;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Audio Settings")]
    [SerializeField] private Slider soundSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string soundVolumeParameter = "SoundVolume";
    [SerializeField] private string musicVolumeParameter = "MusicVolume";

    [Header("Scenes")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private bool isPaused;

    private void Awake()
    {
        if (pauseButton != null)
        {
            pauseButton.onClick.AddListener(OpenPauseMenu);
        }

        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(ClosePauseMenu);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(LoadMainMenu);
        }

        if (soundSlider != null)
        {
            soundSlider.value = SaveServiceScript.SoundVolume;
            soundSlider.onValueChanged.AddListener(SetSoundVolume);
        }

        if (musicSlider != null)
        {
            musicSlider.value = SaveServiceScript.MusicVolume;
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        ApplyVolumes();
        SetPaused(false);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            if (OneShotInfoPopupZoneScript.TryCloseActivePopup())
            {
                PlayPauseUiSound();
                return;
            }

            TogglePauseMenu();
        }
    }

    private void OnDestroy()
    {
        if (isPaused)
        {
            Time.timeScale = 1f;
        }
    }

    public void TogglePauseMenu()
    {
        if (OneShotInfoPopupZoneScript.TryCloseActivePopup())
        {
            PlayPauseUiSound();
            return;
        }

        PlayPauseUiSound();
        SetPaused(!isPaused);
    }

    public void OpenPauseMenu()
    {
        if (OneShotInfoPopupZoneScript.TryCloseActivePopup())
        {
            PlayPauseUiSound();
            return;
        }

        if (!isPaused)
        {
            PlayPauseUiSound();
        }

        SetPaused(true);
    }

    public void ClosePauseMenu()
    {
        if (isPaused)
        {
            PlayPauseUiSound();
        }

        SetPaused(false);
    }

    public void LoadMainMenu()
    {
        PlayPauseUiSound();
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void SetSoundVolume(float value)
    {
        SaveServiceScript.SetSoundVolume(value);
        ApplyMixerVolume(soundVolumeParameter, value);
    }

    public void SetMusicVolume(float value)
    {
        SaveServiceScript.SetMusicVolume(value);
        ApplyMixerVolume(musicVolumeParameter, value);
    }

    private void SetPaused(bool paused)
    {
        isPaused = paused;
        Time.timeScale = isPaused ? 0f : 1f;

        if (pauseWindow != null)
        {
            pauseWindow.SetActive(isPaused);
        }
    }

    private static void PlayPauseUiSound()
    {
        if (GameAudioManagerScript.Instance != null)
        {
            GameAudioManagerScript.Instance.PlayUiClickSound();
        }
    }

    private void ApplyVolumes()
    {
        ApplyMixerVolume(soundVolumeParameter, SaveServiceScript.SoundVolume);
        ApplyMixerVolume(musicVolumeParameter, SaveServiceScript.MusicVolume);
    }

    private void ApplyMixerVolume(string parameter, float value)
    {
        if (audioMixer != null)
        {
            audioMixer.SetFloat(parameter, Mathf.Log10(Mathf.Max(0.0001f, value)) * 20f);
        }

        if (GameAudioManagerScript.Instance != null)
        {
            GameAudioManagerScript.Instance.ApplySavedVolumesToMixer();
        }
    }
}

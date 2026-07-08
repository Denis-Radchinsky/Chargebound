using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsMenuScript : MonoBehaviour
{
    [SerializeField] private Slider soundSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string soundVolumeParameter = "SoundVolume";
    [SerializeField] private string musicVolumeParameter = "MusicVolume";

    private void Start()
    {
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
    }
}

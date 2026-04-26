using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ShatteredLight.CameraSystem;
using ShatteredLight.Core;

namespace ShatteredLight.UI
{
    public class SettingsUI : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;

        [Header("Display")]
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private TMP_Dropdown resolutionDropdown;
        [SerializeField] private Toggle vsyncToggle;

        [Header("Accessibility")]
        [SerializeField] private Slider subtitleSizeSlider;
        [SerializeField] private Toggle screenShakeToggle;
        [SerializeField] private TMP_Dropdown difficultyDropdown;

        [Header("Controls")]
        [SerializeField] private Button resetControlsButton;

        [Header("Back")]
        [SerializeField] private Button backButton;

        private void Start()
        {
            LoadSettings();

            masterVolumeSlider?.onValueChanged.AddListener(v => SetMasterVolume(v));
            musicVolumeSlider?.onValueChanged.AddListener(v => SetMusicVolume(v));
            sfxVolumeSlider?.onValueChanged.AddListener(v => SetSFXVolume(v));
            fullscreenToggle?.onValueChanged.AddListener(v => Screen.fullScreen = v);
            vsyncToggle?.onValueChanged.AddListener(v => QualitySettings.vSyncCount = v ? 1 : 0);
            screenShakeToggle?.onValueChanged.AddListener(v => SetScreenShake(v));
            backButton?.onClick.AddListener(() => gameObject.SetActive(false));
        }

        private void LoadSettings()
        {
            if (masterVolumeSlider != null)
                masterVolumeSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
            if (musicVolumeSlider != null)
                musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
            if (sfxVolumeSlider != null)
                sfxVolumeSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
            if (fullscreenToggle != null)
                fullscreenToggle.isOn = Screen.fullScreen;
            if (screenShakeToggle != null)
                screenShakeToggle.isOn = PlayerPrefs.GetInt("ScreenShake", 1) == 1;
        }

        private void SetMasterVolume(float value)
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat("MasterVolume", value);
        }

        private void SetMusicVolume(float value)
        {
            PlayerPrefs.SetFloat("MusicVolume", value);
            AudioManager.Instance?.SetMusicVolume(value);
        }

        private void SetSFXVolume(float value)
        {
            PlayerPrefs.SetFloat("SFXVolume", value);
            AudioManager.Instance?.SetSFXVolume(value);
        }

        private void SetScreenShake(bool enabled)
        {
            PlayerPrefs.SetInt("ScreenShake", enabled ? 1 : 0);
            CameraShake.Instance?.SetEnabled(enabled);
        }
    }
}

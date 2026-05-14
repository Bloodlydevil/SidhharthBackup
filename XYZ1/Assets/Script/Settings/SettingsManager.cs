using UnityEngine;
using UnityEngine.UI;
using MyThings.Vibration;
using IndieStudio.EnglishTracingBook.Game;

public class SettingsManager : MonoBehaviour
{
    private const string _VIBRATION_KEY = "VibrationEnabled";

    [Header("Settings Panel")]
    [SerializeField] private GameObject m_settingsPanel;
    [SerializeField] private Button m_closeSettingsButton;

    [Header("Vibration")]
    [SerializeField] private Toggle m_vibrationButton;

    [Header("Audio Sliders")]
    [SerializeField] private Slider m_musicSlider;
    [SerializeField] private SliderWait m_sfxSliderWait;
    [SerializeField] private SliderWait m_VoiceSliderWait;

    void Start()
    {
        // Load saved vibration preference
        bool isVibrationOn = PlayerPrefs.GetInt(_VIBRATION_KEY, 1) == 1;
        m_vibrationButton.isOn = isVibrationOn;
        Vibrator.Instance.IsVibrationAllowed = isVibrationOn;

        // Load saved audio slider values from AudioManager
        m_musicSlider.value = AudioManager.Instance.MusicSetting.GetSliderValue();
        m_sfxSliderWait.slider.value = AudioManager.Instance.SFXSetting.GetSliderValue();
        m_VoiceSliderWait.slider.value = AudioManager.Instance.VoiceSetting.GetSliderValue();

        // Add listeners
        m_vibrationButton.onValueChanged.AddListener(ToggleVibration);
        m_closeSettingsButton.onClick.AddListener(HideSettings);

        m_musicSlider.onValueChanged.AddListener(val => AudioManager.Instance.SetVolumeInGame(AudioManager.Instance.MusicSetting, val));

        m_sfxSliderWait.slider.onValueChanged.AddListener(val => AudioManager.Instance.SetVolumeInGame(AudioManager.Instance.SFXSetting, val));
        m_sfxSliderWait.OnEnd += () => AudioSources.instance.PlayBubbleSFX();

        m_VoiceSliderWait.slider.onValueChanged.AddListener(val => AudioManager.Instance.SetVolumeInGame(AudioManager.Instance.VoiceSetting, val));
        m_VoiceSliderWait.OnEnd += () => AudioSources.instance.PlayAudioClip(AudioSources.instance.dropStarSFX);


        m_settingsPanel.SetActive(false);
    }

    private void ToggleVibration(bool isOn)
    {
        Vibrator.Instance.IsVibrationAllowed = isOn;
        PlayerPrefs.SetInt(_VIBRATION_KEY, isOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void ShowSettings()
    {
        m_settingsPanel.SetActive(true);
    }

    public void HideSettings()
    {
        m_settingsPanel.SetActive(false);
    }
}

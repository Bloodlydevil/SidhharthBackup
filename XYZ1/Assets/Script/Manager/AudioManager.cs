using MyThings.ExtendableClass;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : Singleton_D<AudioManager>
{
    // if the Sound is not saved and there is difference between the saved sound and the current sound then it will be problamatic 
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer m_audioMixer;
    private float m_SavedBackgroundSound = 0f;

    public AudioSettings VoiceSetting = new(-15, 0f, "VoiceVolumeValue");
    public AudioSettings SFXSetting = new(-15, 0f, "SFXVolumeValue");
    public AudioSettings MusicSetting = new(-15, 0f, "MusicVolumeValue");


    private void Start()
    {
        LoadAudioSettings();
    }
    private void LoadAudioSettings()
    {
        LoadVolumeInGame(VoiceSetting);
        LoadVolumeInGame(SFXSetting);
        LoadVolumeInGame(MusicSetting);
    }
    public void ReduceBackgroundSound(float sliderValue)
    {
        m_SavedBackgroundSound=MusicSetting.GetSliderValue();
        OnlyChangeVolumeInGame(MusicSetting, sliderValue);
    }
    public void RestoreBackgroundMusic()
    {
        m_audioMixer.SetFloat(MusicSetting.Key, m_SavedBackgroundSound);
    }


    public void LoadVolumeInGame(AudioSettings settings)
    {
        OnlyChangeVolumeInGame(settings, settings.GetSliderValue());
    }
    public void SetVolumeInGame(AudioSettings settings, float sliderValue)
    {
        OnlyChangeVolumeInGame( settings, sliderValue);
        settings.SaveSliderValue(sliderValue);
    }
    public void OnlyChangeVolumeInGame(AudioSettings settings, float sliderValue)
    {
        float dB = settings.SliderToDB(sliderValue);
        m_audioMixer.SetFloat(settings.Key, dB);
    }
}
using UnityEngine;

public readonly struct AudioSettings
{
    private readonly float m_MinDB;
    private readonly float m_MaxDB;
    public readonly string Key;
    public AudioSettings(float minDB, float maxDB, string key)
    {
        m_MinDB = minDB;
        m_MaxDB = maxDB;
        Key = key;
    }
    public float SliderToDB(float sliderValue)
    {
        return Mathf.Lerp(m_MinDB, m_MaxDB, Mathf.Clamp01(sliderValue));
    }
    public float DBToSlider(float dB)
    {
        return Mathf.InverseLerp(m_MinDB, m_MaxDB, dB);
    }
    public float GetSliderValue()
    {
        return PlayerPrefs.GetFloat(Key, 1f);
    }
    public void SaveSliderValue(float sliderValue)
    {
        PlayerPrefs.SetFloat(Key, sliderValue);
        PlayerPrefs.Save();
    }

}
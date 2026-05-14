using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using IndieStudio.EnglishTracingBook.Game;

public class MoonDescription : MonoBehaviour
{
    [SerializeField] private HinduTithiSO tithiNames;

    [Header("Refrences")]
    public PanchangLoader loader;
    public TextMeshProUGUI TXT_MoonDescription;

    public List<AudioClip> moonSizeAudios;
    public List<AudioClip> phasesOfMoonAudios;
    public List<AudioClip> chandaMamaAudios;
    public List<AudioClip> daysOfMonthAudios;

    AudioClip moonSizeClip;
    public static string GetTithiName(string hinduMoonPhase)
    {
        if (string.IsNullOrEmpty(hinduMoonPhase))
            return "Unknown";

        string[] parts = hinduMoonPhase.Split(' ');

        if (parts.Length < 3)
            return "Unknown";

        return parts[2];
    }


    private void OnEnable()
    {
        PanchangData today = loader.GetTodayPanchang();
        TXT_MoonDescription.text = GetMoonDayDescriptionText(today.hinduMoonPhase);
    }


    public string GetMoonDayDescriptionText(string hinduMoonPhase)
    {
        List<AudioClip> moonInfoClip = new List<AudioClip>();
        string tithiName = GetTithiName(hinduMoonPhase);
        int tithiNumber = tithiNames.HinduTithiDic[tithiName];

        moonInfoClip.Add(chandaMamaAudios[1]);
        moonInfoClip.Add(chandaMamaAudios[2]);
        moonInfoClip.Add(phasesOfMoonAudios[tithiNumber]);
        moonInfoClip.Add(chandaMamaAudios[5]);
        moonInfoClip.Add(daysOfMonthAudios[tithiNumber]);
        moonInfoClip.Add(chandaMamaAudios[4]);
        StartCoroutine(PlaySequenceRoutine(moonInfoClip));
        return
            "Hi kids, It's Chanda Mama again!\n" +
            $"Today is {tithiName}.\n" +
            $"it is the {tithiNumber+1}th day of the Moon.";
    }

    public string GetMoonSizeText(string hinduMoonPhase)
    {
        // Check for specific peak days first
        // Using Contains is safer than StartsWith for Purnima/Amavasya 
        // in case the string format is "Maha Purnima" or similar.
        if (hinduMoonPhase.Contains("Purnima"))
        {
            moonSizeClip = moonSizeAudios[0];
            return "Look I am shining bright, this is my full size!";
        }

        if (hinduMoonPhase.Contains("Amavasya"))
        {
            moonSizeClip = moonSizeAudios[1];
            return "You can't see me today, I am invisible.";
        }

        // Check for the general phases (Pakshas)
        if (hinduMoonPhase.StartsWith("Shukla"))
        {
            moonSizeClip = moonSizeAudios[2];
            return "My size is increasing i am becoming bigger and bigger!";
        }

        if (hinduMoonPhase.StartsWith("Krishna"))
        {
            moonSizeClip = moonSizeAudios[3];
            return "I am resting and becoming smaller.";
        }

        return "";
    }

    public void UpdateMoonDescription()
    {
        PanchangData today = loader.GetTodayPanchang();
        TXT_MoonDescription.text = GetMoonSizeText(today.hinduMoonPhase);
        GetComponent<AudioSource>().PlayOneShot(moonSizeClip);
    }

    private IEnumerator PlaySequenceRoutine(List<AudioClip> clips)
    {
        foreach (var clip in clips)
        {
            if (clip != null)
            {
                AudioSources.instance.PlayAudioClip(clip);
                yield return new WaitForSeconds(clip.length);
            }
        }
    }

}

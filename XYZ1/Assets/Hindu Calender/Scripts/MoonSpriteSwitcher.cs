using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class MoonSpriteSwitcher : MonoBehaviour
{
    [Header("Refrences")]
    public PanchangLoader loader;
    public Image MoonImage;
    public Image BackgroundImage;
    
    [Header("Sprite Refrences")]
    public Sprite[] moonSprites;   // size should be 8
    public Sprite[] daySprites; //size should be 7
    public Sprite[] nightSprites; //size should be 7

    [HideInInspector] public string currentMoonPhase;

    [SerializeField] private HinduPhaseSO m_HinduPhaseSO;


    private void Start()
    {
        TimeAndDay.Instance.OnTimeOfDayChanged += OnTimeOfDayChanged;
    }
    private void OnEnable()
    {
        OnTimeOfDayChanged();
    }
    private void OnTimeOfDayChanged()
    {
        int index = GetSpriteIndexFromPhase();
        MoonImage.sprite = moonSprites[index];
        UpdateBackgroundSprite();
    }

    public int GetSpriteIndexFromPhase()
    {
        PanchangData today = loader.GetTodayPanchang();
        string phase = today.hinduMoonPhase;
        currentMoonPhase = phase;
        return GetIndexFromPhaseName(phase);
    }


    public void UpdateBackgroundSprite()
    {
        DateTime now = DateTime.Now;                    //System.time to get current time.
        PanchangData today = loader.GetTodayPanchang(); //refrence to todays entry in Panchang json
        int hour = now.Hour;
        string currentWeekDay = today.weekday;
        var spriteIndex = TimeAndDay.GetWeekDayNumber(currentWeekDay);
        if (hour>=18 || hour<6)
        {
            BackgroundImage.sprite = nightSprites[spriteIndex];
        }
        else
        {
            BackgroundImage.sprite = daySprites[spriteIndex];
        }
    }

    public int GetIndexFromPhaseName(string phase)
    {
        if (m_HinduPhaseSO.HinduPhaseDic.TryGetValue(phase, out int index))
        {
            return index;
        }

        Debug.LogWarning("Unknown Hindu Moon Phase: " + phase);
        return 1; // Default fallback
    }

    public List<Sprite> GetWeeklyMoonSprites()
    {
        List<Sprite> weeklySprites = new List<Sprite>();

        // 1. Find the Monday of the current week
        DateTime today = DateTime.Today;

        // Calculate how far back Monday is. 
        // (int)DayOfWeek.Monday is 1. If today is Sunday (0), result is -6.
        // If today is Mon (1), result is 0.
        int daysSinceMonday = ((int)today.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
        DateTime currentMonday = today.AddDays(-daysSinceMonday);

        // 2. Iterate from Monday (0) to Sunday (6)
        for (int i = 0; i < 7; i++)
        {
            DateTime targetDate = currentMonday.AddDays(i);
            string dateString = targetDate.ToString("yyyy-MM-dd");

            // 3. Get the phase name from your Loader
            // Ensure your loader has a GetPanchang(date) method
            PanchangData pData = loader.GetPanchangByDate(dateString);

            if (pData != null)
            {
                // 4. Convert name to Index (0-29)
                int spriteIndex = GetIndexFromPhaseName(pData.hinduMoonPhase);

                // 5. Pick the correct sprite safely
                if (spriteIndex >= 0 && spriteIndex < moonSprites.Length)
                {
                    weeklySprites.Add(moonSprites[spriteIndex]);
                }
                else
                {
                    Debug.LogWarning($"Index {spriteIndex} is out of bounds for moonSprites array.");
                    weeklySprites.Add(moonSprites[0]); // Fallback
                }
            }
            else
            {
                Debug.LogError($"No Panchang data found for {dateString}");
                weeklySprites.Add(moonSprites[0]); // Fallback
            }
        }

        return weeklySprites;
    }
}

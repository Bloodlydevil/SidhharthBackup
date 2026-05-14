using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

public class MoonIndicatorWeekly : MonoBehaviour
{
    public GameObject indicator;
    public List<Image> weekImages;
    public TextMeshProUGUI phaseNameText;

    public MoonSpriteSwitcher switcher;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateWeeklyMoonSprites();
        UpdateIndicatorPosition();
        TimeAndDay.Instance.OnTimeOfDayChanged += () =>
        {
            //UpdateWeeklyMoonSprites();
            //UpdateIndicatorPosition();
            phaseNameText.text = switcher.currentMoonPhase;
        };
    }
    void UpdateWeeklyMoonSprites()
    {
        List<Sprite> moons = switcher.GetWeeklyMoonSprites();
        for(int i=0; i < 7; i++)
        {
            weekImages[i].sprite = moons[i];
        }
     
    }

    public void UpdateIndicatorPosition()
    {
        // 1. Get today's day of the week (Sunday=0, Monday=1, ... Saturday=6)
        int dayOfWeek = (int)DateTime.Now.DayOfWeek;

        // 2. Convert to Index (0-6) where Monday is 0 and Sunday is 6
        // If Sunday (0) -> (0 + 6) % 7 = 6
        // If Monday (1) -> (1 + 6) % 7 = 0
        int slotIndex = (dayOfWeek + 6) % 7;

        // 3. Safety Check
        if (slotIndex >= 0 && slotIndex < weekImages.Count)
        {
            indicator.transform.position = weekImages[slotIndex].transform.position;
        }
    }
}

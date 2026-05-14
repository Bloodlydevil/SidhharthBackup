using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System;
using UnityEngine.UI;

public class PanchangUI : MonoBehaviour
{
    [SerializeField] private PanchangLoader loader;
    [SerializeField] private TimeAndDay timeAndDay;
    [SerializeField] private FestivalEvaluator evaluator;

    [Header("Script Refrences")]
    
    [Header("UI Refrences")]
    [SerializeField] private Button m_DateButton;
    [SerializeField] private Button m_TimeOfDayButton;
    [SerializeField] private Button m_TimeButton;
    [SerializeField] private Button m_WeekdayButton;
    [SerializeField] private DescriptionBox m_descriptionBox;
    public TextMeshProUGUI TXT_DateMonthAndDay;
    public TextMeshProUGUI TXT_Date;
    public TextMeshProUGUI TXT_TimeOfDay;
    public TextMeshProUGUI TXT_Time;
    public TextMeshProUGUI TXT_Weekday;
    public TextMeshProUGUI TXT_MoonPhase;

    public FestivalButton festivalButtonPrefab;
    public Transform buttonParent;

    private List<FestivalButton> spawnedButtons = new List<FestivalButton>();
    void Start()
    {
        Display();
        SpawnTodayFestivalButtons();

        TimeAndDay.Instance.OnTimeOfDayChanged += OnTimeOfDayChanged;
        m_DateButton.onClick.AddListener(() => m_descriptionBox.UpdateDescriptionText(timeAndDay.DateDescriptionText));
        m_TimeOfDayButton.onClick.AddListener(() => m_descriptionBox.UpdateDescriptionText(timeAndDay.TimeOfDayDescriptionText));
        m_TimeButton.onClick.AddListener(() => m_descriptionBox.UpdateDescriptionText(timeAndDay.TimeDescriptionText));
        m_WeekdayButton.onClick.AddListener(() => m_descriptionBox.UpdateDescriptionText(timeAndDay.WeekdayDescriptionText));
    }

    private void OnTimeOfDayChanged()
    {
        TXT_Time.text = timeAndDay.TimeText;
        TXT_TimeOfDay.text = timeAndDay.TimeOfDayText;
        TXT_DateMonthAndDay.text = timeAndDay.DateMonthDayText;
    }
    public void Display()
    {
        PanchangData today = loader.GetTodayPanchang();
        if (today == null) return;
        TXT_Date.text = today.date;
        TXT_Weekday.text = today.weekday;
        TXT_MoonPhase.text = today.hinduMoonPhase;

    }

    void SpawnTodayFestivalButtons()
    {
        ClearButtons();
        List<Festival> todaysFestivals =
            evaluator.GetFestivalsForDay(System.DateTime.Now);

        int count = Mathf.Min(todaysFestivals.Count, 3);

        for (int i = 0; i < count; i++)
        {
            FestivalButton btn =
                Instantiate(festivalButtonPrefab, buttonParent);

            btn.Setup(todaysFestivals[i], evaluator.festAudios,m_descriptionBox);
            spawnedButtons.Add(btn);
        }
    }

    void ClearButtons()
    {
        foreach (var btn in spawnedButtons)
        {
            Destroy(btn.gameObject);
        }
        spawnedButtons.Clear();
    }
}
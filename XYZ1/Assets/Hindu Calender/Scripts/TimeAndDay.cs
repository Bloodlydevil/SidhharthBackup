using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;
using IndieStudio.EnglishTracingBook.Game;
using MyThings.ExtendableClass;

public class TimeAndDay : Singleton<TimeAndDay>
{
    [Serializable]
    private struct TimeOfDayInfo
    {
        public TimeOfDay DayTime;
        public int HourRangeStart; // Inclusive start of the hour range (e.g., 5 for 5 AM)
        public int HourRangeEnd;
        public string Description;
        public AudioClip AudioClip;
        public readonly bool IsInRange(int hour)
        {
            if (HourRangeStart <= HourRangeEnd)
                return hour >= HourRangeStart && hour < HourRangeEnd;
            else
                return hour >= HourRangeStart || hour < HourRangeEnd;
        }
    }
    private enum TimeOfDay
    {
        Error,
        Morning,
        Afternoon,
        Evening,
        Night
    }
    private enum MonthOfYear
    {
        None,
        January,
        Febrary,
        March,
        April,
        May,
        June,
        July,
        Augest,
        September,
        October,
        Novemeber,
        December
    }

    public string TimeOfDayText {  get; private set; }
    public string TimeText {  get; private set; }
    public string TimeOfDayDescriptionText {  get; private set; }
    public string TimeDescriptionText {  get; private set; }
    public string WeekdayDescriptionText {  get; private set; }
    public string DateDescriptionText {  get; private set; }
    public string DateMonthDayText {  get; private set; }

    [Header("Lists of Audios")]
    public List<AudioClip> bridgeAudios;
    [SerializeField] private TimeOfDayInfo[] timeOfDayInfos;

    public List<AudioClip> daysOfWeekAudios;
    public List<AudioClip> monthAudios;
    public List<AudioClip> daysOfMonthAudios;
    public List<AudioClip> hoursOfDayAudios;
    public List<AudioClip> minutesOfHour;


    public event Action OnTimeOfDayChanged;

    AudioClip timeOfDayClip;
    AudioClip weekDayClip;
    DateTime now;

    static readonly string[] ordinals =
    {
        "", "first","second","third","fourth","fifth","sixth","seventh",
        "eighth","ninth","tenth","eleventh","twelfth","thirteenth",
        "fourteenth","fifteenth","sixteenth","seventeenth","eighteenth",
        "nineteenth","twentieth","twenty first","twenty second",
        "twenty third","twenty fourth","twenty fifth","twenty sixth",
        "twenty seventh","twenty eighth","twenty ninth","thirtieth",
        "thirty first"
    };
    private void FixedUpdate()
    {
        now = DateTime.Now;




        if (TimeText == now.ToString("hh:mm tt"))
            return;

        // ---- EXACT TIME ----
        TimeText = now.ToString("hh:mm tt");

        // ---- TIME OF DAY (Morning/Afternoon etc) ----
        TimeOfDayText = GetTimeOfDay(now.Hour).ToString();

        //----Time of Day description-------
        TimeOfDayDescriptionText = GetTimeOfDayDescription(GetTimeOfDay(now.Hour));

        TimeDescriptionText = GetSpokenTime(now);

        WeekdayDescriptionText = "Today is " + GetSpokenWeekday(now);

        DateDescriptionText = "Today is " + GetShortSpokenDate(now);

        DateMonthDayText = GetMonthAndDay(now);


        OnTimeOfDayChanged?.Invoke();

    }

    private TimeOfDay GetTimeOfDay(int hour)
    {
        foreach(var Hour in timeOfDayInfos)
        {
            if (Hour.IsInRange(hour))
            {
                timeOfDayClip = Hour.AudioClip;
                return Hour.DayTime;
            }
        }
        return TimeOfDay.Error;
    }

    public void PlayTimeOFDayClip()
    {
        StopAllCoroutines();
        AudioSources.instance.PlayAudioClip(timeOfDayClip);
    }

    string GetTimeOfDayDescription(TimeOfDay timeOFDay)
    {
        foreach(var Hour in timeOfDayInfos)
        {
            if (Hour.DayTime == timeOFDay)
                return Hour.Description;
        }
        return "ERROR";
    }

    public static string GetSpokenTime(DateTime time)
    {
        // "h"  = 12-hour clock (e.g., 1, 12, 5)
        // "mm" = Minutes with leading zero (e.g., 05, 30)
        // "tt" = AM/PM
        return $"it is {time:h:mm} {time.ToString("tt").ToLower()}";
    }

    public  string GetSpokenWeekday(DateTime date)
    {
        weekDayClip = daysOfWeekAudios[(int)date.DayOfWeek];
        return date.DayOfWeek.ToString();
    }
    public void PlayWeekDayAudio()
    {
        StopAllCoroutines();
        AudioSources.instance.PlayAudioClip(weekDayClip);
    }
    public  string GetShortSpokenDate(DateTime date)
    {
        return $"{(MonthOfYear)date.Month} {ordinals[date.Day]}";
    }

    public void PlayDateAudio()
    {
        List<AudioClip> dateClip = new List<AudioClip>
        {
            bridgeAudios[0],
            monthAudios[now.Month - 1],
            daysOfMonthAudios[now.Day - 1]
        };
        AudioSources.instance.StopAudioClip();
        StopAllCoroutines();
        StartCoroutine(PlaySequenceRoutine(dateClip));
    }

    public void PlayTimeAudio()
    {
        List<AudioClip> timeClip = new List<AudioClip>();

        // --- 1. HOUR CLIP ("It is twelve") ---
        // Convert 24h (0-23) to 12h format (1-12)
        int hour12 = now.Hour % 12;
        if (hour12 == 0) hour12 = 12; // Handle midnight/noon being 0

        // Convert to Array Index (0-11)
        int hourIndex = hour12 - 1;
        timeClip.Add(hoursOfDayAudios[hourIndex]);


        // --- 2. MINUTE CLIP ("thirty") ---
        // Direct map: minute 30 -> index 30
        int minuteIndex = now.Minute;
        timeClip.Add(minutesOfHour[minuteIndex]);


        // --- 3. AM/PM CLIP ("am") ---
        // If hour is 0-11 -> AM (index 0), if 12-23 -> PM (index 1)
        int amPmIndex = now.Hour < 12 ? 9 :10;
        timeClip.Add(bridgeAudios[amPmIndex]);
        AudioSources.instance.StopAudioClip();
        StopAllCoroutines();
        StartCoroutine(PlaySequenceRoutine(timeClip));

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
    public static string GetMonthAndDay(DateTime date)
    {
        return $"{(MonthOfYear)date.Month} {date.Day}";
    }
    public static int GetWeekDayNumber(string weekDay)
    {
        for (int i = 0; i < 7; i++)
        {
            if (Enum.GetName(typeof(DayOfWeek), i).Equals(weekDay, StringComparison.OrdinalIgnoreCase))
                return i;
        }
        return 0;
    }
}
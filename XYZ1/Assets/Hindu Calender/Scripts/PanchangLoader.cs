using UnityEngine;
using System;
using System.Collections.Generic;

public class PanchangLoader : MonoBehaviour
{
    public TextAsset panchang2026;

    private Dictionary<string, PanchangData> m_panchangByDate = new Dictionary<string, PanchangData>();

    void Awake()
    {
        LoadData();
    }

    void LoadData()
    {
        string wrappedJson = "{\"days\":" + panchang2026.text + "}";
        PanchangDataSet dataSet = JsonUtility.FromJson<PanchangDataSet>(wrappedJson);

        foreach (var item in dataSet.days)
        {
            m_panchangByDate.Add(item.date, item);
        }
    }

    public PanchangData GetTodayPanchang() => GetPanchangByDate(DateTime.Now.ToString("yyyy-MM-dd"));
    public PanchangData GetPanchangTomrrow() => GetPanchangByDate(DateTime.Now.AddDays(1).ToString("yyyy-MM-dd"));

    public PanchangData GetPanchangByDate(string Date)
    {
        if (m_panchangByDate.ContainsKey(Date))
            return m_panchangByDate[Date];
        return null;
    }

}

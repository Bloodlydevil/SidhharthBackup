using System;

[Serializable]
public class PanchangData
{
    public string date;
    public string weekday;
    public string hinduDate;

    public float sunLongitude;
    public float moonLongitude;

    public string paksha;
    public int tithi;
    public int nakshatra;
    public int yoga;

    public string moonPhase;
    public string hinduMoonPhase;
}

[Serializable]
public class PanchangDataSet
{
    public PanchangData[] days;
}

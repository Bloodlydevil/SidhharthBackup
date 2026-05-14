using System;

[System.Serializable]
public class Festival
{
    public string id;
    public string name;
    public string date;        // "YYYY-MM-DD"
    public string description;
    public string region;
}

[System.Serializable]
public class FestivalDataSet
{
    public int year;
    public Festival[] festivals;
}

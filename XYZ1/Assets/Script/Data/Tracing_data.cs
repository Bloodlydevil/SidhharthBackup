using System;
using System.Collections.Generic;
[Serializable]
public struct Tracing_data :IProgressData
{
    public string letter;
    public int attempts;
    public int guided_time_milli_sec;
    public int unguided_time_milli_sec;
    public List<Tracing_data_event> events;

    public readonly string StorageName => nameof(Tracing_data) + "\\" + letter;

    public readonly string NetworkName => nameof(Tracing_data);

    public readonly IProgressData Merge(IProgressData other)
    {
        var OtherProgressData = (Tracing_data)other;
        Tracing_data NewData;
        NewData.letter = letter;
        NewData.attempts = attempts + OtherProgressData.attempts;
        NewData.guided_time_milli_sec = guided_time_milli_sec + OtherProgressData.guided_time_milli_sec;
        NewData.unguided_time_milli_sec = unguided_time_milli_sec + OtherProgressData.unguided_time_milli_sec;
        NewData.events = new List<Tracing_data_event>();
        NewData.events.AddRange(events);
        NewData.events.AddRange(OtherProgressData.events);
        return NewData;
    }
}
public enum TracingType
{
    guided,
    unguided
}
[Serializable]
public struct Tracing_data_event
{
    public TracingType mode;
    public int time_milli_sec;
    public long played_at;
    public bool completed;
}
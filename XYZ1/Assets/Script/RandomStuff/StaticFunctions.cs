using System.Collections.Generic;
using UnityEngine;

public static class StaticFunctions
{
    public static TracingMode GetTracingMode(this TracingState state)
    {
        return state == TracingState.Learning ? TracingMode.FILL : TracingMode.LINE;
    }
    public static TracingType GetTracingType(this TracingState state)
    {
        return state == TracingState.Learning ? TracingType.guided : TracingType.unguided;
    }
    public static bool IsLearning(this TracingMode state) => state == TracingMode.FILL;

    public static void Shuffle<t>(this List<t> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randIndex = Random.Range(i, list.Count);
            (list[i], list[randIndex]) = (list[randIndex], list[i]);
        }
    }
}

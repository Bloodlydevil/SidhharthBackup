using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="HinduSO",menuName ="SO/HinduCalander/HinduSO")]
public class HinduPhaseSO : ScriptableObject
{
    public string[] HinduPhase;
    public Dictionary<string, int> HinduPhaseDic=new Dictionary<string, int>();

    private void OnValidate()
    {
        for (int i = 0; i < HinduPhase.Length; i++)
        {
            HinduPhaseDic[HinduPhase[i]] = i;
        }
    }
}

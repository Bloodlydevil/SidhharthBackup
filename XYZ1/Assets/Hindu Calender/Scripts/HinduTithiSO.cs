using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="HinduTithiSO",menuName ="SO/HinduCalander/HinduTithiSO")]
public class HinduTithiSO : ScriptableObject
{
    public string[] HinduTithi;
    public Dictionary<string, int> HinduTithiDic=new Dictionary<string, int>();

        private void OnValidate()
        {
            for (int i = 0; i < HinduTithi.Length; i++)
            {
                HinduTithiDic[HinduTithi[i]] = i;
            }
    }


    //        "Pratipada" => 1,
    //        "Dwitiya" => 2,
    //        "Tritiya" => 3,
    //        "Chaturthi" => 4,
    //        "Panchami" => 5,
    //        "Shashthi" => 6,
    //        "Saptami" => 7,
    //        "Ashtami" => 8,
    //        "Navami" => 9,
    //        "Dashami" => 10,
    //        "Ekadashi" => 11,
    //        "Dwadashi" => 12,
    //        "Trayodashi" => 13,
    //        "Chaturdashi" => 14,
    //        "Purnima" => 15,
    //        "Amavasya" => 15,
    //}
}

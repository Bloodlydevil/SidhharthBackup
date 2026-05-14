using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class Indicator : MonoBehaviour
{
    [Header("Refrences")]
    public MoonSpriteSwitcher switcher;
    public TextMeshProUGUI TXT_CurrentPhase;
    public  Image indicator;

    [Header("Sprites")]
    public List<Image> moonPhaseImages;

    void Update()
    {
        UpdateIndicator();
    }
    void UpdateIndicator()
    {
        int currentIndex = switcher.GetSpriteIndexFromPhase();
        Vector3 curruntPos = indicator.gameObject.transform.position;
        Vector3 newPos = new Vector3(moonPhaseImages[currentIndex].transform.position.x, curruntPos.y, curruntPos.z);
        indicator.transform.position = newPos;
        TXT_CurrentPhase.text = switcher.currentMoonPhase;
    }

}

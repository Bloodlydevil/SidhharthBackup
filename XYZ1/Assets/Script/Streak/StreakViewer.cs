using TMPro;
using UnityEngine;

public class StreakViewer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI streakText;

    private void Start()
    {
        streakText.text=StreakManager.GetCurrentStreak().ToString();
    }
}

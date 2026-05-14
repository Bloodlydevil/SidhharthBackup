using UnityEngine;

public class ClearPrefsOnce : MonoBehaviour
{
    void Start()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("PlayerPrefs cleared");
        Destroy(this);
    }
}

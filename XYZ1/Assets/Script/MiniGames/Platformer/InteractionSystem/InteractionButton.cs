using UnityEngine;
using UnityEngine.UI;

public class InteractionButton : MonoBehaviour
{
    [SerializeField] private GameObject buttonGameObject; // The actual UI Button object

    private void Start()
    {
        // Hide button at start
        buttonGameObject.SetActive(false);
    }

    public void ShowButton()
    {
        buttonGameObject.SetActive(true);
    }

    public void HideButton()
    {
        buttonGameObject.SetActive(false);
    }
}
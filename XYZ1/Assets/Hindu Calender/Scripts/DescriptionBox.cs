using UnityEngine;
using TMPro;

public class DescriptionBox : MonoBehaviour
{
    [SerializeField] private Animator animator;
    public TextMeshProUGUI descritpionTextBox;
    void Start()
    {
        animator.SetBool("buttonPressed", false);
    }
    public void UpdateDescriptionText(string text)
    {
        descritpionTextBox.text = text;
        animator.SetBool("buttonPressed", true);
    }
}

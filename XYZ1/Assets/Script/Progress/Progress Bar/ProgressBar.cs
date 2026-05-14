using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    [SerializeField] Image fillImage;
    [SerializeField] Gradient progressColorGradient;

    // Sets the progress value and updates color
    public void SetProgress(float value)
    {
        if (fillImage == null) return;

        fillImage.fillAmount = value;

        if (progressColorGradient != null)
        {
            fillImage.color = progressColorGradient.Evaluate(value);
        }
    }

    // Reset the bar
    public void ResetBar()
    {
        if (fillImage != null) fillImage.fillAmount = 0f;
    }
}
using System.Collections;
using TMPro;
using UnityEngine;

public class TextTyper : MonoBehaviour
{
    public TMP_Text textMeshPro;
    [SerializeField] private float totalRevealTime = 1.0f;
    [SerializeField] private float totalHideTime = 0.8f;

    private string fullText = "";
    private Coroutine currentCoroutine;

    public float TotalRevealTime
    {
        get => totalRevealTime+0.2f;
        set => totalRevealTime = value - 0.2f;
    }
    public float TotalHideTime
    {
        get => totalHideTime + 0.2f;
        set => totalHideTime = value - 0.2f;
    }


    /// <summary>
    /// Set the full text and hide it initially
    /// </summary>
    public void TypeText(string text)
    {
        fullText = text;
        textMeshPro.text = "<alpha=#00>" + fullText;
        RevealText();
    }
    public void SetText(string text)
    {
        fullText = text;
        textMeshPro.text = text;
    }
    /// <summary>
    /// Start revealing text over time
    /// </summary>
    public void RevealText()
    {
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        currentCoroutine = StartCoroutine(RevealRoutine());
    }

    /// <summary>
    /// Start hiding text over time
    /// </summary>
    public void UnwriteText()
    {
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        currentCoroutine = StartCoroutine(HideRoutine());
    }

    private IEnumerator RevealRoutine()
    {
        int total = fullText.Length;
        float delay = totalRevealTime / total;

        for (int i = 1; i <= total; i++)
        {
            string visible = fullText[..i];
            string hidden = fullText[i..];
            textMeshPro.text = visible +  "<alpha=#00>" + hidden;
            yield return new WaitForSeconds(delay);
        }

        currentCoroutine = null;
    }

    private IEnumerator HideRoutine()
    {
        int total = fullText.Length;
        float delay = totalHideTime / total;

        for (int i = total - 1; i >= 0; i--)
        {
            string visible = fullText[..i];
            string hidden = fullText[i..];
            textMeshPro.text = visible + "<alpha=#00>" + hidden;
            yield return new WaitForSeconds(delay);
        }

        currentCoroutine = null;
    }
}

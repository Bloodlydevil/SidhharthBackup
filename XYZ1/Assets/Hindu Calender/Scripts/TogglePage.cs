using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using IndieStudio.EnglishTracingBook.Game;

public class TogglePage : MonoBehaviour
{
    [SerializeField] private AudioClip m_IntroAudio;

    public GameObject IntroCanvas;
    public GameObject HomeCanvas;
    public GameObject moonInfoCanvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioSources.instance.PlayAudioClip(m_IntroAudio);
        IntroCanvas.SetActive(true);
        HomeCanvas.SetActive(false);
        moonInfoCanvas.SetActive(false);
        StartCoroutine(LoadHome());
    }
    public void ToggleMoonInfoCanvas()
    {
        moonInfoCanvas.SetActive(!moonInfoCanvas.activeSelf);
    }

    public void SkipMainCanvas()
    {
        HomeCanvas.SetActive(true);
        IntroCanvas.SetActive(false);
    }

    IEnumerator LoadHome()
    {
        yield return new WaitForSeconds(6f);
        SkipMainCanvas();
    }
}

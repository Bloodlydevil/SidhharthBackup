using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;
using System.Collections.Generic;
public class SelectInOrderGameManager : Singleton<SelectInOrderGameManager>
{
    [SerializeField] SelectInOrderLessonItemSO lesson;

    [Header("UI")]
    [SerializeField] Image background;
    [SerializeField] Image mascotImage;
    [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] TextMeshProUGUI totalOrbs;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    bool isSkipping = false;
    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as SelectInOrderLessonItemSO;
        if (lesson.isPlatformer) backButton.gameObject.SetActive(false);

        SetupUI();

        // Start the spawning process
        if (lesson != null)
        {
            OptionSpawner.Instance.SpawnOptions(lesson);
        }
        else
        {
            Debug.Log("Error");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public SelectInOrderLessonItemSO Lesson => lesson;
    void SetupUI()
    {
        // Buttons
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        nextButton.gameObject.SetActive(false);

        // UI
        background.sprite = lesson.background;
        mascotImage.sprite = lesson.mascotInitial;
        headingText.text = lesson.headingText;
        headingText.font = lesson.headingFont;
    }

    void Skip()
    {
        if (isSkipping) return; // Exit if we are already in the process of skipping
        isSkipping = true;


        nextButton.interactable = false;
        TimerManager.Create(1.5f, () =>
        {
            LessonManager.Instance.CurrentLesson.LoadNextItem();
        }).Start();
    }

    void Back()
    {
        backButton.interactable = false;
        if (AudioSources.instance != null)
            AudioSources.instance.VoiceSource.Stop();
        TimerManager.Create(1.5f, () =>
        {
            LessonManager.Instance.CurrentLesson.LoadNextItem(-lesson.backwardSkip - 1, TransitionType.None);
        }).Start();
    }
    public void PlayFeedback(string text, AudioClip audio)
    {
        totalOrbs.text = text; // Or wherever you show dialogue
        if (audio != null) AudioSources.instance.PlayAudioClip(audio);
    }
    public void CompleteGame()
    {
        nextButton.gameObject.SetActive(true);
        mascotImage.sprite = lesson.mascotFinal;
    }

}

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;
using System.Collections.Generic;
public class ArrangeStepsGameManager : Singleton<ArrangeStepsGameManager>
{
   ArrangeStepsLessonItemSO lesson;

    [Header("UI")]
    [SerializeField] Image background;
    [SerializeField] TextMeshProUGUI headingText;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    bool isSkipping;
    public int filledCards=0;
    bool isGameComplete= false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as ArrangeStepsLessonItemSO;
        if (lesson.backGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.backGroundAudio);
        if (lesson.isPlatformer) backButton.gameObject.SetActive(false);
        PlayFeedback(lesson.questionAudio);
        SetupUI();
    }

    // Update is called once per frame
    void Update()
    {
        if (filledCards == lesson.steps.Length)
        {
            GameComplete();
        }
    }

    public void SetupUI()
    {
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        nextButton.gameObject.SetActive(false);
        if (lesson.background != null && lesson.headingTitle != null)
        {
            background.sprite = lesson.background;
            headingText.text = lesson.headingTitle;
        }

    }

    public void Skip()
    {
        if (isSkipping) return; // Exit if we are already in the process of skipping
        isSkipping = true;


        nextButton.interactable = false;
        TimerManager.Create(1.5f, () =>
        {
            LessonManager.Instance.CurrentLesson.LoadNextItem();
        }).Start();
    }

    public void Back()
    {
        backButton.interactable = false;
        if (AudioSources.instance != null)
            AudioSources.instance.VoiceSource.Stop();
        TimerManager.Create(1.5f, () =>
        {
            LessonManager.Instance.CurrentLesson.LoadNextItem(-lesson.backwardSkip - 1, TransitionType.None);
        }).Start();
    }

    public void GameComplete()
    {
        if (!isGameComplete)
        {
            isGameComplete = true;
            nextButton.gameObject.SetActive(true);
            if (lesson.gameCompleteAudio != null)
                PlayFeedback(lesson.gameCompleteAudio);
        }

    }

    void PlayFeedback(AudioClip audio)
    {

        if (audio == null) return;

        AudioSources.instance.PlaySFXClip(audio,false);
    }

    public void PlaySuccessAudio()
    {
        if (lesson.sucessAudio)
            PlayFeedback(lesson.sucessAudio);
    }
    public void PlayFailAudio()
    {
        if(lesson.failAudio!=null)
            PlayFeedback(lesson.failAudio);
    }
}

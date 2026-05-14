using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;
using System.Collections.Generic;

public class BalanceMinigameGameManager : Singleton<BalanceMinigameGameManager>
{
    BalanceMinigameLessonitem lesson;

    [Header("UI")]
    [SerializeField] Image background;
    [SerializeField] Image imageToBalance;
    [SerializeField] TextMeshProUGUI headingText;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;
    [SerializeField] Button rightButton;
    [SerializeField] Button leftButton;

    bool isSkipping = false;

    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as BalanceMinigameLessonitem;

        if (lesson.BackGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);
        if(lesson.isPlatformer) backButton.gameObject.SetActive(false);
        SetupUI();
        PlayFeedback(lesson.lessonAudio);
    }

    void PlayFeedback( AudioClip audio)
    {

        if (audio == null) return;

        AudioSources.instance.PlayAudioClip(audio);
    }



    public BalanceMinigameLessonitem Lesson => lesson;
    void SetupUI()
    {
        // Buttons
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        nextButton.gameObject.SetActive(false);

        // UI
        background.sprite = lesson.background;
        headingText.text = lesson.headingText;
        leftButton.image.sprite = lesson.buttonImage;
        rightButton.image.sprite = lesson.buttonImage;
        imageToBalance.sprite = lesson.imageToBalance;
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
            LessonManager.Instance.CurrentLesson.LoadNextItem(-lesson.backwardSkip - 1,TransitionType.None);
        }).Start();
    }
}

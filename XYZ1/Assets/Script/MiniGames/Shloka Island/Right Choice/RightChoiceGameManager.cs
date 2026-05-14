using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.Timer;
using MyThings.ExtendableClass;
using System.Collections.Generic;
using IndieStudio.EnglishTracingBook.Game;
using System;

public class RightChoiceGameManager : Singleton<RightChoiceGameManager>
{
    [SerializeField]RightChoiceLessonItem lesson;

    [Header("UI")]
    public Image bg;
    public TextMeshProUGUI titleText;
    public Image mainMascotImage;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    bool isSkipping;
    bool isLocked;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    protected override void Awake()
    {
        _instance = null;
        base.Awake();
    }

    void Start()
    {
        //lesson = LessonManager.Instance.CurrentLesson.CurrenItem as RightChoiceLessonItem;

        if (lesson.BackGroundAudio != null)
            AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);

        if (lesson.isPlatformer) backButton.gameObject.SetActive(false);
        PlayFeedback(lesson.dialogueQuestionAudio);

        bg.sprite = lesson.normalBackground;
        titleText.text = lesson.titleText;
        titleText.font = lesson.headingFont;
        mainMascotImage.sprite = lesson.mainMascot;

        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        nextButton.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Skip()
    {
        if (isSkipping) return;
        isSkipping = true;

        nextButton.interactable = false;

        if (!lesson.isPlatformer)
        {
            TimerManager.Create(1.5f, () =>
            {
                LessonManager.Instance.CurrentLesson.LoadNextItem();
            }).Start();
        }
        else
        {
            LessonManager.Instance.CurrentLesson.LoadNextItem();
        }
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

    public void OnChoiceClicked(RightChoiceLessonItem.ImageChoicesData data)
    {
        PlayFeedback(data.feedbackAudio);

        if (data.isCorrect)
            HandleCorrect(data);
        else
            HandleWrong(data);
    }

    public RightChoiceLessonItem Lesson => lesson;
    private void HandleWrong(RightChoiceLessonItem.ImageChoicesData data)
    {
        mainMascotImage.sprite = data.feedbackMascot;
        // Change background and character appearance

        if (lesson.correctAudio != null)
            AudioSources.instance.PlaySFXClip(lesson.wrongAudio, false);
    }

    private void HandleCorrect(RightChoiceLessonItem.ImageChoicesData data)
    {
        mainMascotImage.sprite = data.feedbackMascot;
        nextButton.gameObject.SetActive(true);
        // Change background and character appearance

        if (lesson.correctAudio != null)
            AudioSources.instance.PlaySFXClip(lesson.correctAudio, false);
    }

    void PlayFeedback(AudioClip audio)
    {
        if (audio == null) return;
        AudioSources.instance.PlayAudioClip(audio);
    }
}

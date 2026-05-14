using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;
using System.Collections.Generic;

public class ShlokaIslandBalloonGameManager : Singleton<ShlokaIslandBalloonGameManager>
{
    [HideInInspector] ShlokaIslandBalloonLessonItemSO lesson;

    [Header("UI")]
    [SerializeField] Image background;
    [SerializeField] Image dialogueBox;
    [SerializeField] Image mascot;
    [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] TextMeshProUGUI dialogueText;
    
    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    // List to hold balloon instances
    private List<ShlokaIslandBalloonItem> activeBalloons = new List<ShlokaIslandBalloonItem>();
    int totalCorrect;
    int correctPopped;
    bool isSkipping = false;

    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as ShlokaIslandBalloonLessonItemSO;
        
        if(lesson.BackGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);
        if(lesson.isPlatformer) backButton.gameObject.SetActive(false);
        
        SetupUI();
        CountCorrectBalloons();
    }

    void CountCorrectBalloons()
    {
        totalCorrect = 0;

        for (int i = 0; i < lesson.balloons.Length; i++)
        {
            if (lesson.balloons[i].isCorrect)
                totalCorrect++;
        }
    }

    public void OnBalloonClicked(ShlokaIslandBalloonLessonItemSO.BalloonData data)
    {
        // Plays the dialogue audio as well as pop sound
        AudioSources.instance.PlaySFXClip(data.balloonPop, false);
        PlayFeedback(data.feedbackDialogue, data.feedbackAudio);

        if (data.isCorrect)
            HandleCorrect(data);
        else
            HandleWrong();
    }

    void HandleCorrect(ShlokaIslandBalloonLessonItemSO.BalloonData data)
    {
        mascot.sprite = lesson.mascotCorrect;
        correctPopped++;

        if (correctPopped >= totalCorrect)
        {
            DisableAllRemainingBalloons();
            TimerManager.Create(data.feedbackAudio.length, () =>
            {
                nextButton.gameObject.SetActive(true);

                TimerManager.Create(1.5f, () =>
                {
                    Skip();
                }).Start();

            }).Start();
        }
    }

    void HandleWrong()
    {
        mascot.sprite = lesson.mascotNormal;
    }

    void PlayFeedback(string text, AudioClip audio)
    {
        if(lesson.dialogueText != null) dialogueText.text = text;

        if (audio == null) return;

        AudioSources.instance.PlayAudioClip(audio);
    }

    
    // Helper Method to be called by balloonitem to add and remove from list
    public void RegisterBalloon(ShlokaIslandBalloonItem balloon)
    {
        if (!activeBalloons.Contains(balloon))
            activeBalloons.Add(balloon);
    }

    public void UnregisterBalloon(ShlokaIslandBalloonItem balloon)
    {
        if (activeBalloons.Contains(balloon))
            activeBalloons.Remove(balloon);
    }

    void DisableAllRemainingBalloons()
    {
        // Iterate through the list
        foreach (var balloon in activeBalloons)
        {
            if (balloon != null)
            {
                balloon.DisableInteraction();
            }
        }
    }

    public ShlokaIslandBalloonLessonItemSO Lesson => lesson;
    void SetupUI()
    {
        // Buttons
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        nextButton.gameObject.SetActive(false);

        // UI
        background.sprite = lesson.background;
        dialogueBox.sprite = lesson.dialogueBoxBackground;
        mascot.sprite = lesson.mascotNormal;
        PlayFeedback(lesson.dialogueText, lesson.QuestionAudio);
        headingText.text = lesson.headingText;

        if (lesson.dialogueFont != null)
        {
            headingText.font = lesson.headingFont;
            dialogueText.font = lesson.dialogueFont;
        }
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
}

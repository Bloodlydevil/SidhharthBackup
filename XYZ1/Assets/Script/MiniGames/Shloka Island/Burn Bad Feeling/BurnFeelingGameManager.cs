using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;
using System.Collections.Generic;

public class BurnFeelingGameManager : Singleton<BurnFeelingGameManager>
{
    [HideInInspector] BurnFeelingLessonItemSO lesson;

    [Header("UI")]
    [SerializeField] Image background;
    [SerializeField] Image dialogueBox;
    [SerializeField] Image mascot;
    [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] TextMeshProUGUI dialogueText;

    [Header("Feedback")]
    [SerializeField] float feedbackDelay = 1.5f;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    List<BurnFeelingItem> activeItems = new List<BurnFeelingItem>();

    int totalCorrect;
    int correctBurned;
    bool isSkipping = false;

    void Start()
    {
        BurnFeelingItem.IsLocked = false;

        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as BurnFeelingLessonItemSO;

        if (lesson.BackGroundAudio != null)
            AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);

        if (lesson.isPlatformer)
            backButton.gameObject.SetActive(false);

        SetupUI();
        CountCorrectFeelings();
        PlayQuestionDialogue();
    }

    void CountCorrectFeelings()
    {
        totalCorrect = 0;

        for (int i = 0; i < lesson.feelings.Length; i++)
        {
            if (lesson.feelings[i].isCorrect)
                totalCorrect++;
        }
    }

    void PlayQuestionDialogue()
    {
        dialogueText.text = lesson.questionDialogueText;

        if (lesson.questionDialogueAudio == null) return;

        AudioSources.instance.PlayAudioClip(lesson.questionDialogueAudio);
    }

    public void OnFeelingDropped(BurnFeelingItem item)
    {
        BurnFeelingItem.IsLocked = true;
        item.DisableInput();

        if (item.IsCorrect)
            HandleCorrect(item);
        else
            HandleWrong(item);
    }

    void HandleCorrect(BurnFeelingItem item)
    {
        mascot.sprite = lesson.mascotCorrect;
        dialogueText.text = lesson.correctDialogue;

        PlayAudio(item.FeedbackAudio);

        TimerManager.Create(feedbackDelay, () =>
        {
            Destroy(item.gameObject);
            correctBurned++;

            BurnFeelingItem.IsLocked = false;

            if (correctBurned >= totalCorrect)
            {
                DisableAllRemainingItems();
                nextButton.gameObject.SetActive(true);

                TimerManager.Create(3.0f, () =>
                {
                    Skip();
                }).Start();
            }

        }).Start();
    }

    void HandleWrong(BurnFeelingItem item)
    {
        item.ShowCross();

        mascot.sprite = lesson.mascotIdle;
        dialogueText.text = lesson.wrongDialogue;

        PlayAudio(item.FeedbackAudio);

        TimerManager.Create(feedbackDelay, () =>
        {
            item.ReturnToStartPosition();
            BurnFeelingItem.IsLocked = false;
        }).Start();
    }

    public void RegisterItem(BurnFeelingItem item)
    {
        if (!activeItems.Contains(item))
            activeItems.Add(item);
    }

    public void UnregisterItem(BurnFeelingItem item)
    {
        if (activeItems.Contains(item))
            activeItems.Remove(item);
    }

    void DisableAllRemainingItems()
    {
        foreach (var item in activeItems)
        {
            if (item != null)
                item.DisableInput();
        }
    }

    void PlayAudio(AudioClip clip)
    {
        if (clip == null) return;

        AudioSources.instance.PlayAudioClip(clip);
    }

    void SetupUI()
    {
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        nextButton.gameObject.SetActive(false);

        background.sprite = lesson.background;
        dialogueBox.sprite = lesson.dialogueBoxBackground;
        mascot.sprite = lesson.mascotIdle;

        if (lesson.headingFont != null)
        {
            headingText.font = lesson.headingFont;
            dialogueText.font = lesson.dialogueFont;
        }

        headingText.text = lesson.headingText;
        dialogueText.text = string.Empty;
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
            LessonManager.Instance.CurrentLesson.LoadNextItem(-lesson.backwardSkip - 1,TransitionType.None);
        }).Start();
    }

    public BurnFeelingLessonItemSO Lesson => lesson;
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;
using System.Collections.Generic;

public class FestivalMatchGameManager : Singleton<FestivalMatchGameManager>
{
    [HideInInspector] FestivalMatchLessonItemSO lesson;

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

    // List to hold the instances
    private List<FestivalMatchCard> activeCards = new List<FestivalMatchCard>();
    int totalCorrect;
    int correctMatched;
    bool isSkipping = false;

    // Called when the scene starts
    // Fetches lesson data, sets up UI and counts correct cards
    void Start()
    {
        FestivalMatchCard.IsLocked = false;

        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as FestivalMatchLessonItemSO;
        
        if(lesson.BackGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);
        if(lesson.isPlatformer) backButton.gameObject.SetActive(false);
        
        SetupUI();
        CountCorrectCards();
        PlayQuestionDialogue();
    }

    // Counts how many cards are marked as correct in the lesson to know when the lesson is completed
    void CountCorrectCards()
    {
        totalCorrect = 0;

        for (int i = 0; i < lesson.cards.Length; i++)
        {
            if (lesson.cards[i].isCorrect)
                totalCorrect++;
        }
    }

    // Plays the initial question dialogue and audio at scene start
    void PlayQuestionDialogue()
    {
        dialogueText.text = lesson.questionDialogueText;

        if (lesson.questionDialogueAudio == null) return;

        AudioSources.instance.PlayAudioClip(lesson.questionDialogueAudio);
    }

    // Called by DropZone when a card is dropped
    // Decides whether the card is correct or wrong
    public void OnCardDropped(FestivalMatchCard card)
    {
        FestivalMatchCard.IsLocked = true;
        card.DisableInput();

        if (card.IsCorrect)
            HandleCorrect(card);
        else
            HandleWrong(card);
    }

    // Handles correct card logic
    // Shows feedback, destroys card and checks lesson completion
    void HandleCorrect(FestivalMatchCard card)
    {
        card.ShowTick();

        mascot.sprite = lesson.mascotCorrect;
        dialogueText.text = lesson.correctDialogue;
        PlayAudio(lesson.correctDialogueAudio);

        TimerManager.Create(feedbackDelay, () =>
        {
            Destroy(card.gameObject);
            correctMatched++;

            FestivalMatchCard.IsLocked = false;
            if (correctMatched >= totalCorrect)
            {
                DisableAllRemainingCards();
                nextButton.gameObject.SetActive(true);
                TimerManager.Create(3.0f, () =>
                {
                    Skip();
                }).Start();
            }

        }).Start();
    }

    // Handles wrong card logic
    // Shows feedback and destroys the card after delay
    void HandleWrong(FestivalMatchCard card)
    {
        card.ShowCross();

        mascot.sprite = lesson.mascotIdle;
        dialogueText.text = lesson.wrongDialogue;
        PlayAudio(lesson.wrongDialogueAudio);

        TimerManager.Create(feedbackDelay, () =>
        {
            if(card.gameObject != null) Destroy(card.gameObject);
            FestivalMatchCard.IsLocked = false;
        }).Start();
    }

    // Called by FestivalMatchCard to Register and unregister instances
    public void RegisterCard(FestivalMatchCard card)
    {
        if (!activeCards.Contains(card))
            activeCards.Add(card);
    }

    public void UnregisterCard(FestivalMatchCard card)
    {
        if (activeCards.Contains(card))
            activeCards.Remove(card);
    }

    void DisableAllRemainingCards()
    {
        foreach (var card in activeCards)
        {
            if (card != null)
            {
                card.DisableInput(); // Uses the existing DisableInput method
            }
        }
    }

    // Plays a voice audio safely
    void PlayAudio(AudioClip clip)
    {
        if (clip == null) return;

        AudioSources.instance.PlayAudioClip(clip);
    }

    // Sets up all UI elements using lesson data
    void SetupUI()
    {
        // Buttons
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        nextButton.gameObject.SetActive(false);

        background.sprite = lesson.background;
        dialogueBox.sprite = lesson.dialogueBoxBackground;
        mascot.sprite = lesson.mascotIdle;
        if(lesson.headingFont != null)
        {
            headingText.font = lesson.headingFont;
            dialogueText.font = lesson.dialogueFont;
        }
        headingText.text = lesson.headingText;
        dialogueText.text = string.Empty;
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

    // Exposes lesson reference if needed by other scripts
    public FestivalMatchLessonItemSO Lesson => lesson;
}

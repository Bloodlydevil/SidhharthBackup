using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;
using UnityEngine.EventSystems;

public class MeaningMatchGameManager : Singleton<MeaningMatchGameManager>
{
    MeaningMatchLessonItemSO lesson;
    [SerializeField] MeaningMatchArrowController arrowController;

    
    [Header("UI References")]
    [SerializeField] Image background;
    [SerializeField] Image dialogueBox;
    [SerializeField] Image mascot;
    [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] TextMeshProUGUI dialogueText;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;


    // State Variables
    MeaningMatchItem selectedItem;
    int matchedCount;
    bool isSkipping;
    bool inputBlocked;

    void Start()
    {
        // Load Data
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as MeaningMatchLessonItemSO;

        if (lesson == null)
        {
            Debug.LogError("Lesson Data is null or incorrect type!");
            return;
        }

        // Setup Audio
        if (lesson.backgroundAudio != null)
            AudioSources.instance.PlayBackgroundMusic(lesson.backgroundAudio);
        if(lesson.isPlatformer) backButton.gameObject.SetActive(false);

        SetupUI();
        PlayQuestion();
    }

    /// Called by ShlokaIslandMatchItem when clicked
    public void OnItemSelected(MeaningMatchItem item)
    {
        // Block input if we are in the middle of a wrong animation or item is already done
        if (inputBlocked || item.IsDisabled) 
            return;

        // Nothing selected yet
        if (selectedItem == null)
        {
            selectedItem = item;
            item.Select();
            return;
        }

        // Clicked the SAME item
        if (selectedItem == item)
        {
            item.Deselect();
            selectedItem = null;
            return;
        }

        // Clicked a different item on the SAME SIDE
        if (item.Side == selectedItem.Side)
        {
            selectedItem.Deselect(); // Unhighlight old
            selectedItem = item;     // Set new
            item.Select();           // Highlight new
            return;
        }

        // Clicked Opposite Side

        if (item.MatchId == selectedItem.MatchId)
        {
            HandleCorrect(item, selectedItem);
        }
        else
        {
            HandleWrong(item, selectedItem);
        }
    }

    public void BeginArrow(MeaningMatchItem item, PointerEventData eventData)
    {
        selectedItem = item;
        arrowController.Begin(item.GetComponent<RectTransform>());
    }

    public void UpdateArrow(PointerEventData eventData)
    {
        arrowController.UpdateArrow(eventData.position);
    }

    public void EndArrow(PointerEventData eventData)
    {
        if (inputBlocked)
        {
            arrowController.Clear();
            return;
        }

        // Check what we landed on
        var target = eventData.pointerEnter?.GetComponent<MeaningMatchItem>();

        // If we landed on a valid target that is NOT the one we started with
        if (target != null && selectedItem != null && target != selectedItem)
        {
             // Direct Logic Check
             if (target.Side == selectedItem.Side)
             {
                 // If Switched to another item on the same side, update selection to the new one
                 selectedItem.Deselect();
                 selectedItem = target;
                 target.Select();
             }
             else
             {
                 // It is the opposite side
                 if (target.MatchId == selectedItem.MatchId)
                 {
                     HandleCorrect(target, selectedItem);
                 }
                 else
                 {
                     HandleWrong(target, selectedItem);
                 }
             }
        }
        else
        {
            // We let go on nothing (or empty space)
            if (selectedItem != null) 
            {
                selectedItem.Deselect();
                selectedItem = null;
            }
        }

        arrowController.Clear(); 
    }

    void HandleCorrect(MeaningMatchItem a, MeaningMatchItem b)
    {
        // Visuals
        mascot.sprite = lesson.mascotCorrect;
        PlayFeedback(lesson.correctDialogue, lesson.correctAudio);

        // Logic
        a.SetCorrect();
        b.SetCorrect();

        matchedCount++;
        selectedItem = null;

        // Check Win Condition
        if (matchedCount >= lesson.matchData.Length)
        {
            TimerManager.Create(2f, () =>
            {
                nextButton.gameObject.SetActive(true);
                Skip(); 
            }).Start();
        }
    }

    void HandleWrong(MeaningMatchItem a, MeaningMatchItem b)
    {
        // Lock input so user can't click other things immediately
        inputBlocked = true;

        // Visuals
        mascot.sprite = lesson.mascotWrong;
        PlayFeedback(lesson.wrongDialogue, lesson.wrongAudio);
        
        a.SetWrong();
        b.SetWrong();

        // Wait a second, then reset
        TimerManager.Create(1f, () =>
        {
            a.ResetState();
            b.ResetState();
            selectedItem = null;
            inputBlocked = false; // Unlock input
            
            // Return mascot to normal
            mascot.sprite = lesson.mascotNormal; 
        }).Start();
    }

    void SetupUI()
    {
        // Setup Buttons
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        nextButton.gameObject.SetActive(false);
        
        background.sprite = lesson.background;
        dialogueBox.sprite = lesson.dialogueBoxBackground;
        mascot.sprite = lesson.mascotNormal;

        headingText.text = lesson.headingText;

        if (lesson.headingFont != null)
            headingText.font = lesson.headingFont;

        if (lesson.dialogueFont != null)
            dialogueText.font = lesson.dialogueFont;
    }

    void PlayQuestion()
    {
        PlayFeedback(lesson.questionDialogue, lesson.questionAudio);
    }

    void PlayFeedback(string text, AudioClip audio)
    {
        dialogueText.text = text;

        if (audio != null && AudioSources.instance != null)
            AudioSources.instance.PlayAudioClip(audio);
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
            if (LessonManager.Instance != null && LessonManager.Instance.CurrentLesson != null)
            {
                LessonManager.Instance.CurrentLesson.LoadNextItem(-lesson.backwardSkip - 1, TransitionType.None);
            }
        }).Start();
    }

    public MeaningMatchLessonItemSO Lesson => lesson;
}
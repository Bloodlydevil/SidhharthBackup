using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.Timer;
using MyThings.ExtendableClass;
using IndieStudio.EnglishTracingBook.Game;

public class SequentialImageSelectionGameManager : Singleton<SequentialImageSelectionGameManager>
{
    SequentialImageSelectionLessonItemSO lesson;
    [SerializeField] SequentialImageSelectionSpawner spawner;

    [Header("UI References")]
    // [SerializeField] TextMeshProUGUI dialogueText;
    [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] Image mascotImage;
    [SerializeField] Image secondaryCharacterImage;
    // [SerializeField] Image dialogueBoxImage;
    [SerializeField] Image backgroundImage;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    bool isSkipping = false;
    int currentQuestionIndex = 0;
    
    // Sequence Tracking
    int currentExpectedSequence = 1;
    int totalSequenceSteps = 0;

    protected override void Awake()
    {
        _instance = null; 
        base.Awake();
    }

    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as SequentialImageSelectionLessonItemSO;
        if(lesson.BackGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);
        // if(lesson.dialogueBoxBackground == null) dialogueBoxImage.gameObject.SetActive(false);
        SetBackground();
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        
        LoadQuestion(0);
    }

    void LoadQuestion(int index)
    {
        currentQuestionIndex = index;
        var currentQuestion = lesson.questions[currentQuestionIndex];

        nextButton.gameObject.SetActive(false);
        mascotImage.sprite = lesson.mascotQuestion;
        
        SetDialogue(currentQuestion.questionDialogue, currentQuestion.dialogueQuestionAudio);
        if (lesson.headingFont != null) headingText.font = lesson.headingFont;

        // Reset the secondary image to its starting state for this question
        if (secondaryCharacterImage != null)
        {
            secondaryCharacterImage.gameObject.SetActive(lesson.isSecondImageRequired);
            secondaryCharacterImage.sprite = currentQuestion.secondQuestionMascot;
        }

        // Setup Sequence Requirements
        currentExpectedSequence = 1;
        totalSequenceSteps = 0;
        
        for (int i = 0; i < currentQuestion.options.Length; i++)
        {
            if (currentQuestion.options[i].isCorrect)
                totalSequenceSteps++;
        }

        spawner.ShuffleOptions(currentQuestion.options);
    }

    public void OnItemTapped(int tappedIndex, SequentialImageSelectionItem item)
    {
        var currentQuestion = lesson.questions[currentQuestionIndex];
        var optionData = currentQuestion.options[tappedIndex];

        // Play feedback dialogue and audio
        SetDialogue(optionData.ImageDescription, optionData.feedbackAudio);

        // Wrong Answer
        if (!optionData.isCorrect)
        {
            item.ShowWrong();
            return;
        }

        // Correct Answer, but wrong order
        if (optionData.orderIndex != currentExpectedSequence)
        {
            // Gives wrong feedback but re-enables after a few second
            item.ShowWrongTemporary(1.5f); 
            return;
        }

        // Correct Answer in correct order
        item.ShowCorrect();
        currentExpectedSequence++;

        // Update the secondary sprite and its size ONLY when correct
        if (lesson.isSecondImageRequired && secondaryCharacterImage != null)
        {
            if (optionData.secondarySprite != null)
            {
                secondaryCharacterImage.sprite = optionData.secondarySprite;
            }
            // Apply the progressive size change smoothly
           secondaryCharacterImage.rectTransform.sizeDelta = optionData.secondarySpriteSize;
        }

        float waitTime = optionData.feedbackAudio != null ? optionData.feedbackAudio.length : 1.5f;

        // Check if sequence is fully complete
        if (currentExpectedSequence > totalSequenceSteps)
        {
            spawner.DisableAllItems();
            spawner.HideAllItems();
            mascotImage.sprite = lesson.mascotCorrect; // Update mascot

            TimerManager.Create(waitTime, () =>
            {
                TimerManager.Create(1.5f, () =>
                {
                    if (currentQuestionIndex < lesson.questions.Length - 1)
                    {
                        spawner.ClearExistingItems();
                        LoadQuestion(currentQuestionIndex + 1);
                    }
                    else
                    {
                        nextButton.gameObject.SetActive(true);
                        TimerManager.Create(3.0f, () => { Skip(); }).Start();
                    }
                }).Start();
            }).Start();
        }
        else
        {
            // Hide this specific correct item after its audio plays
            TimerManager.Create(waitTime, () =>
            {
                item.gameObject.SetActive(false);
            }).Start();
        }
    }

    void SetBackground()
    {
        backgroundImage.sprite = lesson.background;
        headingText.text = lesson.headingText;
        // dialogueBoxImage.sprite = lesson.dialogueBoxBackground;
        var rt = backgroundImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    void SetDialogue(string text, AudioClip voice)
    {
        // dialogueText.text = text;
        if (voice != null)
        {
            AudioSources.instance.PlayAudioClip(voice);
        }
    }

    public SequentialImageSelectionLessonItemSO Lesson => lesson;

    void Skip()
    {
        if (isSkipping) return;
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
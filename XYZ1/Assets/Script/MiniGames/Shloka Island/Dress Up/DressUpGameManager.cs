using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;
using System.Collections.Generic;

public class DressUpGameManager : Singleton<DressUpGameManager>
{
    DressUpLessonItemSO lesson;

    [Header("UI")]
    [SerializeField] Image background;
    [SerializeField] Image dialogueBox;
    [SerializeField] Image mascot;
    [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] TextMeshProUGUI dialogueText;

    [Header("Character")]
    [SerializeField] GameObject characterPrefab;
    [SerializeField] Transform characterParent;

    [Header("Right Grid")]
    [SerializeField] Transform rightGridParent;
    [SerializeField] GameObject rightGridItemPrefab;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    DressUpCharacterVisual characterVisual;
    bool isSkipping;

    int itemsEquippedCount = 0;
    int totalItemsNeeded = 0;

    protected override void Awake()
    {
        _instance = null;       // force allow recreation on scene reload
        base.Awake();
    }
    
    void Start()
    {
        // Fetch current lesson once and keep it here
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as DressUpLessonItemSO;

        itemsEquippedCount = 0;
        totalItemsNeeded = lesson.dressItems.Length;
        
        // Background music is lesson driven
        if (lesson.backgroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.backgroundAudio);
        if(lesson.isPlatformer) backButton.gameObject.SetActive(false);

        SetupUI();
        SpawnCharacter();
        SpawnRightGridItems();
    }

    // Static UI setup from lesson data
    void SetupUI()
    {
        // Buttons
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        nextButton.gameObject.SetActive(false);

        // UI
        background.sprite = lesson.background;
        dialogueBox.sprite = lesson.dialogueBoxBackground;
        mascot.sprite = lesson.mascotQuestion;

        headingText.text = lesson.headingText;
        PlayFeedback(lesson.instructionText, lesson.instructionAudio);

        if (lesson.dialogueFont != null)
        {
            headingText.font = lesson.headingFont;
            dialogueText.font = lesson.dialogueFont;
        }
    }

    // Character prefab owns its own visuals
    void SpawnCharacter()
    {
        var character = Instantiate(characterPrefab, characterParent);

        characterVisual = character.GetComponent<DressUpCharacterVisual>();
        characterVisual.SetCharacterVisual(lesson.characterSprite);
    }

    // Right grid items are UI only and carry identity
    void SpawnRightGridItems()
    {
        int count = lesson.dressItems.Length;

        List<int> indices = new List<int>(count);
        for (int i = 0; i < count; i++)
            indices.Add(i);

        ShuffleList(indices);

        for (int i = 0; i < count; i++)
        {
            var data = lesson.dressItems[indices[i]];

            var obj = Instantiate(rightGridItemPrefab,rightGridParent);

            DressUpItem item = obj.GetComponent<DressUpItem>();

            // Instantiate and set the right grid item
            item.Init(data.itemType, data.rightGridSprite);
        }
    }


    // UI item reports what was dropped, GameManager resolves lesson data
    public void OnItemDropped( DressUpLessonItemSO.DressItemType type)
    {
        for (int i = 0; i < lesson.dressItems.Length; i++)
        {
            if (lesson.dressItems[i].itemType != type)
                continue;

            characterVisual.Apply(type, lesson.dressItems[i].characterSprite);
            PlayFeedback(lesson.correctText, lesson.correctAudio);

            break;
        }

        // Increment the counter
        itemsEquippedCount++;

        // Skips when all item are dragged in
        if (itemsEquippedCount >= totalItemsNeeded)
        {
            mascot.sprite = lesson.mascotCorrect;

            TimerManager.Create(0.5f, () =>
            {
                nextButton.gameObject.SetActive(true);

                // Automatically skip after a delay
                TimerManager.Create(3.0f, () => { Skip(); }).Start();
            }).Start();
        }
    }

    void ShuffleList(List<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int r = Random.Range(i, list.Count);
            (list[i], list[r]) = (list[r], list[i]);
        }
    }

    void Skip()
    {
        if (isSkipping) return;
        isSkipping = true;

        nextButton.interactable = false;
        if (AudioSources.instance != null)
            AudioSources.instance.VoiceSource.Stop();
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

    public DressUpLessonItemSO Lesson => lesson;

    // Text and voice feedback helper
    void PlayFeedback(string text, AudioClip audio)
    {
        dialogueText.text = text;

        if (audio == null) return;

        AudioSources.instance.PlayAudioClip(audio);
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;

public class ShlokaPronunciationGameManager : Singleton<ShlokaPronunciationGameManager>
{
    ShlokaPronunciationLessonItemSO lesson;

    [Header("UI References")]
    [SerializeField] Image backgroundImage;
    [SerializeField] Image shlokaPanelBackground;

    [SerializeField] Image mascotImage;
    [SerializeField] Image dialogueBoxBackground;
    [SerializeField] TextMeshProUGUI dialogueText;
    [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] Button skipButton;

    [Header("Word Buttons")]
    [SerializeField] GameObject wordButtonPrefab;
    [SerializeField] Transform wordParent; // GridLayoutGroup parent


    int currentIndex = 0;
    bool firstRoundCompleted = false;

    // [Header("Right Side Buttons")]
    // [SerializeField] Button slowButton;
    // [SerializeField] Button normalButton;
    // [SerializeField] Button singingButton;

    // [SerializeField] Image slowIcon;
    // [SerializeField] Image normalIcon;
    // [SerializeField] Image singingIcon;


    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as ShlokaPronunciationLessonItemSO;

        if(lesson.BackGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);
        
        SetBackground();
        SetUI();
        SpawnWordButtons();

        skipButton.onClick.AddListener(Skip);
        skipButton.interactable = false;
        // slowButton.onClick.AddListener(PlaySlow);
        // normalButton.onClick.AddListener(PlayNormal);
        // singingButton.onClick.AddListener(PlaySinging);
    }

    // Plays individual word pronunciation
    public void PlayWord(AudioClip clip)
    {
        if (clip == null) return;

        AudioSources.instance.PlayAudioClip(clip);
    }

    // // Plays slow pronunciation of full shloka
    // public void PlaySlow()
    // {
    //     PlayFullShloka(lesson.slowPronunciation);
    // }

    // // Plays normal pronunciation of full shloka
    // public void PlayNormal()
    // {
    //     PlayFullShloka(lesson.normalPronunciation);
    // }

    // // Plays singing pronunciation of full shloka
    // public void PlaySinging()
    // {
    //     PlayFullShloka(lesson.singingPronunciation);
    // }

    // void PlayFullShloka(AudioClip clip)
    // {
    //     if (clip == null) return;

    //     audioSource.Stop();
    //     audioSource.clip = clip;
    //     audioSource.Play();
    // }

    // Spawns all word buttons once
    void SpawnWordButtons()
    {
        for (int i = 0; i < lesson.words.Length; i++)
        {
            GameObject obj = Instantiate(wordButtonPrefab, wordParent);
            obj.GetComponent<Image>().sprite = lesson.words[i].wordSprite;

            var item = obj.GetComponent<ShlokaPronunciationItem>();
            item.Init(lesson.words[i].wordAudio, i);

            // only first button unlocked initially
            item.SetInteractable(i == 0);
        }
    }

    public bool CanPlay(int index)
    {
        if (firstRoundCompleted) return true;
        return index == currentIndex;
    }

    public void OnWordPlayed(int index)
    {
        if (firstRoundCompleted) return;

        // lock and darken current
        var current = wordParent.GetChild(index).GetComponent<ShlokaPronunciationItem>();
        current.MarkUsed();

        currentIndex++;

        if (currentIndex >= lesson.words.Length)
        {
            firstRoundCompleted = true;
            skipButton.interactable = true;
            // Visual Feedback after everything is played once
            TimerManager.Create(1f, () => SetDialogue(lesson.mascotCorrectDialogue, lesson.correctAudio)).Start();
            mascotImage.sprite = lesson.mascotCorrect;

            // unlock everything
            for (int i = 0; i < wordParent.childCount; i++)
            {
                var item = wordParent.GetChild(i).GetComponent<ShlokaPronunciationItem>();
                item.SetInteractable(true);
                item.ResetColor();
            }
            return;
        }
        // unlock next button
        wordParent.GetChild(currentIndex).GetComponent<ShlokaPronunciationItem>().SetInteractable(true);
    }

    void SetBackground()
    {
        backgroundImage.sprite = lesson.background;

        var rt = backgroundImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    void SetUI()
    {
        shlokaPanelBackground.sprite = lesson.shlokaPanelBackground;
        if(lesson.headingFont != null)
        {
            headingText.font = lesson.headingFont;
            dialogueText.font = lesson.dialogueFont;
        }
        // slowIcon.sprite = lesson.slowButtonIcon;
        // normalIcon.sprite = lesson.normalButtonIcon;
        // singingIcon.sprite = lesson.singingButtonIcon;

        mascotImage.sprite = lesson.mascotQuestion;
        dialogueBoxBackground.sprite = lesson.dialogueBoxBackground;
        SetDialogue(lesson.mascotDialogue, lesson.dialogueQuestionAudio);

        headingText.text = lesson.headingText;
    }

    void SetDialogue(string text, AudioClip voice)
    {
        dialogueText.text = text;

        if (voice != null)
        {
            AudioSources.instance.PlayAudioClip(voice);
        }
    }

    void Skip()
    {
        skipButton.interactable = false;
        if (AudioSources.instance != null)
            AudioSources.instance.VoiceSource.Stop();
        TimerManager.Create(1.5f, () =>
        {
            LessonManager.Instance.CurrentLesson.LoadNextItem();
        }).Start();
    }
}

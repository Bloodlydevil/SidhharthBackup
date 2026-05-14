using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;

public class ShlokaSunPathGameManager : Singleton<ShlokaSunPathGameManager>
{
    ShlokaSunPathLessonItemSO lesson;

    [Header("Prefabs")]
    [SerializeField] GameObject sunPrefab;
     public GameObject sunPathPrefab;

    [Header("UI")]
    [SerializeField] Image background;
    [SerializeField] Image dialogueBox;
    [SerializeField] Image mascot;
    [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] TextMeshProUGUI dialogueText;
    [SerializeField] RectTransform pathParent;

    // [Header("Buttons")]
    // [SerializeField] Button nextButton;
    // [SerializeField] Button backButton;

    RectTransform[] pathPoints;
    int currentBackgroundIndex = -1;
    bool isCompleted;
    GameObject pathInstance;
    GameObject sunInstance;

    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as ShlokaSunPathLessonItemSO;

        if(lesson.BackGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);
        
        // nextButton.onClick.AddListener(Skip);
        // backButton.onClick.AddListener(Back);
        // nextButton.interactable = false;
        SetupUI();
        SetupPathAndSun();
    }

    void SetupUI()
    {
        background.sprite = lesson.startBackground;
        dialogueBox.sprite = lesson.dialogueBoxBackground;
        mascot.sprite = lesson.mascotIdleSprite;

        headingText.text = lesson.headingText;
        dialogueText.text = lesson.startDialogue;

        if (lesson.headingFont != null)
        {
            headingText.font = lesson.headingFont;
            dialogueText.font = lesson.dialogueFont;
        }

        PlayAudio(lesson.questionAudio);
    }

    void SetupPathAndSun()
    {
        pathInstance = Instantiate(sunPathPrefab, pathParent);
        var pathObj = pathInstance;
        var points = pathObj.GetComponentsInChildren<RectTransform>();

        pathPoints = new RectTransform[points.Length - 1];
        int index = 0;

        foreach (var t in points)
        {
            if (t == pathObj.transform)
                continue;

            pathPoints[index++] = t;
        }

        sunInstance = Instantiate(sunPrefab, pathObj.transform);
        var sun = sunInstance;

        var sunRect = sun.GetComponent<RectTransform>();
        var sunImage = sun.GetComponent<Image>();
        var sunDrag = sun.GetComponent<SunDrag>();

        sunImage.sprite = lesson.sunSprite;
        sunRect.anchoredPosition = pathPoints[0].anchoredPosition;

        sunDrag.Init(pathPoints, OnProgressUpdated);
    }

    void OnProgressUpdated(float progress)
    {
        if (isCompleted)
            return;

        UpdateBackground(progress);

        if (progress >= 1f)
            CompleteLesson();
    }

    void UpdateBackground(float progress)
    {
        for (int i = 0; i < lesson.sunPathData.Length; i++)
        {
            if (progress >= lesson.sunPathData[i].backgroundThreshold &&
                i > currentBackgroundIndex)
            {
                currentBackgroundIndex = i;
                background.sprite = lesson.sunPathData[i].background;
            }
        }
    }

    void CompleteLesson()
    {
        isCompleted = true;
        headingText.gameObject.SetActive(false);
        
        if (sunInstance != null)
            Destroy(sunInstance);

        if (pathInstance != null)
            Destroy(pathInstance);

        mascot.sprite = lesson.mascotCompleteSprite;
        dialogueText.text = lesson.completeDialogue;

        PlayAudio(lesson.completeAudio);

        if (AudioSources.instance != null)
            AudioSources.instance.VoiceSource.Stop();

        TimerManager.Create(2f, () =>
        {
            LessonManager.Instance.CurrentLesson.LoadNextItem();
        }).Start();
    }

    void PlayAudio(AudioClip clip)
    {
        if (clip == null)
            return;

        AudioSources.instance.PlayAudioClip(clip);
    }

    // void Skip()
    // {
    //     nextButton.interactable = false;
    //     TimerManager.Create(1.5f, () =>
    //         {
    //             LessonManager.Instance.CurrentLesson.LoadNextItem();
    //         }).Start();
    // }

    // void Back()
    // {
    //     backButton.interactable = false;
    //     TimerManager.Create(1.5f, () =>
    //         {
    //             LessonManager.Instance.CurrentLesson.LoadPreviousItem(1);
    //         }).Start();
    // }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.Timer;
using MyThings.ExtendableClass;
using System.Collections.Generic;
using IndieStudio.EnglishTracingBook.Game;

public class ImageSelectionNewGameManager : Singleton<ImageSelectionNewGameManager>
{
    ImageSelectionNewLessonItemSO lesson;

    [SerializeField] ImageSelectionNewSpawner spawner;

    [Header("UI")]
    [SerializeField] Image backgroundImage;
    [SerializeField] TextMeshProUGUI titleText;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    bool isSkipping;
    bool isLocked;

    HashSet<int> remainingCorrectIndices;

    protected override void Awake()
    {
        _instance = null;
        base.Awake();
    }

    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as ImageSelectionNewLessonItemSO;

        if (lesson.BackGroundAudio != null)
            AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);
        
        if(lesson.isPlatformer) backButton.gameObject.SetActive(false);


        backgroundImage.sprite = lesson.normalBackground;
        titleText.text = lesson.titleText;

        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        nextButton.gameObject.SetActive(false);

        remainingCorrectIndices = new HashSet<int>();

        for (int i = 0; i < lesson.options.Length; i++)
        {
            if (lesson.options[i].isCorrect)
                remainingCorrectIndices.Add(i);
        }

        spawner.SpawnOptions(lesson.options);
    }

    public void OnItemTapped(int index, ImageSelectionNewItem item)
    {
        if (isLocked) return;

        var option = lesson.options[index];

        if (!option.isCorrect || !remainingCorrectIndices.Contains(index))
        {
            item.ShowWrong();
            item.DisableItem();
            ShowFeedback(option.feedbackBackground, option.feedbackAudio, false);
            return;
        }

        remainingCorrectIndices.Remove(index);
        item.ShowCorrect();

        bool isFinal = remainingCorrectIndices.Count == 0;

        ShowFeedback(option.feedbackBackground, option.feedbackAudio, isFinal);
    }

    void ShowFeedback(Sprite bg, AudioClip clip, bool isFinal)
    {
        isLocked = true;

        if (clip != null)
            AudioSources.instance.PlayAudioClip(clip);

        if (bg != null)
            backgroundImage.sprite = bg;

        float delay = clip != null ? clip.length : 1.2f;

        TimerManager.Create(delay, () =>
        {
            if (isFinal)
            {
                nextButton.gameObject.SetActive(true);
                Skip();
            }
            else
            {
                backgroundImage.sprite = lesson.normalBackground;
                isLocked = false;
            }
        }).Start();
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
}

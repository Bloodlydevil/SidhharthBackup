using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;

public class FromLandToWaterGameManager : Singleton<FromLandToWaterGameManager>
{
    FromLandToWaterLessonItemSO lesson;
    [SerializeField] FromLandToWaterSpawner spawner;
    [Header("UI")]
    [SerializeField] Image background;
    [SerializeField] Image dialogueBox;
    [SerializeField] Image mascot;
    [SerializeField] Image characterDisplay;
    [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] TextMeshProUGUI dialogueText;

    // [Header("Buttons")]
    // [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as FromLandToWaterLessonItemSO;
        if(lesson.BackGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);
        disableBackButton();
        SetupUI();
    }

    public void OnPathClicked(FromLandToWaterLessonItemSO.PathData data)
    {
        PlayFeedback(data.feedbackDialogue, data.feedbackAudio);

        if (data.isCorrect)
            HandleCorrect(data);
        else
            HandleWrong();
    }

    void HandleCorrect(FromLandToWaterLessonItemSO.PathData data)
    {
        mascot.sprite = lesson.mascotCorrect;
        spawner.DisableAllArrows();
        // Change background and character appearance
        if (lesson.correctBackground != null)
        {
            background.sprite = lesson.correctBackground;
        }
        if(lesson.correctCharacterSprite) characterDisplay.sprite = lesson.correctCharacterSprite;

        if (lesson.correctAudio != null)
            AudioSources.instance.PlaySFXClip(lesson.correctAudio, false);


        TimerManager.Create(lesson.correctAudio.length + 1.5f, () =>
        {
            LessonManager.Instance.CurrentLesson.LoadNextItem();
        }).Start();
    }

    void HandleWrong()
    {
        mascot.sprite = lesson.mascotWrong;

        if (lesson.wrongAudio != null)
            AudioSources.instance.PlaySFXClip(lesson.wrongAudio, false);


        // Reset mascot to normal after delay so player can try again
        TimerManager.Create(1f, () =>
        {
            mascot.sprite = lesson.mascotNormal;
        }).Start();
    }

    void PlayFeedback(string text, AudioClip audio)
    {
        dialogueText.text = text;

        if (audio == null) return;

        AudioSources.instance.PlayAudioClip(audio);
    }


    public FromLandToWaterLessonItemSO Lesson => lesson;

    void SetupUI()
    {
        backButton.onClick.AddListener(Back);
        if(!lesson.isCharacterRequired) characterDisplay.gameObject.SetActive(false);

        background.sprite = lesson.background;
        dialogueBox.sprite = lesson.dialogueBoxBackground;
        mascot.sprite = lesson.mascotNormal;
        if(lesson.initialCharacterSprite != null) characterDisplay.sprite = lesson.initialCharacterSprite;

        headingText.text = lesson.headingText;
        PlayFeedback(lesson.dialogueText, lesson.questionAudio);
        
        if (lesson.dialogueFont != null)
        {
            headingText.font = lesson.headingFont;
            dialogueText.font = lesson.dialogueFont;
        }
    }
    void disableBackButton()
    {
        if(lesson.isPlatformer) backButton.gameObject.SetActive(false);
    }

    void Back()
    {
        backButton.interactable = false;
        if (AudioSources.instance != null)
            AudioSources.instance.VoiceSource.Stop();
        TimerManager.Create(1.5f, () =>
            {
                LessonManager.Instance.CurrentLesson.LoadNextItem(-2,TransitionType.None);
            }).Start();
    }
}
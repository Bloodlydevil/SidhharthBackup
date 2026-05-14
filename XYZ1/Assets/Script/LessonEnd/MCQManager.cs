using MyThings.Timer;
using MyThings.Vibration;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using IndieStudio.EnglishTracingBook.Game;

public class MCQManager : MonoBehaviour
{
    private const float _CorrectExta = 3f;

    [SerializeField] private TextTyper m_Question;
    [SerializeField] private GameObject m_OptionPreFab;
    [SerializeField] private RectTransform m_OptionHolder;
    [SerializeField] private LessonEndMascot m_Mascot_Tick;
    [SerializeField] private LessonEndMascot m_Mascot_Question;
    [SerializeField] private LessonEndMascot m_Mascot_TryAgain;
    [SerializeField] private Camera m_MainCamera;
    [SerializeField] private FeedBackSO m_Feedback;
    [SerializeField] private MascotFaceHandler m_MascotFaceHandler;

    private ITimer m_Mascot_Timer;
    private ITimer m_OptionWrongResetTimer;

    private LessonQuizOption m_OptionSelected;
    private List< LessonQuizOption> m_Options=new List<LessonQuizOption>();
    private MCQOption m_CorrectOption;

    private bool m_Wait;

    private ThemeSetter m_ThemeSetter;

    private QuizzProgressTrack m_ProgressTrack;

    private MCQSO m_McqItem;

    private MCQLessonItemSO m_LessonItem;

    private void Start()
    {
        m_Mascot_Question.PlayStartAnimation();

        m_LessonItem= (MCQLessonItemSO)LessonManager.Instance.CurrentLesson.CurrenItem;

        m_McqItem = m_LessonItem.CurrentMCQ;

        // Step 1: Sequential question selection
        m_CorrectOption = m_McqItem.CorrectOption;
        var question = m_McqItem.RandomQuestion;
        m_Question.TypeText(question.Text);


        m_ProgressTrack=new QuizzProgressTrack(m_LessonItem.GetCombindCharactesID());

        m_ProgressTrack.StartLetter(m_McqItem.NameID);


        AudioSources.instance.PlayAudioClip(question.Audio);

        // Step 2: Prepare all characters and remove the correct one
        var allCharacters = new List<MCQOption>(m_McqItem.Options);
        allCharacters.RemoveAt(m_McqItem.CorrectOptionIndex); // Remove correct answer from list

        // Step 3: Shuffle and pick 3 incorrect ones
        for (int i = 0; i < allCharacters.Count; i++)
        {
            var temp = allCharacters[i];
            int randomIndex = Random.Range(i, allCharacters.Count);
            allCharacters[i] = allCharacters[randomIndex];
            allCharacters[randomIndex] = temp;
        }

        var selectedOptions = new List<MCQOption>();
        selectedOptions.Add(m_CorrectOption); // ensure correct is included
        selectedOptions.AddRange(allCharacters.Take(3)); // add 3 random wrong

        // Step 4: Shuffle final 4 options
        for (int i = 0; i < selectedOptions.Count; i++)
        {
            var temp = selectedOptions[i];
            int randomIndex = Random.Range(i, selectedOptions.Count);
            selectedOptions[i] = selectedOptions[randomIndex];
            selectedOptions[randomIndex] = temp;
        }

        // Step 5: Instantiate only these 4
        foreach (var character in selectedOptions)
        {
            var capturedCharacter = character;
            var option = Instantiate(m_OptionPreFab, m_OptionHolder);
            var optionComponent = option.GetComponent<LessonQuizOption>();
            m_Options.Add(optionComponent);
            optionComponent.SetText(capturedCharacter.optionText);
            optionComponent.SpriteImage.sprite = capturedCharacter.optionImage;
            optionComponent.OptionButton.onClick.AddListener(() =>
                CheckAnswer(capturedCharacter == m_CorrectOption, optionComponent));
        }

        // Setup timers
        m_Mascot_Timer = TimerManager.Create(0, MascotQuestionMarkShow);
        m_OptionWrongResetTimer = TimerManager.Create(0, ResetOption);

        // Setup theme
        var theme = Instantiate(m_LessonItem.ThemePreFab, Vector3.zero, Quaternion.identity, transform);
        theme.transform.SetParent(null);
        theme.GetComponent<Canvas>().worldCamera = m_MainCamera;
        m_ThemeSetter = theme.GetComponent<ThemeSetter>();
        m_ThemeSetter.SetforQuiz();
        for (int i = 0; i < theme.transform.childCount; i++)
        {
            theme.transform.GetChild(i).localScale = Vector3.one;
        }
    }

    private void ResetOption()
    {
        m_OptionSelected.SetNormal();
    }

    private void MascotQuestionMarkShow()
    {
        m_Mascot_TryAgain.PlayEndAnimation();
        m_Mascot_Question.PlayStartAnimation();
        m_Mascot_Tick.PlayEndAnimation();
    }

    private float SelectionResponse(bool correct)
    {
        if (correct)
        {
            m_Mascot_Question.PlayEndAnimation();
            m_Mascot_Tick.PlayStartAnimation();
            m_Mascot_TryAgain.PlayEndAnimation();
            m_Mascot_Timer.Stop();
            m_OptionWrongResetTimer.Stop();
            m_OptionSelected.SetCorrect();
            m_MascotFaceHandler.QuizCorrect();

            m_ProgressTrack.Finish();

            //Authentication.SendDataToServer();

            var FeedBack = m_Feedback.GetRandomPositive();

            AudioSources.instance.PlayAudioClip(FeedBack);

            // After FeedBack Is Said
            TimerManager.Create(FeedBack.length, () =>
            {
                m_Mascot_Tick.PlayEndAnimation();

                AudioSources.instance.PlayAudioClip(m_CorrectOption.AudioClip);

                // Reset All Options
                TimerManager.Create(m_CorrectOption.AudioClip.length + _CorrectExta - 1, () =>
                {
                    foreach (var option in m_Options)
                    {
                        option.End();
                    }
                    m_Question.UnwriteText();
                }).Start();

                // After Everything Move To Next Question Or New Item
                TimerManager.Create(m_CorrectOption.AudioClip.length + _CorrectExta, () =>
                {
                    MCQLessonItemSO.CurrentMCQIndex++;

                    if (MCQLessonItemSO.CurrentMCQIndex < m_LessonItem.MCQData.Length)
                    {
                        // Load same scene for next question
                        SceneHandler.Instance.LoadLevel((int)SceneType.LessonQuiz, TransitionType.None);
                    }
                    else
                    {
                        // All questions done — reset and go to next Item
                        MCQLessonItemSO.CurrentMCQIndex = 0;
                        LessonManager.Instance.CurrentLesson.LoadNextItem();

                    }
                }, false, true).Start();

            }).Start();



            return m_CorrectOption.AudioClip.length + _CorrectExta + FeedBack.length;
        }
        else
        {
            m_Mascot_Question.PlayEndAnimation();
            m_Mascot_Tick.PlayEndAnimation();
            m_Mascot_TryAgain.PlayStartAnimation();
            m_MascotFaceHandler.QuizFailed();

            m_OptionSelected.SetWrong();
            var NegativeFeedback = m_Feedback.GetRandomNegative();
            m_Mascot_Timer.MaxTime= NegativeFeedback.length;
            m_OptionWrongResetTimer.MaxTime = NegativeFeedback.length;
            AudioSources.instance.PlayAudioClip(NegativeFeedback);
            m_Mascot_Timer.Start();
            m_OptionWrongResetTimer.Start();
            return NegativeFeedback.length;
        }
    }

    public void CheckAnswer(bool correct, LessonQuizOption option)
    {
        // Block Spam
        if (m_Wait)
            return;

        m_ProgressTrack.FinishLetter(correct);

        Vibrator.Instance.Vibrate(50);
        m_OptionSelected = option;
        var time=SelectionResponse(correct);
        m_Wait = true;

        // Unblock after some Time
        TimerManager.Create(time, () =>
        {
            m_Wait = false;
        }).Start();
    }
    private void OnApplicationQuit()
    {
        m_ProgressTrack.AbandonEverything();
    }
}

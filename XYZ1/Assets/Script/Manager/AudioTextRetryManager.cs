using IndieStudio.EnglishTracingBook.Game;
using MyThings.Timer;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AudioTextRetryManager : MonoBehaviour
{
    [SerializeField] private Animation m_Animation;
    [SerializeField] private AnimationClip m_RetryAnimation;
    [SerializeField] private AnimationClip m_StartAnimation;
    [SerializeField] private Button m_NextButton;
    [SerializeField] private Button m_RetryButton;
    [SerializeField] private Button m_PreviousButton;
    [SerializeField] private Image m_Background;
    [SerializeField] private Image m_Mascot;
    [SerializeField] private TextMeshProUGUI m_DisplayText;
    [SerializeField] private TextMeshProUGUI m_SpeechText;

    private TextAudioRetryLessonItemSO m_TextAudioRetryLessonItemSO;

    private void Start()
    {
        m_Animation.clip = m_StartAnimation;
        m_Animation.Play();
        

        m_TextAudioRetryLessonItemSO = (TextAudioRetryLessonItemSO)LessonManager.Instance.CurrentLesson.CurrenItem;
        SetUI();

        m_NextButton.onClick.AddListener(NextItem);
        m_RetryButton.onClick.AddListener(() =>
        {
            m_Animation.clip = m_RetryAnimation;
            m_Animation.Play();
            TimerManager.Create(m_RetryAnimation.length, () =>
            {
                RestartItem();
            }).Start();
        });


        if(m_TextAudioRetryLessonItemSO.isPlatformer) m_PreviousButton.gameObject.SetActive(false);
        m_PreviousButton.onClick.AddListener(PreviousLesson);

        TimerManager.Create(0.5f, SetUp).Start();
    }
    private void SetUp()
    {
        AudioSources.instance.PlayAudioClip(m_TextAudioRetryLessonItemSO.SpeechClip);
        AudioSources.instance.PlayBackgroundMusic(m_TextAudioRetryLessonItemSO.BackGroundAudio);
    }
    private void NextItem()
    {
        LessonManager.Instance.CurrentLesson.LoadNextItem();
        LevelSessionMemory.Clear();
        m_NextButton.interactable = false;
    }
    private void RestartItem()
    {
        LessonManager.Instance.CurrentLesson.ResetLesson();
        LessonManager.Instance.CurrentLesson.LoadLesson();
        LevelSessionMemory.Clear();
        m_RetryButton.interactable = false;
    }
    private void PreviousLesson()
    {

        LessonManager.Instance.CurrentLesson.LoadNextItem(-m_TextAudioRetryLessonItemSO.backwardSkip - 1,TransitionType.None);
        m_PreviousButton.interactable = false;
    }

    private void SetUI()
    {
        // Sets the display font style
        if(m_TextAudioRetryLessonItemSO.displayFont != null) m_DisplayText.font = m_TextAudioRetryLessonItemSO.displayFont;
        
        // Sets the background sprite
        m_Background.sprite = m_TextAudioRetryLessonItemSO.Background;
        
        // Sets the mascot sprite
        m_Mascot.sprite = m_TextAudioRetryLessonItemSO.Sprite;
        
        // Sets the position of the mascot
        if(m_TextAudioRetryLessonItemSO.mascotPos != Vector2.zero) m_Mascot.rectTransform.anchoredPosition = m_TextAudioRetryLessonItemSO.mascotPos;
        
        // Sets the Heading Text
        m_DisplayText.text = m_TextAudioRetryLessonItemSO.DisplayName;
        
        // Sets the dialogue of the mascot
        m_SpeechText.text = m_TextAudioRetryLessonItemSO.TellText;
    }
}

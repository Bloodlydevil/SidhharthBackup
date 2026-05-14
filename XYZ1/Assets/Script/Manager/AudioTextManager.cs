using IndieStudio.EnglishTracingBook.Game;
using MyThings.Timer;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AudioTextManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI m_TextBubble;
    [SerializeField] private Image m_Image;
    [SerializeField] private TextMeshProUGUI m_DisplayName;
    [SerializeField] private Animation m_Animation;
    [SerializeField] private Image m_BackGround;
    [SerializeField] private Button m_previousButton;
    // [SerializeField] private Slider m_Slider;

    private TextAudioLessonItemSO m_TALessonItem;

    private const float _ExtraTime = 1;


    private void Start()
    {
        m_TALessonItem = (TextAudioLessonItemSO)LessonManager.Instance.CurrentLesson.CurrenItem;
        
        m_previousButton.onClick.AddListener(Back);
        m_previousButton.gameObject.SetActive(false);

        if (m_TALessonItem.isUsingBackButton)
        {
            m_previousButton.gameObject.SetActive(true);
            // m_Slider.gameObject.SetActive(false);
        }    
        
        SetUI();
        TimerManager.Create(1, () =>
        {
            AudioSources.instance.PlayAudioClip(m_TALessonItem.AudioClip);
            AudioSources.instance.PlayBackgroundMusic(m_TALessonItem.BackGroundAudio);
            TimerManager.Create(m_TALessonItem.AudioClip.length + _ExtraTime, WrapUp).Start();
        }).Start();
    }
    private void WrapUp()
    {
        if (this == null) return;
        if (m_Animation == null) return;

        TimerManager.Create(_ExtraTime, Finished).Start();
        m_Animation.Play();
    }
    private void Finished()
    {
        if (this == null) return;

        LessonManager.Instance.CurrentLesson.LoadNextItem();
    }

    private void SetUI()
    {
        m_TextBubble.text = m_TALessonItem.TextContent;
        m_Image.sprite = m_TALessonItem.Sprite;
        //m_Image.SetNativeSize();
        if(m_TALessonItem.displayFont != null) m_DisplayName.font = m_TALessonItem.displayFont;
        m_DisplayName.text = m_TALessonItem.DisplayName;

        m_BackGround.sprite = m_TALessonItem.Background;
    }

    void Back()
    {
        m_previousButton.interactable = false;
        TimerManager.Create(1.5f, () =>
            {
                LessonManager.Instance.CurrentLesson.LoadNextItem(-m_TALessonItem.backwardSkip-1,TransitionType.None);
            }).Start();
    }
}

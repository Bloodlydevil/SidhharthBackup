using IndieStudio.EnglishTracingBook.Game;
using MyThings.Timer;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AudioTextCelebrationManager : MonoBehaviour
{
    [SerializeField] private Image m_Background;
    [SerializeField] private Image m_Mascot;
    [SerializeField] private TextMeshProUGUI m_DisplayText;
    [SerializeField] RectTransform m_MascotRect;
    [SerializeField] private ParticleSystem m_CelebrationParticles;
    [SerializeField] private Button m_NextButton;
    [SerializeField] private Button m_PreviousButton;

    TextAudioCelebrationLessonItemSO item;

    private void Start()
    {
        item = (TextAudioCelebrationLessonItemSO)LessonManager.Instance.CurrentLesson.CurrenItem;
        m_Background.sprite = item.Background;
        m_Mascot.sprite = item.Sprite;
        
        ApplyAnchoredPosition(item.mascotAnchoredPosition);
        ApplySize(item.mascotSize);
        PlayBackgroundAudio(item.BackGroundAudio);
        ApplyFont(item.displayFont);
        
        m_DisplayText.text = item.DisplayName;
        m_NextButton.gameObject.SetActive(false);
        m_PreviousButton.gameObject.SetActive(false);
        m_CelebrationParticles.Play();

        TimerManager.Create(item.CelebrationDuration, ShowNextButton).Start();
        TimerManager.Create(item.CelebrationDuration, ShowPreviousButton).Start();
    }

    void ShowNextButton()
    {
        m_NextButton.gameObject.SetActive(true);
        m_NextButton.onClick.AddListener(GoNext);
    }
    void ShowPreviousButton()
    {
        if(!item.isPlatformer) m_PreviousButton.gameObject.SetActive(true);
        m_PreviousButton.onClick.AddListener(Back);
    }

    void GoNext()
    {
        AudioSources.instance.StopLoopingSFX();
        LessonManager.Instance.CurrentLesson.LoadNextItem();
    }

    void ApplyAnchoredPosition(Vector2 pos)
    {
        if (pos != Vector2.zero)
            m_MascotRect.anchoredPosition = pos;
    }

    void ApplySize(Vector2 size)
    {
        if (size != Vector2.zero)
            m_MascotRect.sizeDelta = size;
    }

    void PlayBackgroundAudio(AudioClip clip)
    {
        if (clip == null || AudioSources.instance == null)
            return;

        AudioSources.instance.PlayLoopingSFX(clip);
    }

    void ApplyFont(TMP_FontAsset font)
    {
        if (font != null)
            m_DisplayText.font = font;
    }

    void Back()
    {
        m_PreviousButton.interactable = false;
        TimerManager.Create(1.5f, () =>
            {
                LessonManager.Instance.CurrentLesson.LoadNextItem(-item.backwardSkip - 1,TransitionType.None);
            }).Start();
    }
}

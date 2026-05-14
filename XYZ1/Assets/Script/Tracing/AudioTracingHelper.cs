using IndieStudio.EnglishTracingBook.Game;
using MyThings.Timer;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AudioTracingHelper : MonoBehaviour, ITracingHelper
{

    [SerializeField] private Image m_Background;
    [SerializeField] private Image m_Mascot;
    [SerializeField] private TextMeshProUGUI m_TopText;
    [SerializeField] private Animation m_Animation;

    [HideInInspector] public TextAudioTracingLessonItemSO TracingItem;

    private IEnumerator WaitThenHide()
    {
        yield return new WaitForSeconds(5f);



        m_TopText.gameObject.SetActive(false);
    }

    public void Init()
    {

        TracingItem = (TextAudioTracingLessonItemSO)LessonManager.Instance.CurrentLesson.CurrenItem;

        m_Background.sprite = TracingItem.Background;

        m_TopText.text = TracingItem.DisplayText;

        m_Mascot.sprite = TracingItem.Mascot;

        AudioSources.instance.PlayBackgroundMusic(TracingItem.BackGroundAudio);

        StartCoroutine(WaitThenHide());

        //m_Mascot.SetNativeSize();
    }
    public void FailedTracing()
    {
    }
    public void TracingFinished()
    {
        TimerManager.Create(1, () =>
        {
            m_Animation.Play();
            TimerManager.Create(1, () =>
            {
                if (MyThings.Persistance.PersisteneceDataManager.Instance.Data.TryGetValue(typeof(AudioTracingHelper), out var data))
                {
                    int val = (int)data;
                    val--;
                    MyThings.Persistance.PersisteneceDataManager.Instance.Data[typeof(AudioTracingHelper)] = val;
                    if (val == 0)
                    {
                        MyThings.Persistance.PersisteneceDataManager.Instance.Data.Remove(typeof(AudioTracingHelper));
                        LessonManager.Instance.CurrentLesson.LoadNextItem();
                    }
                    else
                    {
                        LessonManager.Instance.CurrentLesson.LoadNextItem(-1, TransitionType.None);
                    }
                }
                else
                {
                    if (TracingItem.TotalCount == 1)
                    {
                        LessonManager.Instance.CurrentLesson.LoadNextItem();
                    }
                    else
                    {
                        MyThings.Persistance.PersisteneceDataManager.Instance.Data[typeof(AudioTracingHelper)] = TracingItem.TotalCount - 1;
                        LessonManager.Instance.CurrentLesson.LoadNextItem(-1,TransitionType.None);
                    }
                }

            }
            ).Start();

        }).Start();

    }
    public Gradient GetGradiant() => TracingItem.Color;
    public TracingState GetTracingState() => TracingItem.tracingState;
    public CharacterSO GetCharacter() => TracingItem.Character;
    public void Application_Quit()
    {
    }

    public float albumShapeScaleFactor() => TracingItem.albumShapeScaleFactor;

    public float AlbumShapeLineWidth() => TracingItem.AlbumShapeLineWidth;

    public float GameShapeLineWidth() => TracingItem.GameShapeLineWidth;

    public float AlbumCompoundShapeLineWidth() => TracingItem.AlbumCompoundShapeLineWidth;

    public float GameCompoundShapeLineWidth() => TracingItem.GameCompoundShapeLineWidth;
}
//int offset = -1;
//if (MyThings.Persistance.PersisteneceDataManager.Instance.Data.TryGetValue(typeof(AudioTracingHelper), out var data))
//{
//    int val = (int)data;
//    val--;
//    MyThings.Persistance.PersisteneceDataManager.Instance.Data[typeof(AudioTracingHelper)] = val;
//    if (val == 0)
//    {
//        MyThings.Persistance.PersisteneceDataManager.Instance.Data.Remove(typeof(AudioTracingHelper));
//        offset++;
//    }
//}
//else if (TracingItem.TotalCount != 1)
//{
//    MyThings.Persistance.PersisteneceDataManager.Instance.Data[typeof(AudioTracingHelper)] = TracingItem.TotalCount - 1;
//}
//if (offset != 0)
//    LessonManager.Instance.CurrentLesson.LoadNextItem(offset, TransitionType.None);
//else
//    LessonManager.Instance.CurrentLesson.LoadNextItem();
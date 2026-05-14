using MyThings.Timer;
using UnityEngine;



public class NormalTracingHelper : MonoBehaviour, ITracingHelper
{

    [SerializeField] private Animation m_ShapeAnimation;
    [SerializeField] private AnimationClip m_ShapeStartAnimation;
    [SerializeField] private AnimationClip m_ShapeEndAnimation;
    [SerializeField] private Camera m_MainCamera;

    public TracingProgressTrack TracingProgressTrack;

    [HideInInspector] public TracingLessonItemSO TracingItem;

    private ThemeSetter m_themeSetter;

    public void Init()
    {

        TracingItem = (TracingLessonItemSO)LessonManager.Instance.CurrentLesson.CurrenItem;

        var theme = Instantiate(TracingItem.ThemePreFab, Vector3.zero, Quaternion.identity, transform);
        theme.transform.SetParent(null);
        m_themeSetter = theme.GetComponent<ThemeSetter>();
        m_themeSetter.PlayBackground();
        theme.GetComponent<Canvas>().worldCamera = m_MainCamera;
        for (int i = 0; i < theme.transform.childCount; i++)
        {
            theme.transform.GetChild(i).localScale = Vector3.one;
        }


        TracingProgressTrack = new TracingProgressTrack(TracingItem.Character.NameID);


        TracingProgressTrack.StartTimer();



        m_ShapeAnimation.clip = m_ShapeStartAnimation;
        m_ShapeAnimation.Play();

    }
    public void FailedTracing()
    {
        m_themeSetter.MascotFaceHandler.GuidedTracingFailed();
    }
    public void TracingFinished()
    {
        if (SceneHandler.IsSceneChanging) return;

        m_ShapeAnimation.clip = m_ShapeEndAnimation;
        m_ShapeAnimation.Play();

        if (SceneHandler.IsSceneChanging) return;

        TracingProgressTrack.FinishTimer(TracingItem.tracingState);

        TimerManager.Create(1f, () =>
        {
            if (SceneHandler.IsSceneChanging) return;

            m_themeSetter.TracingStart(TracingItem.tracingState == TracingState.Learning);

            float time = 5f;
            if (TracingItem.AudioClip != null)
                time += TracingItem.AudioClip.length;

            TimerManager.Create(time, () =>
            {
                if (SceneHandler.IsSceneChanging) return;

                m_themeSetter.TracingEnd(TracingItem.tracingState == TracingState.Learning);

                TimerManager.Create(1f, () =>
                {
                    if (SceneHandler.IsSceneChanging) return;

                    LessonManager.Instance.CurrentLesson.LoadNextItem();

                }).Start();

            }).Start();

        }).Start();

        if (!SceneHandler.IsSceneChanging)
            TracingProgressTrack.Finish();
        //Authentication.SendDataToServer();
    }
    public Gradient GetGradiant() => TracingItem.Color;
    public TracingState GetTracingState() => TracingItem.tracingState;
    public CharacterSO GetCharacter() => TracingItem.Character;
    public void Application_Quit()
    {
        TracingProgressTrack.AbandonEverything(TracingItem.tracingState);
    }

    public float albumShapeScaleFactor() => TracingItem.albumShapeScaleFactor;

    public float AlbumShapeLineWidth()=> TracingItem.AlbumShapeLineWidth;

    public float GameShapeLineWidth()=> TracingItem.GameShapeLineWidth;

    public float AlbumCompoundShapeLineWidth()=> TracingItem.AlbumCompoundShapeLineWidth;

    public float GameCompoundShapeLineWidth()=> TracingItem.GameCompoundShapeLineWidth;
}

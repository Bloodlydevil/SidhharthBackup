using MyThings.Hardware;
using MyThings.Job_System;
using System;
using UnityEngine;

public class CalmButterflyManager : MonoBehaviour
{
    [SerializeField] private GameObject m_butterflyPrefab;
    [SerializeField] private float m_TotalButterFlyStayTime = 20f;
    [SerializeField] private float m_MaxDisturbanceTime = 5f;

    private MobileMotionDetector motionDetector=new MobileMotionDetector();

    private float m_lastDistrubanceTime = -1f;


    public event Action<MobileMotionDetector.Strength> OnLeftTilt;
    public event Action<MobileMotionDetector.Strength> OnRightTilt;
    public event Action<MobileMotionDetector.Strength> OnFlatFacingUp;
    public event Action<MobileMotionDetector.Strength> OnFlatFacingDown;
    public event Action<MobileMotionDetector.Strength> OnVerticleFacingUser;
    public event Action<MobileMotionDetector.Strength> OnVerticleFacingAway;

    void Start()
    {
        m_butterflyPrefab.SetActive(true);
        Completion comp = new Completion(m_TotalButterFlyStayTime, OnUpdate);
        comp.SetOnEnd(OnNormalEnd);
        motionDetector.Start();
        comp.Start();
    }
    private void OnUpdate(float progress)
    {
        motionDetector.Update();
        MobileMotionDetector.Strength Left= motionDetector.LeftTilt();
        MobileMotionDetector.Strength Right= motionDetector.RightTilt();
        MobileMotionDetector.Strength Up= motionDetector.FlatFacingUp();
        MobileMotionDetector.Strength Down= motionDetector.FlatFacingDown();
        MobileMotionDetector.Strength Forward = motionDetector.VerticleFacingUser();
        MobileMotionDetector.Strength Backward = motionDetector.VerticleFacingAway();

        OnLeftTilt?.Invoke(Left);
        OnRightTilt?.Invoke(Right);
        OnFlatFacingUp?.Invoke(Up);
        OnFlatFacingDown?.Invoke(Down);
        OnVerticleFacingUser?.Invoke(Forward);
        OnVerticleFacingAway?.Invoke(Backward);



        if (Left == MobileMotionDetector.Strength.Extreme ||
           Right == MobileMotionDetector.Strength.Extreme ||
           Up == MobileMotionDetector.Strength.Extreme ||
           Down == MobileMotionDetector.Strength.Extreme ||
           Backward == MobileMotionDetector.Strength.Extreme)
        {
            Debug.Log("Butterfly is disturbed, ending calm early.");
            OnEarlyEnd();
            return;
        }
        if(Forward== MobileMotionDetector.Strength.Extreme||Forward==MobileMotionDetector.Strength.Strong)
        {
            if(Left != MobileMotionDetector.Strength.None ||
               Right != MobileMotionDetector.Strength.None ||
               Up != MobileMotionDetector.Strength.None ||
               Backward != MobileMotionDetector.Strength.None ||
               Down != MobileMotionDetector.Strength.None)
            {
                if(m_lastDistrubanceTime < 0)
                {
                    m_lastDistrubanceTime = Time.time;
                }
                else if ((progress - m_lastDistrubanceTime)*m_TotalButterFlyStayTime > m_MaxDisturbanceTime)
                {
                    Debug.Log("Butterfly is disturbed, ending calm early.");
                    OnEarlyEnd();
                    return;
                }
            }
            else
            {
                m_lastDistrubanceTime = -1;
            }
        }
    }
    private void OnNormalEnd()
    {
        m_butterflyPrefab.SetActive(false);
        Debug.Log("Butterfly calm completed.");
    }
    private void OnEarlyEnd()
    {
        m_butterflyPrefab.SetActive(false);
        Debug.Log("Butterfly calm ended early.");
    }
}

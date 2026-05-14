using UnityEngine;
using UnityEngine.UI;

public class TempButterflyVisual : MonoBehaviour
{
    [SerializeField] private CalmButterflyManager m_butterflyManager;
    [SerializeField] private Image m_Left;
    [SerializeField] private Image m_Right;
    [SerializeField] private Image m_Up;
    [SerializeField] private Image m_Down;
    [SerializeField] private Image m_Backward;
    private void Start()
    {
        m_butterflyManager.OnLeftTilt += HandleLeftTilt;
        m_butterflyManager.OnRightTilt += HandleRightTilt;
        m_butterflyManager.OnFlatFacingDown += ButterflyManager_OnFlatFacingDown;
        m_butterflyManager.OnFlatFacingUp += ButterflyManager_OnFlatFacingUp;
        m_butterflyManager.OnVerticleFacingAway += ButterflyManager_OnVerticleFacingAway;
    }
    private Color GetColor(MyThings.Hardware.MobileMotionDetector.Strength strength)
    {
        return strength switch
        {
            MyThings.Hardware.MobileMotionDetector.Strength.None => new (0,0,0,1),
            MyThings.Hardware.MobileMotionDetector.Strength.Weak => new(0.334f, 0, 0, 1),
            MyThings.Hardware.MobileMotionDetector.Strength.Strong => new(0.667f, 0, 0, 1),
            MyThings.Hardware.MobileMotionDetector.Strength.Extreme => new(1, 0, 0, 1),
            _ => new(0, 0, 0, 1),
        };
    }
    private void ButterflyManager_OnVerticleFacingAway(MyThings.Hardware.MobileMotionDetector.Strength obj)
    {
        m_Backward.color=GetColor(obj);
    }

    private void ButterflyManager_OnFlatFacingDown(MyThings.Hardware.MobileMotionDetector.Strength obj)
    {
        m_Down.color = GetColor(obj);
    }
    private void ButterflyManager_OnFlatFacingUp(MyThings.Hardware.MobileMotionDetector.Strength obj)
    {
        m_Up.color = GetColor(obj);
    }
    private void HandleLeftTilt(MyThings.Hardware.MobileMotionDetector.Strength strength)
    {
        m_Left.color = GetColor(strength);
    }
    private void HandleRightTilt(MyThings.Hardware.MobileMotionDetector.Strength strength)
    {
        m_Right.color = GetColor(strength);
    }
}

using IndieStudio.EnglishTracingBook.Game;
using MyThings.ExtendableClass;
using System;
using System.Collections;
using UnityEngine;

public class Transition : Singleton<Transition>
{
    [Serializable]  
    public struct TransitionObject
    {
        public GameObject MainObject;
        public Animator Anim;
        public AudioClip AudioClp;
        public bool isColourNeeded;
    }
    [SerializeField] private TransitionObject m_Cloud;
    [SerializeField] private TransitionObject m_Bubble;
    [SerializeField] private TransitionObject m_Splash;
    [SerializeField] private float delayAfterAnimation = 2.5f;

    public event Action OnStartShown;

    private const string _StartTrigger = "Start";

    private TransitionObject GetTransitionObject(TransitionType type)
    {
        return type switch
        {
            TransitionType.Bubble => m_Bubble,
            TransitionType.Cloud => m_Cloud,
            TransitionType.Splash => m_Splash,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }

    public void StartAnimation(TransitionType type)=> StartAnimation(GetTransitionObject(type));
    private void StartAnimation(TransitionObject obj)
    {
        obj.MainObject.SetActive(true);
        
        BubbleMaker[] makers = obj.MainObject.GetComponentsInChildren<BubbleMaker>();
    
        foreach (BubbleMaker maker in makers)
        {
            maker.SetRainbowMode(obj.isColourNeeded); 
        }

        obj.Anim.SetTrigger(_StartTrigger);
        
        if (obj.AudioClp != null)
            AudioSources.instance.PlayAudioClip(obj.AudioClp);
        
        StartCoroutine(WaitForStartAnimationThenDelay());
    }
    private IEnumerator WaitForStartAnimationThenDelay()
    {
        float timeLapsed = 0;
        while(timeLapsed < delayAfterAnimation)
        {
            yield return null;
            timeLapsed += Time.deltaTime;
        }
        OnStartShown?.Invoke();
    }
}

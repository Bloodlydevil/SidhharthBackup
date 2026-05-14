using MyThings.Data;
using MyThings.ExtendableClass;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneHandler : Singleton_C<SceneHandler>
{
    public ProgressTracker CompleteSceneProgress; // Traking All The Progress of the Scene

    //private const string _Scene = "Scene";

    private MyThings.Scene.Scene m_SceneToLoad;


    private bool m_LoadingComplete = false; // Flag to check if the scene loading is complete
    private bool m_TransitionEnded = false; // Flag to check if the transition has ended
    public static bool IsSceneChanging;


    protected override void Awake()
    {
        base.Awake();
        if (!Alive)
            return;
        Transition.Instance.OnStartShown += Trancistion_OnStartShown;
    }
    private void Trancistion_OnStartShown()
    {
        m_TransitionEnded = true;
        if (m_LoadingComplete)
        SceneLoadCompleted();
    }

    private void SceneLoadCompleted()
    {
        IsSceneChanging = false; 

        m_SceneToLoad.SetSceneActivation(true); // Activate the scene after loading is complete
        m_LoadingComplete = false; // Reset the loading complete flag
        m_TransitionEnded = false; // Reset the transition ended flag
    }
    private IEnumerator ActiveWait(int level)
    {
        yield return new WaitForSeconds(0.3f);
        SceneManager.SetActiveScene(SceneManager.GetSceneByBuildIndex(level));
    }
    public void LoadLevel(int level, TransitionType transition)
    {
        IsSceneChanging = true;

        if (MyThings.Timer.TimerManager.Instance != null)
        {
            //MyThings.Timer.TimerManager.Instance.ResetAllTimers();
        }

        if (transition == TransitionType.None)
        {
            m_TransitionEnded = true;
        }
        var sceneToUnLoad = SceneManager.GetActiveScene();
        CompleteSceneProgress = new ProgressTracker(); // Reset progress tracker for the new scene
        CompleteSceneProgress.OnAllEventsCompleted += SceneLoadCompleted;
        m_SceneToLoad = new MyThings.Scene.Scene(level);
        m_SceneToLoad.LoadAsync(LoadSceneMode.Additive, CallbackLoaded: () =>
        {
            SceneManager.UnloadSceneAsync(sceneToUnLoad); // Unload the previous scene

            m_LoadingComplete = true;
            if (m_TransitionEnded)
                SceneLoadCompleted(); // If the transition has ended, complete the scene loading
        }, CallbackEnd: () =>
        {
            StartCoroutine(ActiveWait(level));
        });
        if (transition != TransitionType.None)
            Transition.Instance.StartAnimation(transition); // Start the transition animation
    }
}
using UnityEngine;
using IndieStudio.EnglishTracingBook.Game;

public class CalenderManager : MonoBehaviour
{
    public AudioClip buttonPressSfx;
    [SerializeField] private SceneType cal_scene;
    [SerializeField] private SceneType main_menu_scene;
    public void LoadCalenderScene()
    {
        SceneHandler.Instance.LoadLevel((int)cal_scene, TransitionType.None);
        AudioSources.instance.PlaySFXClip(buttonPressSfx, false);
        AudioSources.instance.MusicSource.Stop();
    }
    public void LoadMainMenu()
    {
        SceneHandler.Instance.LoadLevel((int)main_menu_scene, TransitionType.None);
        AudioSources.instance.MusicSource.Stop();
    }
}

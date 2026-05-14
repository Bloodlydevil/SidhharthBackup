using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(fileName = "VideoLessonItem", menuName = "ScriptableObjects/LessonItems/VideoLessonItem", order = 1)]
public class VideoLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.Video;

    [field: SerializeField] public VideoClip Mp4File { get; set; }


}

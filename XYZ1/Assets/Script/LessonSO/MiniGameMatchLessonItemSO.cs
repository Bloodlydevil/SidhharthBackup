using System;
using UnityEngine;

[CreateAssetMenu(fileName = "MiniGame-MatchItem", menuName = "ScriptableObjects/LessonItems/MiniGameMatchLessonItemSO", order = 1)]
public class MiniGameMatchLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.MiniGameMatch;
    public Sprite Background;
    [Tooltip("The Images To Be Matched (Best For 3 to 5)")]
    public PairImage[] PairImages;
}
[Serializable]
public class PairImage
{
    public Sprite LeftImage;
    public Sprite RightImage;
}

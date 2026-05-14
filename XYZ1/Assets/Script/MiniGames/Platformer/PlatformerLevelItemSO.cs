using UnityEngine;

[CreateAssetMenu(fileName = "NewPlatformerLevel", menuName = "ScriptableObjects/ShlokaLesson/PlatformerLevelItemSO")]
public class PlatformerLevelItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.IslandPlatformer;

    [Header("Environment Settings")]
    public Sprite playerSprite;
    public Sprite backgroundSprite;
    public AudioClip backgroundMusic;

    [Header("Player Animations")]
    public AnimationClip idle;
    public AnimationClip walk;
    public AnimationClip[] jump;

    [Header("Pop Up Mascot Sprite")]
    public Sprite popUpMascot;
    public bool isFemale = false;

    [Header("Level Configuration")]
    public LevelSegmentData[] segments;
    public bool isLastSegment(LessonItemSO lesson)
    {
        for(int i=segments.Length - 1; i > 0; i--)
        {
            if (segments[i].checkpointLesson != null)
            {
                return segments[i].checkpointLesson == lesson;
            }
        }

        return false;
    }

    [System.Serializable]
    public class LevelSegmentData
    {
        [Tooltip("What physical shape is this ground?")]
        public SegmentType type;
        
        [Header("Visuals")]
        public Sprite groundSprite;

        [Header("Foreground Props")]
        public Sprite treeSprite;
        
        // NPCs
        [Header("NPC Configuration")]
        public bool hasNPC;
        public Sprite npcSprite;
        public DialogueElement[] dialogueSequence;
        public Sprite[] gifSprites;
        // Checkpoint Section
        [Header("Checkpoint Configuration")]
        public bool hasGateway;
        public Sprite gatewaySprite;
        public LessonItemSO checkpointLesson; // The lesson to jump to when the player reaches this checkpoint
    }

    [System.Serializable]
    public struct DialogueElement
    {
        [TextArea(2,5)] public string text; // TextArea makes it easier to type in Inspector
        public AudioClip audio;
    }
}

public enum SegmentType
{
    Start,
    Plain,
    End,
    Gap,
}
using UnityEngine;

public class PlatformerNPC : MonoBehaviour, IInteractable
{
    [SerializeField] SpriteRenderer spriteRenderer;
    private PlatformerLevelItemSO.DialogueElement[] dialogueSequence;
    private Sprite npcSprite;
    private Sprite[] gifFrames;

    // Private ID unique to each of the NPC's to know which npcs has being interacted with
    // Persists throughout the scene even after scene reloads
    private int npcID;

    // Check if current npcID is present in the Persistent Memory and returns true/false
    public bool HasInteracted => LevelSessionMemory.CompletedNPCs.Contains(npcID);


    public void Init(Sprite sprite, Sprite[] gifSprites, PlatformerLevelItemSO.DialogueElement[] dialogue, int id)
    {
        if(sprite != null && spriteRenderer != null) 
            spriteRenderer.sprite = sprite;
        
        dialogueSequence = dialogue;
        npcSprite = sprite;
        gifFrames = gifSprites;
        
        // Unique ID is given from the Platformer Segment to the NPC's 
        npcID = id;
    }

    public void Interact()
    {
        // On interaction checks if the Persistent Session Memory has the npcID or not
        if (!LevelSessionMemory.CompletedNPCs.Contains(npcID))
        {
            LevelSessionMemory.CompletedNPCs.Add(npcID);
        }
    
        // Tell the Manager to start this specific conversation
        PlatformerGameManager.Instance.StartDialogue(dialogueSequence, npcSprite, gifFrames);
    }
}
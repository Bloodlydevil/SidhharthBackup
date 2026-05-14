using UnityEngine;

public class PlatformerSegment : MonoBehaviour
{
    [Header("Connections")]
    [SerializeField] Transform endPosition;

    [Header("Renderer")]
    [SerializeField] SpriteRenderer groundRenderer;
    [SerializeField] SpriteRenderer treeRenderer;

    [Header("Spawn Points")]
    // Create empty child objects in your Segment Prefab and assign them here
    [SerializeField] Transform npcSpawnPoint;
    [SerializeField] Transform checkpointSpawnPoint;

    // Public Getter for the Generator to use
    public Vector3 GetEndPosition => endPosition.position;

    // Configure now takes the Prefabs as arguments as we;; as uniqe identity numbers for npc's
    public void Configure(PlatformerLevelItemSO.LevelSegmentData data, GameObject npcPrefab, GameObject checkpointPrefab, int segmentIndex)
    {
        // Setup Ground Sprite
        if (groundRenderer != null && data.groundSprite != null)
            groundRenderer.sprite = data.groundSprite;

        // Tree / foreground prop
        if (treeRenderer != null)
        {
            if (data.treeSprite != null)
            {
                treeRenderer.sprite = data.treeSprite;
                treeRenderer.gameObject.SetActive(true);
            }
            else
            {
                treeRenderer.gameObject.SetActive(false);
            }
        }
        
        // Spawn NPC
        if (data.hasNPC && npcSpawnPoint != null && npcPrefab != null)
        {
            // Spawn the NPC at the spawn point
            GameObject npcObj = Instantiate(npcPrefab, npcSpawnPoint.position, Quaternion.identity, transform.parent);
            
            // Initialize the script on the new object
            PlatformerNPC npcScript = npcObj.GetComponent<PlatformerNPC>();
            if (npcScript != null)
            {
                npcScript.Init(data.npcSprite,data.gifSprites, data.dialogueSequence, segmentIndex);
            }
        }

        // Spawn Checkpoint/Gateway
        if (data.hasGateway && checkpointSpawnPoint != null && checkpointPrefab != null)
        {
            // Spawn the Checkpoint at the spawn point
            GameObject cpObj = Instantiate(checkpointPrefab, checkpointSpawnPoint.position, Quaternion.identity, transform.parent);

            // Get the script component
            GameCheckpoint cpScript = cpObj.GetComponent<GameCheckpoint>();

            if (cpScript != null)
            {
                cpScript.Init(data.checkpointLesson, data.gatewaySprite);
            }
        }
    }
}
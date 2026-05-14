using UnityEngine;

public class GameCheckpoint : MonoBehaviour, IInteractable
{
    [SerializeField] SpriteRenderer gameCheckpointSprite;
    LessonItemSO targetLessonItem;
    public bool HasInteracted => true; // Interface method

    public void Init(LessonItemSO lessonItem, Sprite sprite)
    {
        targetLessonItem = lessonItem;
        gameCheckpointSprite.sprite = sprite;
    }

    public void Interact()
    {
        PlatformerGameManager.Instance.OnCheckpointInteracted(targetLessonItem);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Save this position
            LevelSessionMemory.RespawnPoint = transform.position + new Vector3(0, 1, 0);
            
            Debug.Log("Checkpoint Saved!");
        }
    }
}

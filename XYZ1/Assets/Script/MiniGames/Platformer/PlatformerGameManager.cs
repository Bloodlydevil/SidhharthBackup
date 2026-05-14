using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;
using System.Collections;

public class PlatformerGameManager : Singleton<PlatformerGameManager>
{
    [Header("References")]
    [SerializeField] PlatformerLevelGenerator levelGenerator;
    [SerializeField] MascotController playerController;
    [SerializeField] MascotIdleHandler idleHandler;
    [SerializeField] GIFAnimator gifAnim;
    [SerializeField] MascotAnimationOverrider animationOverrider;
    [SerializeField] Image PopUpMascotImage;

    [Header("UI DialogueBox")]
    [SerializeField] GameObject dialoguePanel;
    [SerializeField] Image dialogueNPCImage;
    [SerializeField] TextMeshProUGUI dialogueText;
    [SerializeField] Button nextButton;
    [Header("UI GIFBox")]
    [SerializeField] GameObject GIFPanel;
    [SerializeField] TextMeshProUGUI gifDialogueText;
    [SerializeField] Button gifNextButton;

    // State
    [SerializeField] PlatformerLevelItemSO _currentLesson;
    private PlatformerLevelItemSO.DialogueElement[] _activeDialogueQueue;

    // Public getter so other scripts can check progress
    public bool HasInteractedWithNPC { get; private set; }

    void Start()
    {
        if (LevelSessionMemory.SavedLevelData != null)
        {
            Debug.Log("Resuming saved session...");
            _currentLesson = LevelSessionMemory.SavedLevelData;
        }
        // Otherwise try to load normally from LessonManager
        else if (LessonManager.Instance != null && LessonManager.Instance.CurrentLesson != null)
        {
            // Safely cast the current item
             _currentLesson = LessonManager.Instance.CurrentLesson.CurrenItem as PlatformerLevelItemSO;
        }

        // Generate
        if (_currentLesson != null)
        {
            levelGenerator.GenerateLevel(_currentLesson);
            if(animationOverrider!=null) animationOverrider.UpdateAnimationClips(_currentLesson);
            if (_currentLesson.backgroundMusic != null)
                AudioSources.instance.PlayBackgroundMusic(_currentLesson.backgroundMusic);
            if (PopUpMascotImage != null && _currentLesson.popUpMascot!=null)
            {
                PopUpMascotImage.sprite = _currentLesson.popUpMascot;
            }
        }
        if (idleHandler != null)
        {
            idleHandler.SetVoiceType(_currentLesson.isFemale);
        }

        TeleporPlayer();
        // UI Setup
        dialoguePanel.SetActive(false);
        GIFPanel.SetActive(false);
        nextButton.onClick.AddListener(()=> StartCoroutine(ShowAllDialog()));
        gifNextButton.onClick.AddListener(()=> StartCoroutine(ShowAllDialog()));
    }

    // Dialogue System

    public void StartDialogue(PlatformerLevelItemSO.DialogueElement[] sequence, Sprite npcSprite , Sprite[] gifSprites)
    {
        if (sequence == null || sequence.Length == 0) return;

        _activeDialogueQueue = sequence;

        // Stop Player
        playerController.LockControls(true);

        // Show UI
        if (gifSprites.Length != 0)
        {
            GIFPanel.SetActive(true);
            dialoguePanel.SetActive(false);
            gifAnim.PlayAnimation(gifSprites, 2);
        }
        else
        {
            dialogueNPCImage.sprite = npcSprite;
            dialoguePanel.SetActive(true);
            GIFPanel.SetActive(false);
        }

        //ShowLine(_activeDialogueQueue[0]);
        StartCoroutine(ShowAllDialog());
        //Idle Handler logic
        if (idleHandler != null)
        {
            idleHandler.StartHolding();
        }
        
      
    }
    private float ShowLine(PlatformerLevelItemSO.DialogueElement line)
    {
        dialogueText.text = line.text;
        gifDialogueText.text = line.text;

        float duration = 1f; // minimum fallback time

        if (line.audio != null)
        {
            AudioSources.instance.PlayAudioClip(line.audio);
            duration = line.audio.length;
        }

        return duration + 0.8f;
    }

    void EndDialogue()
    {
        if (AudioSources.instance != null)
            AudioSources.instance.VoiceSource.Stop();

        HasInteractedWithNPC = true;
        dialoguePanel.SetActive(false);
        playerController.LockControls(false); // Let player move again
        GIFPanel.SetActive(false);

        //Idle Handler logic
        if (idleHandler != null)
        {
            idleHandler.StopHolding();
        }
    }

    private IEnumerator ShowAllDialog()
    {
        for(int i = 0; i < _activeDialogueQueue.Length; i++)
        {
            var time = ShowLine(_activeDialogueQueue[i]);
            yield return new WaitForSeconds(time); // Wait for 2 seconds before showing the next line
        }
        EndDialogue();
    }

    // Checkpoint Logic

    public void OnCheckpointInteracted(LessonItemSO lessonItem)
    {
        // if (!HasInteractedWithNPC) return;
        playerController.LockControls(true);

        Debug.Log("Checkpoint Reached! Loading next activity...");

        LevelSessionMemory.SavedLevelData = _currentLesson;
        LevelSessionMemory.ResumePosition = playerController.transform.position;

        // Small delay before transition
        TimerManager.Create(1f, () =>
        {
            int index = LessonManager.Instance.CurrentLesson.GetIndex(lessonItem);
            
            var NextItem = LessonManager.Instance.CurrentLesson.GetNextItem(index - 1);
            int indexDiff = LessonManager.Instance.CurrentLesson.GetDifference(_currentLesson, lessonItem);

            if (!_currentLesson.isLastSegment(lessonItem))
            {
                NextItem.AddToNextLessonOffset(-indexDiff - 1);// calculate using diff
                NextItem.transiton= TransitionType.None;

                LessonManager.Instance.CurrentLesson.LoadNextItem(index-1,TransitionType.None);
                _currentLesson.transiton = TransitionType.None;
            }
            else
            {
                LessonManager.Instance.CurrentLesson.LoadNextItem(index-1,TransitionType.None);
                _currentLesson.transiton = TransitionType.None;
            }
        }).Start();
    }

    void TeleporPlayer()
    {
        if (LevelSessionMemory.ResumePosition.HasValue)
        {
            // Move player to the saved spot
            Vector3 resumePos = LevelSessionMemory.ResumePosition.Value;
            resumePos.x += 2.0f; // Move them 2 units past the flag
            
            playerController.transform.position = resumePos;
            
            Debug.Log($"Restored player to {resumePos}");
            
            // Clear memory so it starts fresh
            LevelSessionMemory.ResumePosition = null; 
        }
    }


    // Called to know if player has interacted with the object
    public void UnlockLevelExit()
    {
        HasInteractedWithNPC = true;
    }

    public PlatformerLevelItemSO Lesson => _currentLesson;
}
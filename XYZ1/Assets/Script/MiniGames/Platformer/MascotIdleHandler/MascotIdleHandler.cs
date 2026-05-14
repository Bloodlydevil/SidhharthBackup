using UnityEngine;
using System.Collections.Generic;
using IndieStudio.EnglishTracingBook.Game;

public class MascotIdleHandler : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Time in seconds before the mascot appears.")]
    public float timeToWait = 10f;

    [Header("References")]
    [Tooltip("Assign the Game Object containing your mascot visuals here.")]
    public GameObject mascotContainer;
    private Animator anim;

    [Header("Voice Settings")]
    [Tooltip("Enable for Male voice, Disable for Female voice")]
    public bool useFemaleVoice = true;

    public List<AudioClip> maleVoiceLines;
    public List<AudioClip> femaleVoiceLines;

    private float _idleTimer;
    private bool _isMascotActive;
    private bool _isPlayerHoldingButton = false;

    private void Start()
    {
        anim = GetComponent<Animator>();
        HideMascot();
        ResetIdleTimer();
    }

    private void Update()
    {
        if (_isMascotActive) return;

        if (_isPlayerHoldingButton)
        {
            _idleTimer = 0f;
            return;
        }

        _idleTimer += Time.deltaTime;

        if (_idleTimer >= timeToWait)
        {
            ShowMascot();
        }
    }

    // Call this on Pointer Down
    public void StartHolding()
    {
        _isPlayerHoldingButton = true;
        HideMascot();
        ResetIdleTimer();
    }

    // Call this on Pointer Up
    public void StopHolding()
    {
        _isPlayerHoldingButton = false;
        ResetIdleTimer();
    }

    private void ShowMascot()
    {
        _isMascotActive = true;

        if (anim != null)
            anim.SetBool("PopIn", true);

        PlayRandomSound();
    }

    private void HideMascot()
    {
        _isMascotActive = false;

        if (anim != null)
            anim.SetBool("PopIn", false);
    }

    private void ResetIdleTimer()
    {
        _idleTimer = 0f;
    }
    public void SetVoiceType(bool isFemale)
    {
        useFemaleVoice = isFemale;
    }

    private void PlayRandomSound()
    {
        List<AudioClip> selectedList = useFemaleVoice ? femaleVoiceLines : maleVoiceLines;

        if (selectedList != null && selectedList.Count > 0)
        {
            int randomIndex = Random.Range(0, selectedList.Count);
            AudioSources.instance.PlayAudioClip(selectedList[randomIndex]);
        }
        else
        {
            Debug.LogWarning("Selected voice list is empty!");
        }
    }
}
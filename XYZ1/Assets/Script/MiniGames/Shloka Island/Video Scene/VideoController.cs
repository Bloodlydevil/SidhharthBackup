using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoController : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] CanvasGroup controlsGroup;
    [SerializeField] Slider seekBar;
    [SerializeField] Button playPauseButton;
    // [SerializeField] Button replayButton;
    [SerializeField] Graphic videoGraphic;

    [SerializeField] float fadeDuration = 0.25f;
    [SerializeField] float autoHideDelay = 3f;

    ShlokaVideoGameManager manager;
    VideoPlayer videoPlayer;
    
    Sprite playIcon;
    Sprite pauseIcon;
    // Sprite replayIcon;
    
    float timer;
    bool isDragging;
    bool isVisible;

    void Awake()
    {
        SetVisible(false, true);
    }

    void Start()
    {
        manager = ShlokaVideoGameManager.Instance;
        
        if (manager != null)
        {
            // Use the cached manager references
            videoPlayer = manager.VideoPlayer;
            if (manager.Lesson != null)
            {
                playIcon = manager.Lesson.playIcon;
                pauseIcon = manager.Lesson.pauseIcon;
                // replayIcon = manager.Lesson.replayIcon;
            }
        }

        // Safety check for icons
        if(playIcon != null) playPauseButton.image.sprite = pauseIcon;
        // if(replayIcon != null) replayButton.image.sprite = replayIcon;

        WireUI();
    }


    void Update()
    {
        if (videoPlayer == null || seekBar == null)
            return;

        UpdateSeekBar();
        HandleAutoHide();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Toggle();
    }

    public void Show()
    {
        timer = 0f;
        SetVisible(true);
    }

    public void Hide()
    {
        SetVisible(false);
    }

    void Toggle()
    {
        if (isVisible)
            Hide();
        else
            Show();
    }

    public void TogglePlayPause()
    {
        timer = 0f;

        if (videoPlayer.isPlaying)
        {
            videoPlayer.Pause();
            if(playIcon != null) playPauseButton.image.sprite = playIcon;
        }
        else
        {
            videoPlayer.Play();
            if(pauseIcon != null) playPauseButton.image.sprite = pauseIcon;
        }
    }

    public void Replay()
    {
        videoPlayer.time = 0;
        videoPlayer.Play();
    }

    void SetVisible(bool value, bool instant = false)
    {
        isVisible = value;
        timer = 0f;
        videoGraphic.raycastTarget = !value;

        if (instant)
        {
            controlsGroup.alpha = value ? 1f : 0f;
        }
        else
        {
            StopAllCoroutines();
            StartCoroutine(Fade(value ? 1f : 0f));
        }

        controlsGroup.blocksRaycasts = value;
        controlsGroup.interactable = value;
    }

    public void OnSeek(float value)
    {
        if (videoPlayer.length <= 0)
            return;

        // Only seek if the time difference is significant to avoid jitter
        double targetTime = value * videoPlayer.length;
        if (Mathf.Abs((float)(videoPlayer.time - targetTime)) > 0.1f)
        {
            videoPlayer.time = targetTime;
        }
    }

    public void OnSeekStart()
    {
        isDragging = true;
        timer = 0f;
    }

    public void OnSeekEnd()
    {
        isDragging = false;
        timer = 0f;
    }

    IEnumerator Fade(float target)
    {
        float start = controlsGroup.alpha;
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            controlsGroup.alpha = Mathf.Lerp(start, target, t / fadeDuration);
            yield return null;
        }

        controlsGroup.alpha = target;
    }

    void OnEnable()
    {
        if(videoPlayer != null)
             videoPlayer.loopPointReached += OnVideoFinished;
    }

    void OnDisable()
    {
        StopAllCoroutines();
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoFinished;
    }

    void UpdateSeekBar()
    {
        if (isDragging || videoPlayer.length <= 0)
            return;

        // We temporarily remove the listener so that changing the value 
        seekBar.onValueChanged.RemoveListener(OnSeek);
        
        seekBar.value = (float)(videoPlayer.time / videoPlayer.length);
        
        // Add the listener back for user interaction
        seekBar.onValueChanged.AddListener(OnSeek);
    }

    void HandleAutoHide()
    {
        if (!isVisible || !videoPlayer.isPlaying || isDragging)
            return;

        timer += Time.deltaTime;
        if (timer >= autoHideDelay)
            Hide();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        if(playIcon != null) playPauseButton.image.sprite = playIcon;
        Show(); 
    }

    void WireUI()
    {
        playPauseButton.onClick.AddListener(TogglePlayPause);
        // replayButton.onClick.AddListener(Replay);
        seekBar.onValueChanged.AddListener(OnSeek);
    }
}
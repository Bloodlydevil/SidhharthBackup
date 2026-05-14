using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShlokaIslandBalloonItem : MonoBehaviour, IPointerClickHandler
{
    [Header("UI")]
    [SerializeField] Image balloonImage;
    [SerializeField] GameObject wrongMark;

    ShlokaIslandBalloonLessonItemSO.BalloonData data;
    bool isClicked;

    void Awake()
    {
        if (balloonImage == null)
            balloonImage = GetComponent<Image>();

        if (wrongMark != null)
            wrongMark.SetActive(false);
    }

    void Start()
    {
        // Register self when the game starts
        ShlokaIslandBalloonGameManager.Instance.RegisterBalloon(this);
    }

    // Called by Spawner
    public void Init(ShlokaIslandBalloonLessonItemSO.BalloonData balloonData)
    {
        data = balloonData;
        balloonImage.sprite = data.balloonSprite;
    }

    void OnDestroy()
    {
        // Unregister balloon when destroyed (so the list doesn't hold null references)
        if (ShlokaIslandBalloonGameManager.Instance != null)
        {
            ShlokaIslandBalloonGameManager.Instance.UnregisterBalloon(this);
        }
    }

    public void DisableInteraction()
    {
        isClicked = true; 

        // Make the UI ignore clicks completely
        if (balloonImage != null)
        {
            balloonImage.raycastTarget = false;
            balloonImage.color = balloonImage.color * 0.6f;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isClicked) return;

        isClicked = true;

        ShlokaIslandBalloonGameManager.Instance.OnBalloonClicked(data);

        if (data.isCorrect)
        {
            Destroy(gameObject);
        }
        else
        {
            if (wrongMark != null)
                wrongMark.SetActive(true);

            balloonImage.color = balloonImage.color * 0.6f; 
        }
    }
}

using UnityEngine;
using UnityEngine.UI;
using IndieStudio.EnglishTracingBook.Game;

public class SelectInOrderItem : MonoBehaviour
{
    private SelectInOrderLessonItemSO.OptionsData data;
    private int myIndex;
    private Animator anim;
    private bool isMyTurn = false;
    private bool isCompleted = false;
    private AudioClip falshClip;

    public void Initialize(SelectInOrderLessonItemSO.OptionsData optionData, int index, AudioClip clip)
    {
        data = optionData;
        myIndex = index;
        falshClip = clip;
        anim = GetComponent<Animator>();

        if (GetComponent<Image>() != null)
            GetComponent<Image>().sprite = data.optionSprite;

        GetComponent<Button>().onClick.AddListener(OnClicked);
    }

    public void SetHighLight(bool state)
    {
        isMyTurn = state;
        if (anim != null) anim.SetBool("startFlash", state);
        if (state && falshClip != null)
        {
            AudioSources.instance.PlayLoopingSFX(falshClip);
            //AudioSources.instance.PlaySFXClip(falshClip, false);
        }
    }

    private void OnClicked()
    {
        if (!isMyTurn || isCompleted) return;
        AudioSources.instance.StopLoopingSFX();

        isCompleted = true;
        SetHighLight(false); // Stop flashing

        // Play audio/feedback via your existing AudioSources system
       // AudioSources.instance.PlaySFXClip(data.optionTapAudio, false);
        SelectInOrderGameManager.Instance.PlayFeedback(data.feedbackDialogue, data.optionTapAudio);

        // Tell the spawner we are done
        OptionSpawner.Instance.OnOptionSelected(myIndex);
    }
}
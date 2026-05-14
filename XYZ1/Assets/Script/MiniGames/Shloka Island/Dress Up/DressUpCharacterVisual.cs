using UnityEngine;
using UnityEngine.UI;

public class DressUpCharacterVisual : MonoBehaviour
{
    [SerializeField] Image hair;
    [SerializeField] Image face;
    [SerializeField] Image top;
    [SerializeField] Image bottom;
    [SerializeField] Image feet;
    Image characterVisual; // The base sprite of the character/object

    void Awake()
    {
        characterVisual = GetComponent<Image>();

        // Disables every layer at the start
        hair.enabled = false;
        face.enabled = false;
        top.enabled = false;
        bottom.enabled = false;
        feet.enabled = false;
    }

    public void Apply(DressUpLessonItemSO.DressItemType type, Sprite sprite )
    {
        switch (type)
        {
            case DressUpLessonItemSO.DressItemType.Hair:
                Set(hair, sprite);
                break;
            case DressUpLessonItemSO.DressItemType.Face:
                Set(face, sprite);
                break;
            case DressUpLessonItemSO.DressItemType.Top:
                Set(top, sprite);
                break;
            case DressUpLessonItemSO.DressItemType.Bottom:
                Set(bottom, sprite);
                break;
            case DressUpLessonItemSO.DressItemType.Feet:
                Set(feet, sprite);
                break;
        }
    }

    void Set(Image img, Sprite sprite)
    {
        img.sprite = sprite;
        img.enabled = true;
    }

    public void SetCharacterVisual(Sprite img)
    {
        characterVisual.sprite = img;
    }
}

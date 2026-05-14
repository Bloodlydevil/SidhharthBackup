using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class FestivalButton : MonoBehaviour
{
    [SerializeField] private TMP_Text festivalNameText;
    [SerializeField] private TextMeshProUGUI festivalDescriptionText;
    [SerializeField] private DescriptionBox m_discriptionBox;
    private Festival festivalData;

    public AudioSource source;
    public void Setup(Festival festival,List<AudioClip> audiolist, DescriptionBox descriptionBox)
    {
        festivalData = festival;
        festivalNameText.text = festival.name;
        m_discriptionBox = descriptionBox;
        festivalDescriptionText.text = festival.description;
        source.clip = audiolist[int.Parse(festival.id)];
        Button button = GetComponent<Button>();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => m_discriptionBox.UpdateDescriptionText(festivalDescriptionText.text));
    }
}

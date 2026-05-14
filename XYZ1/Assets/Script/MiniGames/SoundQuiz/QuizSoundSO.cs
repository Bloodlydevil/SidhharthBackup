using UnityEngine;

[CreateAssetMenu(fileName = "QuizSound", menuName = "ScriptableObjects/QuizSound", order = 1)]
public class QuizSoundSO : ScriptableObject
{
    public AudioClip SoundClip;
    public string SoundName;
    public string SoundDescription;
    public Sprite Icon;
}

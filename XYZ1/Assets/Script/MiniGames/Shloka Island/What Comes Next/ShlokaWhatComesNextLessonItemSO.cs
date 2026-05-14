using UnityEngine;
using TMPro;

[CreateAssetMenu(
    fileName = "ShlokaWhatComesNextLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/WhatComesNextLessonItemSO"
)]
public class ShlokaWhatComesNextLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.WhatComeNext;
    [Header("UI")]
    public Sprite background;
    public Sprite dialogueBoxBackground;
    public Sprite mascotQuestion;
    public Sprite mascotCorrect;

    [Header("Card")]
    public Sprite questionCardSprite;
    public string questionCardText;
    [Header("Text")]
    public string headingText;
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Dialogue Texts")]
    public string questionDialogue;
    public string correctDialogue;    
    public string wrongDialogue;  

    [Header("Audio")]
    public AudioClip questionAudio;
    public AudioClip correctAnswerAudio;
    public AudioClip wrongAnswerAudio; 
    public AudioClip BackGroundAudio;

    [Header("Scenes to skip")]
    public int backwardSkip; // How many scenes need to be jumped backward

    [Header("Questions")]
    public QuestionData[] questions;

    // Takes in data from the Sequence Step Data and let you predefine a set of sequence
    [System.Serializable]
    public class QuestionData
    {
        [Header("Sequence (Ordered)")]
        public SequenceStepData[] sequence;

        [Header("Which step is hidden")]
        public int missingIndex;

        [Header("Wrong Options Pool")]
        public SequenceStepData[] wrongOptions;

        [Header("Dialogue Texts")]
        public string headingText;
    }


    // Drag/Drop the Cards sprites
    [System.Serializable]
    public class SequenceStepData
    {
        public Sprite cardSprite;
        public string cardName;
    }
}

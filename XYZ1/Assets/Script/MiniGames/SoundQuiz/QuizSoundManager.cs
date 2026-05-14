using UnityEngine;
using System.Collections.Generic;
using System;

public class QuizSoundManager : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Round Settings")]
    public int numberOfOptions = 3;

    public Action<List<QuizSoundSO>, QuizSoundSO> OnNewRoundGenerated;

    private QuizSoundSO correctInstrument;

    public void StartNewRound(List<QuizSoundSO> instrumentSounds)
    {
        if (instrumentSounds.Count < numberOfOptions)
        {
            Debug.LogError("Not enough instrument sounds to create a full round.");
            return;
        }

        // 1. Choose correct answer
        correctInstrument = instrumentSounds[UnityEngine.Random.Range(0, instrumentSounds.Count)];

        // 2. Pick options including the correct one
        List<QuizSoundSO> options = new List<QuizSoundSO> { correctInstrument };

        while (options.Count < numberOfOptions)
        {
            var random = instrumentSounds[UnityEngine.Random.Range(0, instrumentSounds.Count)];
            if (!options.Contains(random))
                options.Add(random);
        }

        // 3. Shuffle options
        for (int i = 0; i < options.Count; i++)
        {
            var temp = options[i];
            int rand = UnityEngine.Random.Range(i, options.Count);
            options[i] = options[rand];
            options[rand] = temp;
        }

        // 4. Play the sound
        audioSource.clip = correctInstrument.SoundClip;
        audioSource.Play();

        // 5. Notify listeners (e.g., UI managers)
        OnNewRoundGenerated?.Invoke(options, correctInstrument);
    }
    public bool CheckAnswer(QuizSoundSO selected)
    {
        return selected == correctInstrument;
    }

    public QuizSoundSO GetCorrectAnswer()
    {
        return correctInstrument;
    }
}

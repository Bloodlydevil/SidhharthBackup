using UnityEngine;
using System.Collections;
using IndieStudio.EnglishTracingBook.Utility;
using MyThings.Timer;

/*
 * English Tracing Book Package
 *
 * @license		    Unity Asset Store EULA https://unity3d.com/legal/as_terms
 * @author		    Indie Studio - Baraa Nasser
 * @Website		    https://indiestd.com
 * @Asset Store     https://assetstore.unity.com/publishers/9268
 * @Unity Connect   https://connect.unity.com/u/5822191d090915001dbaf653/column
 * @email		    info@indiestd.com
 *
 */

namespace IndieStudio.EnglishTracingBook.Game
{
    [DisallowMultipleComponent]
    public class AudioSources : MonoBehaviour
    {
        public AudioSource MusicSource;
        public AudioSource SFXSource;
        public AudioSource VoiceSource;

        //AudioClips references

        /// <summary>
        /// The bubble sound effect.
        /// </summary>
        public AudioClip bubbleSFX;

        /// <summary>
        /// The completed sound effect.
        /// </summary>
        public AudioClip completedSFX;

        /// <summary>
        /// The correct sound effect.
        /// </summary>
        public AudioClip correctSFX;

        /// <summary>
        /// The wrong sound effect.
        /// </summary>
        public AudioClip wrongSFX;

        /// <summary>
        /// The locked sound effect.
        /// </summary>
        public AudioClip lockedSFX;

        /// <summary>
        /// Star sound effect.
        /// </summary>
        public AudioClip starSFX;

        /// <summary>
        /// Drop star sound effect
        /// </summary>
        public AudioClip dropStarSFX;

        /// <summary>
        /// This Gameobject defined as a Singleton.
        /// </summary>
        public static AudioSources instance;

        // Use this for initialization
        void Awake()
        {
            if (instance == null)
            {
                instance = this;
                SetUpMuteValues();
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Set up the mute values for sfx, music audio sources.
        /// </summary>
        private void SetUpMuteValues()
        {
            MusicSource.mute = DataManager.GetMusicMuteValue();
            SFXSource.mute = DataManager.GetSFXMuteValue();
        }

        /// <summary>
        /// Play the given SFX clip.
        /// </summary>
        /// <param name="clip">The Clip reference.</param>
        /// <param name="Stop Current Clip">If set to <c>true</c> stop current clip.</param>
        public void PlaySFXClip(AudioClip clip, bool stopCurrentClip)
        {
            if (clip == null)
            {
                return;
            }
            if (stopCurrentClip)
            {
                SFXSource.Stop();
            }
            SFXSource.PlayOneShot(clip);
        }
        public void PlayAudioClip(AudioClip clip)
        {
            AudioManager.Instance.ReduceBackgroundSound(0.5f);
            VoiceSource.clip = clip;

            TimerManager.Create(clip.length, () =>
            {
                AudioManager.Instance.RestoreBackgroundMusic();
            }).Start();

            if (!VoiceSource.isPlaying)
            {
                VoiceSource.Play();
            }
        }
        public void StopAudioClip()
        {
            if (VoiceSource.isPlaying)
            {
                VoiceSource.Stop();
                AudioManager.Instance.RestoreBackgroundMusic();
            }
        }
        public void PlayBackgroundMusic(AudioClip BGM)
        {
            if(BGM == null)
            {
                Debug.LogWarning("Background Music clip is null!");
                return;
            }
            if (MusicSource.clip != BGM)
            {
                MusicSource.clip = BGM;
                MusicSource.Play();
            }
        }

        public void PlayBubbleSFX()
        {
            PlaySFXClip(bubbleSFX, false);
        }

        public void PlayCompletedSFX()
        {
            PlaySFXClip(completedSFX, false);
        }

        public void PlayCorrectSFX()
        {
            PlaySFXClip(correctSFX, false);
        }

        public void PlayWrongSFX()
        {
            PlaySFXClip(wrongSFX, true);
        }

        public void PlayLockedSFX()
        {
            PlaySFXClip(lockedSFX, false);
        }

        public void PlayStarSFX()
        {
            PlaySFXClip(starSFX, false);
        }

        public void PlayDropStarSFX()
        {
            PlaySFXClip(dropStarSFX, false);
        }

        /// <summary>
        /// Play the given SFX clip in a continuous loop.
        /// This method is used for hold-based or continuous interactions
        /// such as pouring, watering, or long actions.
        /// </summary>
        /// <param name="clip">The SFX clip to be played in a loop.</param>
        public void PlayLoopingSFX(AudioClip clip)
        {
            if (clip == null)
                return;
            SFXSource.Stop();
            SFXSource.clip = clip;
            SFXSource.loop = true;
            SFXSource.Play();
        }

        /// <summary>
        /// Stop the currently playing looping SFX clip.
        /// This method resets the SFX audio source to prevent
        /// unintended looping in subsequent sound effects.
        /// </summary>
        public void StopLoopingSFX()
        {
            SFXSource.Stop();
            SFXSource.loop = false;
            SFXSource.clip = null;
        }
    }
}
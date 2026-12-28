using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Skyforge.Game
{
    // A hangfájlok neve megegyezik az értékek nevével.
    public enum Sound
    {
        Select,
        PickUp,
        Place,
        Deploy,
        Hit,
        Explosion,
        Warning,
        Alarm,
        PerfectBuild,
        GameOver,
        Supply
    }

    /// <summary>A játék hangeffektjei. Az M gomb minden hangot némít, a zenét és a beszédet is.</summary>
    [RequireComponent(typeof(AudioSource))]
    public class SoundPlayer : MonoBehaviour
    {
        // Az egyszerre történő törések hangja ne adódjon össze.
        private const float MinRepeatSeconds = 0.06f;

        [Serializable]
        private struct Entry
        {
            public Sound sound;
            public AudioClip clip;
            [Range(0f, 1f)] public float volume;
        }

        [SerializeField] private Entry[] entries;
        [SerializeField] private InputActionAsset controls;

        [Header("Egy kapitánymondat, amellyel a beszéd hangereje kipróbálható")]
        [SerializeField] private AudioClip englishVoiceSample;
        [SerializeField] private AudioClip hungarianVoiceSample;

        private readonly Dictionary<Sound, float> lastPlayed = new Dictionary<Sound, float>();
        private AudioSource source;
        private AudioSource sampleSource;
        private InputAction mute;

        public bool IsMuted => AudioLevels.IsMuted;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            AudioLevels.Apply();
            mute = controls.FindAction("Build/Mute", throwIfNotFound: true);
        }

        private void Update()
        {
            if (mute.WasPressedThisFrame())
            {
                AudioLevels.IsMuted = !AudioLevels.IsMuted;
            }
        }

        public void PlayVoiceSample()
        {
            if (sampleSource == null)
            {
                sampleSource = gameObject.AddComponent<AudioSource>();
            }

            sampleSource.clip = Localization.Current == Language.Hungarian ? hungarianVoiceSample : englishVoiceSample;
            sampleSource.volume = AudioLevels.Get(AudioChannel.Voice);
            sampleSource.Play();
        }

        public void Play(Sound sound)
        {
            if (lastPlayed.TryGetValue(sound, out float time) && Time.unscaledTime - time < MinRepeatSeconds)
            {
                return;
            }

            lastPlayed[sound] = Time.unscaledTime;
            foreach (Entry entry in entries)
            {
                if (entry.sound == sound)
                {
                    source.PlayOneShot(entry.clip, entry.volume * AudioLevels.Get(AudioChannel.Effects));
                }
            }
        }
    }
}

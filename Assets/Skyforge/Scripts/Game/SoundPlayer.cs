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
        GameOver
    }

    /// <summary>A játék hangeffektjei; M némít.</summary>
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

        private readonly Dictionary<Sound, float> lastPlayed = new Dictionary<Sound, float>();
        private AudioSource source;
        private InputAction mute;

        public bool IsMuted => source.mute;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            mute = controls.FindAction("Build/Mute", throwIfNotFound: true);
        }

        private void Update()
        {
            if (mute.WasPressedThisFrame())
            {
                source.mute = !source.mute;
            }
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
                    source.PlayOneShot(entry.clip, entry.volume);
                }
            }
        }
    }
}

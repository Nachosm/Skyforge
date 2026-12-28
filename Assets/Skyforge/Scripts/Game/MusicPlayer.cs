using System.Collections.Generic;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Az aláfestő zene: a számok egymás után, áttűnéssel következnek, a nyugodttól a
    /// feszültig. A kapitány beszéde alatt a zene lehalkul.
    /// </summary>
    public class MusicPlayer : MonoBehaviour
    {
        [Tooltip("Pálya nélkül, vagyis a menüben ezek szólnak.")]
        [SerializeField] private AudioClip[] tracks;

        [Tooltip("Elhagyható; ha van, a pálya saját számai szólnak.")]
        [SerializeField] private BattleRunner battle;

        [Tooltip("Elhagyható; a menüben nincs.")]
        [SerializeField] private CaptainView captain;

        [Header("Hangolandó értékek")]
        [SerializeField, Range(0f, 1f)] private float volume = 0.32f;
        [SerializeField, Range(0f, 1f)] private float volumeWhileSpeaking = 0.12f;
        [SerializeField, Min(1)] private int loopsPerTrack = 3;
        [SerializeField, Min(0.1f)] private float fadeSeconds = 3f;

        private IReadOnlyList<AudioClip> playlist;
        private AudioSource current;
        private AudioSource previous;
        private float remainingTime;
        private float blend;
        private float level;
        private bool isFinal;

        public int TrackIndex { get; private set; }

        private void Awake()
        {
            current = CreateSource();
            previous = CreateSource();
            level = volume;
            playlist = battle != null ? battle.Level.Music : tracks;

            Play(0);
        }

        private void Update()
        {
            remainingTime -= Time.unscaledDeltaTime;
            if (remainingTime <= fadeSeconds && !isFinal)
            {
                // A végén a nyugodt nyitószám kimarad, a feszültebbek ismétlődnek.
                int next = TrackIndex + 1;
                Play(next < playlist.Count ? next : Mathf.Min(1, playlist.Count - 1));
            }

            bool isSpeaking = captain != null && captain.IsSpeaking;
            float targetLevel = isSpeaking ? volumeWhileSpeaking : volume;
            level = Mathf.MoveTowards(level, targetLevel, Time.unscaledDeltaTime * 0.6f);
            blend = Mathf.MoveTowards(blend, 1f, Time.unscaledDeltaTime / fadeSeconds);
            float channelLevel = level * AudioLevels.Get(AudioChannel.Music);
            current.volume = channelLevel * blend;
            previous.volume = channelLevel * (1f - blend);
            if (blend >= 1f && previous.isPlaying)
            {
                previous.Stop();
            }
        }

        /// <summary>A lista utolsó, legfeszültebb száma, a pálya végéig ismételve.</summary>
        public void PlayFinal()
        {
            isFinal = true;
            Play(playlist.Count - 1);
        }

        public void Play(int index)
        {
            TrackIndex = index;
            (current, previous) = (previous, current);
            current.clip = playlist[index];
            current.volume = 0f;
            current.Play();
            remainingTime = playlist[index].length * loopsPerTrack;
            blend = 0f;
        }

        private AudioSource CreateSource()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.loop = true;
            source.playOnAwake = false;
            source.volume = 0f;
            return source;
        }
    }
}

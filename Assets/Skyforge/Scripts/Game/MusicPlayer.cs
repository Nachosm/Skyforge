using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Az aláfestő zene: a számok egymás után, áttűnéssel következnek, a nyugodttól a
    /// feszültig. A kapitány beszéde alatt a zene lehalkul.
    /// </summary>
    public class MusicPlayer : MonoBehaviour
    {
        [SerializeField] private AudioClip[] tracks;
        [SerializeField] private CaptainView captain;

        [Header("Hangolandó értékek")]
        [SerializeField, Range(0f, 1f)] private float volume = 0.32f;
        [SerializeField, Range(0f, 1f)] private float volumeWhileSpeaking = 0.12f;
        [SerializeField, Min(1)] private int loopsPerTrack = 3;
        [SerializeField, Min(0.1f)] private float fadeSeconds = 3f;

        private AudioSource current;
        private AudioSource previous;
        private float remainingTime;
        private float blend;
        private float level;

        public int TrackIndex { get; private set; }

        private void Awake()
        {
            current = CreateSource();
            previous = CreateSource();
            level = volume;
            Play(0);
        }

        private void Update()
        {
            remainingTime -= Time.unscaledDeltaTime;
            if (remainingTime <= fadeSeconds)
            {
                // A végén a nyugodt nyitószám kimarad, a feszültebbek ismétlődnek.
                int next = TrackIndex + 1;
                Play(next < tracks.Length ? next : Mathf.Min(1, tracks.Length - 1));
            }

            float targetLevel = captain.IsSpeaking ? volumeWhileSpeaking : volume;
            level = Mathf.MoveTowards(level, targetLevel, Time.unscaledDeltaTime * 0.6f);
            blend = Mathf.MoveTowards(blend, 1f, Time.unscaledDeltaTime / fadeSeconds);
            current.volume = level * blend;
            previous.volume = level * (1f - blend);
            if (blend >= 1f && previous.isPlaying)
            {
                previous.Stop();
            }
        }

        public void Play(int index)
        {
            TrackIndex = index;
            (current, previous) = (previous, current);
            current.clip = tracks[index];
            current.volume = 0f;
            current.Play();
            remainingTime = tracks[index].length * loopsPerTrack;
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

using UnityEngine;

namespace Skyforge.Game
{
    public enum AudioChannel
    {
        Master,
        Music,
        Effects,
        Voice
    }

    /// <summary>A mentett hangerők (0–1) és a némítás.</summary>
    public static class AudioLevels
    {
        private static bool isMuted;

        public static bool IsMuted
        {
            get => isMuted;
            set
            {
                isMuted = value;
                Apply();
            }
        }

        public static float Get(AudioChannel channel) => PlayerPrefs.GetFloat(Key(channel), 1f);

        public static void Set(AudioChannel channel, float level)
        {
            PlayerPrefs.SetFloat(Key(channel), Mathf.Clamp01(level));
            PlayerPrefs.Save();
            Apply();
        }

        /// <summary>A teljes hangerő érvényesítése; a többit a lejátszók maguk veszik figyelembe.</summary>
        public static void Apply() => AudioListener.volume = isMuted ? 0f : Get(AudioChannel.Master);

        public static string Key(AudioChannel channel) => $"{Profiles.Root}.Volume.{channel}";
    }
}

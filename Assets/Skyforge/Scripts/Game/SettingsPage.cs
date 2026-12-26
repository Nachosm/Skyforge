using System;
using System.Collections.Generic;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A hangerők menüoldala; a főmenü és a szünet is ezt használja.</summary>
    public static class SettingsPage
    {
        public const string Title = "Beállítások";

        private const int StepsToFull = 10;

        public static void Open(MenuView menu, SoundPlayer sounds, Action onBack) => menu.Open(
            Title,
            new List<MenuItem>
            {
                Volume("Fő hangerő", AudioChannel.Master, sounds),
                Volume("Zene", AudioChannel.Music, sounds),
                Volume("Effektek", AudioChannel.Effects, sounds),
                Volume("Kapitány", AudioChannel.Voice, sounds),
                new MenuItem { Label = () => "Vissza", Select = onBack }
            },
            onBack);

        private static MenuItem Volume(string name, AudioChannel channel, SoundPlayer sounds) => new MenuItem
        {
            Label = () => name,
            Value = () => $"-  {Mathf.RoundToInt(AudioLevels.Get(channel) * 100f)}%  +",
            Detail = () => "Bal / jobb nyíl vagy kattintás a - és + jelre",
            Adjust = direction =>
            {
                int step = Mathf.RoundToInt(AudioLevels.Get(channel) * StepsToFull) + direction;
                AudioLevels.Set(channel, (float)step / StepsToFull);
                if (channel == AudioChannel.Voice)
                {
                    sounds.PlayVoiceSample();
                }
            }
        };
    }
}

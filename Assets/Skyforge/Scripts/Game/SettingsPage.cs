using System;
using System.Collections.Generic;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>A hangerők és a nyelv menüoldala; a főmenü és a szünet is ezt használja.</summary>
    public static class SettingsPage
    {
        public static string Title => Localization.Text("Settings", "Beállítások");

        private const int StepsToFull = 10;

        public static void Open(MenuView menu, SoundPlayer sounds, Action onBack) => menu.Open(
            () => Title,
            new List<MenuItem>
            {
                Volume("Master", "Fő hangerő", AudioChannel.Master, sounds),
                Volume("Music", "Zene", AudioChannel.Music, sounds),
                Volume("Effects", "Effektek", AudioChannel.Effects, sounds),
                Volume("Captain", "Kapitány", AudioChannel.Voice, sounds),
                LanguageChoice(),
                new MenuItem { Label = () => Localization.Text("Back", "Vissza"), Select = onBack }
            },
            onBack);

        private static MenuItem LanguageChoice() => new MenuItem
        {
            Label = () => Localization.Text("Language", "Nyelv"),
            Value = () => Localization.Text("<  English  >", "<  Magyar  >"),
            Detail = () => Localization.Text(
                "Left / right arrow or click to change", "Bal / jobb nyíl vagy kattintás a váltáshoz"),

            // Két nyelv van, ezért mindkét irány a másikra vált.
            Adjust = _ => Localization.Current =
                Localization.Current == Language.English ? Language.Hungarian : Language.English
        };

        private static MenuItem Volume(string english, string hungarian, AudioChannel channel, SoundPlayer sounds) => new MenuItem
        {
            Label = () => Localization.Text(english, hungarian),
            Value = () => $"-  {Mathf.RoundToInt(AudioLevels.Get(channel) * 100f)}%  +",
            Detail = () => Localization.Text(
                "Left / right arrow, or click - and +", "Bal / jobb nyíl vagy kattintás a - és + jelre"),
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

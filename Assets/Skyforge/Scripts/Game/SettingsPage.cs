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

        public static void Open(MenuView menu, Action onBack) => menu.Open(
            Title,
            new List<MenuItem>
            {
                Volume("Fő hangerő", AudioChannel.Master),
                Volume("Zene", AudioChannel.Music),
                Volume("Effektek", AudioChannel.Effects),
                Volume("Kapitány", AudioChannel.Voice),
                new MenuItem { Label = () => "Vissza", Select = onBack }
            },
            onBack);

        private static MenuItem Volume(string name, AudioChannel channel) => new MenuItem
        {
            Label = () => $"{name}:  -  {Mathf.RoundToInt(AudioLevels.Get(channel) * 100f)}%  +",
            Detail = () => "Bal / jobb nyíl: halkabb / hangosabb",
            Adjust = direction =>
            {
                int step = Mathf.RoundToInt(AudioLevels.Get(channel) * StepsToFull) + direction;
                AudioLevels.Set(channel, (float)step / StepsToFull);
            }
        };
    }
}

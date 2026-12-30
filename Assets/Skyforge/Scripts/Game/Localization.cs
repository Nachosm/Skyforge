using System;
using UnityEngine;

namespace Skyforge.Game
{
    public enum Language
    {
        English,
        Hungarian
    }

    /// <summary>A mentett nyelv; alapértelmezés szerint angol.</summary>
    public static class Localization
    {
        public static string Key => $"{Profiles.Root}.Language";

        /// <summary>A nyelv megváltozott; az egyszer kiírt feliratokat frissíteni kell.</summary>
        public static event Action Changed;

        public static Language Current
        {
            get => (Language)PlayerPrefs.GetInt(Key, (int)Language.English);
            set
            {
                PlayerPrefs.SetInt(Key, (int)value);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        public static string Text(string english, string hungarian) =>
            Current == Language.Hungarian ? hungarian : english;
    }

    /// <summary>Az Inspectorban szerkeszthető kétnyelvű szöveg.</summary>
    [Serializable]
    public struct LocalizedText
    {
        [SerializeField, TextArea] private string english;
        [SerializeField, TextArea] private string hungarian;

        public string Text => Localization.Text(english, hungarian);
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Skyforge.Game
{
    /// <summary>A kiválasztott pálya és a mentett haladás; a jelenetek között is megmarad.</summary>
    public static class GameSession
    {
        public const string MenuScene = "Menu";
        public const string BattleScene = "Battle";
        public const string IntroScene = "Intro";

        // A prológus nem számozott pálya, ezért a pályák sorszámain kívül van.
        private const int PrologueIndex = -1;

        private const char LoadoutSeparator = ',';

        // A pályák sorrendje megváltozott; a mentett haladás az eredeti sorszámukhoz tartozik.
        private static readonly int[] SavedIndices = 
        {
            0, 1, 4, 2, 3, 5, 6, 7,
            16, 17, 18, 19, 20, 21, 22, 23,
            8, 10, 11, 12, 13, 14, 15, 9,
            24, 25, 26, 27, 28, 29, 30, 31,
            32, 33, 34, 35, 36, 37, 38, 39
        };

        /// <summary>A kiválasztott pálya sorszáma, 0-tól; a prológusnál negatív.</summary>
        public static int LevelIndex { get; set; }

        public static bool IsPrologue => LevelIndex == PrologueIndex;

        /// <summary>
        /// Végigjátszották-e már a prológust. Minden profilra közös: a játék csak addig indul vele.
        /// </summary>
        public static bool IsPrologueFinished
        {
            get => PlayerPrefs.GetInt(PrologueKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(PrologueKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        private static string PrologueKey => $"{Profiles.Root}.PrologueFinished";

        private static int? pendingLoadout;

        /// <summary>
        /// Egyszer adja vissza, melyik pálya eszközválasztójával nyíljon a menü; null, ha a főmenüvel.
        /// </summary>
        public static int? TakePendingLoadout()
        {
            int? result = pendingLoadout;
            pendingLoadout = null;
            return result;
        }

        /// <summary>Ennyi pálya haladása menthető.</summary>
        public static int MaxLevels => SavedIndices.Length;

        public static bool IsCompleted(int levelIndex) => IsCompleted(levelIndex, Profiles.Current);

        public static bool IsCompleted(int levelIndex, int profile) =>
            PlayerPrefs.GetInt(CompletedKey(levelIndex, profile), 0) == 1;

        /// <summary>Az első pálya mindig játszható, a többi az előző teljesítése után.</summary>
        public static bool IsUnlocked(int levelIndex) =>
            levelIndex == 0 || IsCompleted(levelIndex - 1) || IsCompleted(levelIndex);

        public static void SetCompleted(int levelIndex, bool completed)
        {
            PlayerPrefs.SetInt(CompletedKey(levelIndex, Profiles.Current), completed ? 1 : 0);
            PlayerPrefs.Save();
        }

        /// <summary>Törli a profil teljesített pályáit és mentett készleteit.</summary>
        public static void DeleteProgress(int profile)
        {
            for (int level = 0; level < MaxLevels; level++)
            {
                PlayerPrefs.DeleteKey(CompletedKey(level, profile));
                PlayerPrefs.DeleteKey(LoadoutKey(level, profile));
            }
        }

        public static void StartLevel(int levelIndex)
        {
            pendingLoadout = null;
            LevelIndex = levelIndex;
            Load(BattleScene);
        }

        /// <summary>A pályára mentett alkatrészek azonosítói; üres, ha nincs mentés.</summary>
        public static string[] GetLoadout(int levelIndex) => PlayerPrefs
            .GetString(LoadoutKey(levelIndex, Profiles.Current), string.Empty)
            .Split(new[] { LoadoutSeparator }, StringSplitOptions.RemoveEmptyEntries);

        public static void SetLoadout(int levelIndex, IEnumerable<string> partIds)
        {
            PlayerPrefs.SetString(
                LoadoutKey(levelIndex, Profiles.Current), string.Join(LoadoutSeparator.ToString(), partIds));
            PlayerPrefs.Save();
        }

        /// <summary>A bevezető film, utána a gyakorlópálya.</summary>
        public static void OpenPrologue()
        {
            pendingLoadout = null;
            Load(IntroScene);
        }

        public static void StartPrologue() => StartLevel(PrologueIndex);

        public static void OpenMenu()
        {
            pendingLoadout = null;
            Load(MenuScene);
        }

        /// <summary>A menüt a pálya eszközválasztójával nyitja meg.</summary>
        public static void OpenLoadout(int levelIndex)
        {
            pendingLoadout = levelIndex;
            Load(MenuScene);
        }

        private static void Load(string scene)
        {
            // A szünet menüjéből is ide jutunk, ilyenkor az idő áll.
            Time.timeScale = 1f;
            SceneManager.LoadScene(scene);
        }

        private static string LoadoutKey(int levelIndex, int profile) =>
            $"{Profiles.Prefix(profile)}.Level{SavedIndices[levelIndex]}.Loadout";

        private static string CompletedKey(int levelIndex, int profile) =>
            $"{Profiles.Prefix(profile)}.Level{SavedIndices[levelIndex]}.Completed";
    }
}

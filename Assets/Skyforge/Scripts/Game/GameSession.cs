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

        private const char LoadoutSeparator = ',';

        // A pályák sorrendje megváltozott; a mentett haladás az eredeti sorszámukhoz tartozik.
        private static readonly int[] SavedIndices = { 0, 1, 4, 2, 3, 5, 6, 7 };

        /// <summary>A kiválasztott pálya sorszáma, 0-tól.</summary>
        public static int LevelIndex { get; set; }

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

        public static bool IsCompleted(int levelIndex) => PlayerPrefs.GetInt(CompletedKey(levelIndex), 0) == 1;

        public static void SetCompleted(int levelIndex, bool completed)
        {
            PlayerPrefs.SetInt(CompletedKey(levelIndex), completed ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static void StartLevel(int levelIndex)
        {
            pendingLoadout = null;
            LevelIndex = levelIndex;
            Load(BattleScene);
        }

        /// <summary>A pályára mentett alkatrészek azonosítói; üres, ha nincs mentés.</summary>
        public static string[] GetLoadout(int levelIndex) => PlayerPrefs.GetString(LoadoutKey(levelIndex), string.Empty)
            .Split(new[] { LoadoutSeparator }, StringSplitOptions.RemoveEmptyEntries);

        public static void SetLoadout(int levelIndex, IEnumerable<string> partIds)
        {
            PlayerPrefs.SetString(LoadoutKey(levelIndex), string.Join(LoadoutSeparator.ToString(), partIds));
            PlayerPrefs.Save();
        }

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

        private static string LoadoutKey(int levelIndex) => $"Skyforge.Level{SavedIndices[levelIndex]}.Loadout";

        private static string CompletedKey(int levelIndex) => $"Skyforge.Level{SavedIndices[levelIndex]}.Completed";
    }
}

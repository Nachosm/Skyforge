using UnityEngine;
using UnityEngine.SceneManagement;

namespace Skyforge.Game
{
    /// <summary>A kiválasztott pálya és a mentett haladás; a jelenetek között is megmarad.</summary>
    public static class GameSession
    {
        public const string MenuScene = "Menu";
        public const string BattleScene = "Battle";

        // A pályák sorrendje megváltozott; a mentett haladás az eredeti sorszámukhoz tartozik.
        private static readonly int[] SavedIndices = { 0, 1, 4, 2, 3 };

        /// <summary>A kiválasztott pálya sorszáma, 0-tól.</summary>
        public static int LevelIndex { get; set; }

        public static bool IsCompleted(int levelIndex) => PlayerPrefs.GetInt(CompletedKey(levelIndex), 0) == 1;

        public static void SetCompleted(int levelIndex, bool completed)
        {
            PlayerPrefs.SetInt(CompletedKey(levelIndex), completed ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static void StartLevel(int levelIndex)
        {
            LevelIndex = levelIndex;
            Load(BattleScene);
        }

        public static void OpenMenu() => Load(MenuScene);

        private static void Load(string scene)
        {
            // A szünet menüjéből is ide jutunk, ilyenkor az idő áll.
            Time.timeScale = 1f;
            SceneManager.LoadScene(scene);
        }

        private static string CompletedKey(int levelIndex) => $"Skyforge.Level{SavedIndices[levelIndex]}.Completed";
    }
}

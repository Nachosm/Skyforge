using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>Összetartozó pályák; a következő fejezet akkor nyílik meg, ha ez végig teljesítve van.</summary>
    [Serializable]
    public class Chapter
    {
        [SerializeField] private LocalizedText displayName;
        [SerializeField] private LocalizedText description;
        [Tooltip("A fejezet bolygója vagy örvénye a fejezetválasztóban.")]
        [SerializeField] private Material mapIcon;
        [SerializeField] private LevelDefinition[] levels;

        public string DisplayName => displayName.Text;
        public string Description => description.Text;
        public Material MapIcon => mapIcon;
        public IReadOnlyList<LevelDefinition> Levels => levels;
    }

    /// <summary>A játék pályái fejezetenként. A pályák sorszáma a fejezeteken át folyamatos.</summary>
    [CreateAssetMenu(menuName = "Skyforge/Level List", fileName = "LevelList")]
    public class LevelList : ScriptableObject
    {
        [SerializeField] private Chapter[] chapters;

        public IReadOnlyList<Chapter> Chapters => chapters;
        public IReadOnlyList<LevelDefinition> Levels => chapters.SelectMany(chapter => chapter.Levels).ToArray();

        /// <summary>A fejezet első pályájának sorszáma.</summary>
        public int FirstLevelOf(int chapterIndex) => chapters.Take(chapterIndex).Sum(chapter => chapter.Levels.Count);

        /// <summary>A pálya fejezete.</summary>
        public int ChapterOf(int levelIndex) =>
            Enumerable.Range(0, chapters.Length).Last(chapter => FirstLevelOf(chapter) <= levelIndex);

        public bool IsLastOfChapter(int levelIndex)
        {
            int chapter = ChapterOf(levelIndex);
            return levelIndex == FirstLevelOf(chapter) + chapters[chapter].Levels.Count - 1;
        }

        /// <summary>Az elejétől végigvitt fejezetek száma a jelenlegi profilban; ez oldja fel az új eszközöket.</summary>
        public int CountFinishedChapters() => Enumerable.Range(0, chapters.Length)
            .TakeWhile(chapter => GameSession.IsCompleted(FirstLevelOf(chapter) + chapters[chapter].Levels.Count - 1))
            .Count();
    }
}

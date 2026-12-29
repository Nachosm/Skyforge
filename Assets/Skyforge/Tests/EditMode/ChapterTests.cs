using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Skyforge.Game;
using UnityEditor;

namespace Skyforge.Tests
{
    public class ChapterTests
    {
        private static LevelList Levels() => AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset");

        private static PartDefinition[] UnlockedParts() => AssetDatabase
            .LoadAssetAtPath<PartCollection>("Assets/Skyforge/Data/AllParts.asset").Parts
            .Where(part => part.RequiredChapters > 0).ToArray();

        [Test]
        public void FirstChapterHasGround_SecondIsTheWormhole()
        {
            LevelList list = Levels();
            Assert.That(list.Chapters.Select(chapter => chapter.Levels.Count), Is.EqualTo(new[] { 8, 8 }));
            Assert.That(list.Chapters[0].Levels.All(level => level.HasGround));
            Assert.That(list.Chapters[1].Levels.Any(level => level.HasGround), Is.False);
            Assert.That(list.Levels, Is.Unique);
            Assert.That(list.Levels.Count, Is.EqualTo(GameSession.MaxLevels), "minden pálya haladása menthető");
            Assert.That(list.Chapters.Select(chapter => chapter.DisplayName), Is.Unique.And.All.Not.Empty);
            Assert.That(list.Chapters.Select(chapter => chapter.Description), Is.All.Not.Empty);
        }

        [Test]
        public void EveryDestination_HasItsPictureAndIcon()
        {
            LevelList list = Levels();
            Assert.That(list.Levels.Select(level => level.Picture), Is.Unique.And.All.Not.Null);
            Assert.That(list.Levels.Select(level => level.MapIcon), Is.Unique.And.All.Not.Null);
            Assert.That(list.Chapters.Select(chapter => chapter.MapIcon), Is.Unique.And.All.Not.Null);
        }

        [Test]
        public void LevelNumbers_RunThroughTheChapters()
        {
            LevelList list = Levels();
            Assert.That(list.FirstLevelOf(0), Is.EqualTo(0));
            Assert.That(list.FirstLevelOf(1), Is.EqualTo(8));
            Assert.That(new[] { 0, 7, 8, 15 }.Select(list.ChapterOf), Is.EqualTo(new[] { 0, 0, 1, 1 }));
            Assert.That(Enumerable.Range(0, 16).Where(list.IsLastOfChapter), Is.EqualTo(new[] { 7, 15 }));
        }

        [Test]
        public void FinishingTheLastLevelOfAChapter_CountsAsFinished()
        {
            string root = Profiles.Root;
            Profiles.Root = "SkyforgeChapterTest";
            try
            {
                Profiles.Delete(Profiles.Current);
                Assert.That(Levels().CountFinishedChapters(), Is.EqualTo(0));
                GameSession.SetCompleted(6, true);
                Assert.That(Levels().CountFinishedChapters(), Is.EqualTo(0));
                GameSession.SetCompleted(7, true);
                Assert.That(Levels().CountFinishedChapters(), Is.EqualTo(1));
                GameSession.SetCompleted(15, true);
                Assert.That(Levels().CountFinishedChapters(), Is.EqualTo(2));
            }
            finally
            {
                Profiles.Delete(Profiles.Current);
                Profiles.Root = root;
            }
        }

        [Test]
        public void UnlockedParts_BelongToTheSecondChapterAndHaveBlueprints()
        {
            PartDefinition[] unlocked = UnlockedParts();
            Assert.That(unlocked.Length, Is.EqualTo(6));
            Assert.That(unlocked.Select(part => part.RequiredChapters), Is.All.EqualTo(1));

            LevelList list = Levels();
            Assert.That(list.Chapters[0].Levels.SelectMany(level => level.Parts).Intersect(unlocked), Is.Empty);
            HashSet<PartDefinition> inBlueprints = list.Chapters[1].Levels
                .SelectMany(level => level.Blueprints).SelectMany(blueprint => blueprint.GetParts().Values).ToHashSet();
            Assert.That(unlocked.All(inBlueprints.Contains), "minden új eszközhöz van tervrajz");
            foreach (LevelDefinition level in list.Chapters[1].Levels.Skip(1))
            {
                Assert.That(
                    level.Blueprints.All(blueprint => blueprint.GetParts().Values.Intersect(unlocked).Any()), level.name);
            }
        }
    }
}

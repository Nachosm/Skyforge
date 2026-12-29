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
        public void Chapters_GoFromTheGroundThroughTheStationsToTheWormhole()
        {
            LevelList list = Levels();
            Assert.That(list.Chapters.Select(chapter => chapter.Levels.Count), Is.EqualTo(new[] { 8, 8, 8 }));
            Assert.That(list.Chapters[0].Levels.All(level => level.HasGround));
            Assert.That(list.Chapters[1].Levels.Select(level => level.HasGround), Has.Member(true).And.Member(false));
            Assert.That(list.Chapters[2].Levels.Any(level => level.HasGround), Is.False);
            Assert.That(
                list.Chapters.Select(chapter => chapter.Levels.Select(level => level.Scenery).Distinct().Single()),
                Is.EqualTo(new[] { Scenery.Planet, Scenery.Station, Scenery.Wormhole }));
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
            Assert.That(new[] { 0, 7, 8, 15, 16, 23 }.Select(list.ChapterOf), Is.EqualTo(new[] { 0, 0, 1, 1, 2, 2 }));
            Assert.That(Enumerable.Range(0, 24).Where(list.IsLastOfChapter), Is.EqualTo(new[] { 7, 15, 23 }));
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
        public void UnlockedParts_BelongToTheirChapterAndHaveBlueprints()
        {
            LevelList list = Levels();
            for (int chapter = 1; chapter < list.Chapters.Count; chapter++)
            {
                PartDefinition[] unlocked = UnlockedParts().Where(part => part.RequiredChapters == chapter).ToArray();
                Assert.That(unlocked, Is.Not.Empty);
                Assert.That(
                    list.Chapters.Take(chapter).SelectMany(earlier => earlier.Levels).SelectMany(level => level.Parts).Intersect(unlocked),
                    Is.Empty, "korábbi fejezet nem ajánlhatja");
                HashSet<PartDefinition> inBlueprints = list.Chapters[chapter].Levels
                    .SelectMany(level => level.Blueprints).SelectMany(blueprint => blueprint.GetParts().Values).ToHashSet();
                Assert.That(unlocked.All(inBlueprints.Contains), "minden új eszközhöz van tervrajz");
                foreach (LevelDefinition level in list.Chapters[chapter].Levels.Skip(1))
                {
                    Assert.That(
                        level.Blueprints.All(blueprint => blueprint.GetParts().Values.Intersect(unlocked).Any()), level.name);
                }
            }
        }

        [Test]
        public void PartsOfAChapter_StayAvailableLater()
        {
            LevelList list = Levels();
            PartDefinition[] station = UnlockedParts().Where(part => part.RequiredChapters == 1).ToArray();
            LevelDefinition wormhole = list.Chapters[2].Levels[1];
            Assert.That(station.Count(wormhole.Allows), Is.EqualTo(station.Count(part => part.Type != Core.PartType.Wheel)));
            Assert.That(station.Any(part => part.Stats.Trait == Core.PartTrait.Stabilizer && wormhole.Allows(part)));
        }
    }
}

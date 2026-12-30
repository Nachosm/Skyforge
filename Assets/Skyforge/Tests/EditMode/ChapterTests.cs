using System.Linq;
using NUnit.Framework;
using Skyforge.Game;
using UnityEditor;

namespace Skyforge.Tests
{
    public class ChapterTests
    {
        private static LevelList Levels() => AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset");

        [Test]
        public void Chapters_GoFromTheGroundThroughTheStationsToTheWormhole()
        {
            LevelList list = Levels();
            Assert.That(list.Chapters.Select(chapter => chapter.Levels.Count), Is.EqualTo(new[] { 8, 8, 8, 8, 8 }));
            Assert.That(list.Chapters[0].Levels.All(level => level.HasGround));
            Assert.That(list.Chapters[1].Levels.Select(level => level.HasGround), Has.Member(true).And.Member(false));
            Assert.That(list.Chapters.Skip(2).Take(2).SelectMany(chapter => chapter.Levels).Any(level => level.HasGround), Is.False);
            Assert.That(list.Chapters[4].Levels.Select(level => level.HasGround), Has.Member(true).And.Member(false));
            Assert.That(
                list.Chapters.Select(chapter => chapter.Levels.Select(level => level.Scenery).Distinct().Single()),
                Is.EqualTo(new[] { Scenery.Planet, Scenery.Station, Scenery.Wormhole, Scenery.Magic, Scenery.City }));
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
        public void Story_IsToldFromLevelToLevel()
        {
            LevelList list = Levels();
            Assert.That(list.Levels.Select(level => level.IntroLine), Is.Unique, "minden pályának saját nyitómondata van");
            Assert.That(list.Levels[7].VictoryLine, Is.EqualTo(CaptainLine.PartnerFound));
            Assert.That(list.Levels[15].VictoryLine, Is.EqualTo(CaptainLine.BlockadeBroken));
            Assert.That(list.Levels[39].VictoryLine, Is.EqualTo(CaptainLine.BaronCaught));
            Assert.That(new[] { 7, 15, 31, 39 }.Select(index => list.Levels[index].Epilogue), Is.All.Not.Empty);
        }

        [Test]
        public void LevelNumbers_RunThroughTheChapters()
        {
            LevelList list = Levels();
            Assert.That(list.FirstLevelOf(0), Is.EqualTo(0));
            Assert.That(list.FirstLevelOf(1), Is.EqualTo(8));
            Assert.That(new[] { 0, 7, 8, 15, 16, 23 }.Select(list.ChapterOf), Is.EqualTo(new[] { 0, 0, 1, 1, 2, 2 }));
            Assert.That(Enumerable.Range(0, 40).Where(list.IsLastOfChapter), Is.EqualTo(new[] { 7, 15, 23, 31, 39 }));
        }
    }
}

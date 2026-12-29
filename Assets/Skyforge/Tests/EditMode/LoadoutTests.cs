using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEditor;

namespace Skyforge.Tests
{
    public class LoadoutTests
    {
        private static PartCollection Collection() =>
            AssetDatabase.LoadAssetAtPath<PartCollection>("Assets/Skyforge/Data/AllParts.asset");

        private static LevelDefinition Level() =>
            AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Levels[0];

        [Test]
        public void Collection_HoldsEveryPartOnce()
        {
            int partCount = AssetDatabase.FindAssets("t:PartDefinition", new[] { "Assets/Skyforge/Data/Parts" }).Length;
            Assert.That(Collection().Parts, Is.Unique.And.All.Not.Null);
            Assert.That(Collection().Parts.Count, Is.EqualTo(partCount));
        }

        [Test]
        public void Toggle_AddsAndRemovesButNeverTooMany()
        {
            var loadout = new Loadout(Level().Parts);
            PartDefinition other = Collection().Parts.First(part => !Level().Parts.Contains(part));
            Assert.That(loadout.Toggle(other), Is.False, "tele van");
            Assert.That(loadout.Toggle(Level().Parts[0]));
            Assert.That(loadout.Problem, Is.EqualTo(LoadoutProblem.TooFew));
            Assert.That(loadout.Toggle(other));
            Assert.That(loadout.Problem, Is.EqualTo(LoadoutProblem.None));

            loadout.Reset(Level().Parts);
            Assert.That(loadout.Parts, Is.EqualTo(Level().Parts));
        }

        [Test]
        public void SavedWheels_AreIgnoredWithoutGround()
        {
            LevelDefinition level = AssetDatabase
                .LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Levels.First(candidate => !candidate.HasGround);
            string[] original = GameSession.GetLoadout(8);
            try
            {
                PartDefinition wheel = Collection().Parts.First(part => part.Type == PartType.Wheel);
                Assert.That(level.Allows(wheel), Is.False);
                GameSession.SetLoadout(8, level.Parts.Skip(1).Append(wheel).Select(part => part.VisualId));
                Assert.That(Collection().GetLoadout(8, level, 1), Is.EqualTo(level.Parts));
            }
            finally
            {
                GameSession.SetLoadout(8, original);
            }
        }

        [Test]
        public void LockedParts_CannotBeTakenBeforeTheirChapter()
        {
            string[] original = GameSession.GetLoadout(0);
            try
            {
                PartDefinition locked = Collection().Parts.First(part => part.RequiredChapters == 1);
                PartDefinition[] chosen = Level().Parts.Skip(1).Append(locked).ToArray();
                GameSession.SetLoadout(0, chosen.Select(part => part.VisualId));
                Assert.That(Collection().GetLoadout(0, Level(), 0), Is.EqualTo(Level().Parts));
                Assert.That(Collection().GetLoadout(0, Level(), 1), Is.EqualTo(chosen));
            }
            finally
            {
                GameSession.SetLoadout(0, original);
            }
        }

        [Test]
        public void LoadoutWithoutEngines_IsNotUsable()
        {
            PartDefinition[] passive = Collection().Parts
                .Where(part => part.Type == PartType.Drill || part.Type == PartType.Armor)
                .Take(Loadout.Size).ToArray();
            Assume.That(passive.Length, Is.GreaterThan(1));
            PartDefinition[] seven = Enumerable.Range(0, Loadout.Size).Select(i => passive[i % passive.Length]).ToArray();
            Assert.That(new Loadout(seven).Problem, Is.EqualTo(LoadoutProblem.NothingMoves));
        }

        [Test]
        public void SavedLoadout_IsUsedOnlyWhileItIsValid()
        {
            string[] original = GameSession.GetLoadout(0);
            try
            {
                string[] chosen = Collection().Parts.Reverse().Where(part => part.RequiredChapters == 0).Take(Loadout.Size).Select(part => part.VisualId).ToArray();
                GameSession.SetLoadout(0, chosen);
                Assert.That(Collection().GetLoadout(0, Level(), 1).Select(part => part.VisualId), Is.EqualTo(chosen));

                GameSession.SetLoadout(0, chosen.Skip(1).Append("removed_part"));
                Assert.That(Collection().GetLoadout(0, Level(), 1), Is.EqualTo(Level().Parts));
                GameSession.SetLoadout(0, new string[0]);
                Assert.That(Collection().GetLoadout(0, Level(), 1), Is.EqualTo(Level().Parts));
            }
            finally
            {
                GameSession.SetLoadout(0, original);
            }
        }
    }
}

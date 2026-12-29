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
                Assert.That(Collection().GetLoadout(8, level), Is.EqualTo(level.Parts));
            }
            finally
            {
                GameSession.SetLoadout(8, original);
            }
        }

        [Test]
        public void OutdatedAndFutureParts_CannotBeTaken()
        {
            string[] original = GameSession.GetLoadout(1);
            LevelDefinition second = AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Levels[1];
            try
            {
                PartDefinition future = Collection().Parts.First(part => part.UnlockLevel == 3);
                PartDefinition outdated = Collection().Parts.First(part => part.Upgrade != null && part.Upgrade.UnlockLevel == 2);
                foreach (PartDefinition wrong in new[] { future, outdated })
                {
                    GameSession.SetLoadout(1, second.Parts.Skip(1).Append(wrong).Select(part => part.VisualId));
                    Assert.That(Collection().GetLoadout(1, second), Is.EqualTo(second.Parts), wrong.name);
                }
            }
            finally
            {
                GameSession.SetLoadout(1, original);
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
                string[] chosen = Collection().GetAvailable(0, Level()).Reverse().Take(Loadout.Size).Select(part => part.VisualId).ToArray();
                GameSession.SetLoadout(0, chosen);
                Assert.That(Collection().GetLoadout(0, Level()).Select(part => part.VisualId), Is.EqualTo(chosen));

                GameSession.SetLoadout(0, chosen.Skip(1).Append("removed_part"));
                Assert.That(Collection().GetLoadout(0, Level()), Is.EqualTo(Level().Parts));
                GameSession.SetLoadout(0, new string[0]);
                Assert.That(Collection().GetLoadout(0, Level()), Is.EqualTo(Level().Parts));
            }
            finally
            {
                GameSession.SetLoadout(0, original);
            }
        }
    }
}

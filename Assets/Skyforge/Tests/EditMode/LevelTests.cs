using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEditor;

namespace Skyforge.Tests
{
    public class LevelTests
    {
        private static LevelDefinition[] Levels() =>
            AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Levels.ToArray();

        private static Structure[] StructuresOf(LevelDefinition level) => level.Plan.Waves
            .SelectMany(wave => wave.Enemies)
            .Select(design => design.CreateStructure())
            .ToArray();

        private static int RowsOf(Structure structure) => structure.HighestRow - structure.LowestRow + 1;

        [Test]
        public void FiveLevels_HaveTheirWavesNamesAndDescriptions()
        {
            Assert.That(Levels().Select(level => level.Plan.Waves.Count), Is.EqualTo(new[] { 6, 8, 8, 8, 8 }));
            Assert.That(Levels().Select(level => level.DisplayName), Is.Unique.And.All.Not.Empty);
            Assert.That(Levels().Select(level => level.Description), Is.All.Not.Empty);
        }

        [Test]
        public void LaterLevels_BringBiggerEnemies()
        {
            float[] averageMass = Levels().Select(level => StructuresOf(level).Average(s => s.TotalMass)).ToArray();
            int[] tallest = Levels().Select(level => StructuresOf(level).Max(RowsOf)).ToArray();
            Assert.That(averageMass.First(), Is.EqualTo(averageMass.Min()));
            Assert.That(averageMass.Last(), Is.EqualTo(averageMass.Max()));
            Assert.That(tallest.Last(), Is.EqualTo(tallest.Max()));
            Assert.That(tallest.First(), Is.GreaterThanOrEqualTo(3), "már az első pályán is van többszintes ellenfél");
            Assert.That(tallest.Last(), Is.GreaterThan(tallest.First()));
        }

        [Test]
        public void EveryLevel_HasItsOwnUsableSetOfParts()
        {
            foreach (LevelDefinition level in Levels())
            {
                Assert.That(level.Parts, Is.Unique.And.All.Not.Null, level.name);
                Assert.That(level.Parts.Count, Is.EqualTo(GameRules.BuildColumns), level.name);
                PartType[] types = level.Parts.Select(part => part.Type).ToArray();
                Assert.That(types, Is.SupersetOf(new[] { PartType.Wheel, PartType.Rocket, PartType.Drill }), level.name);
            }

            string[] sets = Levels()
                .Select(level => string.Join(",", level.Parts.Select(part => part.name).OrderBy(name => name))).ToArray();
            Assert.That(sets, Is.Unique);
        }

        [Test]
        public void EveryPart_IsAvailableSomewhere()
        {
            int partCount = AssetDatabase.FindAssets("t:PartDefinition", new[] { "Assets/Skyforge/Data/Parts" }).Length;
            Assert.That(Levels().SelectMany(level => level.Parts).Distinct().Count(), Is.EqualTo(partCount));
        }

        [Test]
        public void GroundEnemies_InOneWave_ArriveFasterFirst()
        {
            foreach (Wave<EnemyDesign> wave in Levels().SelectMany(level => level.Plan.Waves))
            {
                Assert.That(wave.Enemies, Is.Not.Empty.And.All.Not.Null);
                float[] speeds = wave.Enemies
                    .Select(design => design.CreateStructure())
                    .Where(structure => Lift.TargetHeight(structure) <= 0f)
                    .Select(structure => Drive.TargetSpeed(structure, true))
                    .ToArray();
                Assert.That(speeds, Is.Ordered.Descending);
            }
        }

        [Test]
        public void EveryLevel_SendsBothKindsOfPickups()
        {
            foreach (LevelDefinition level in Levels())
            {
                PickupType[] supplies = Enumerable.Range(0, level.Plan.Waves.Count)
                    .Select(wave => level.Plan.GetSupply(wave).type).ToArray();
                Assert.That(supplies, Is.SupersetOf(new[] { PickupType.Repair, PickupType.FastBuild }), level.name);
            }
        }

        [Test]
        public void Pace_StartsTwoAndAHalfTimesSlowerAndSpeedsUp()
        {
            LevelDefinition first = Levels().First();
            Assert.That(first.StartPace, Is.EqualTo(1f / 2.5f).Within(0.0001f));
            Assert.That(Levels().All(level => level.FinalPace > level.StartPace));

            Assert.That(GamePace.At(0f, 0.4f, 1f, 200f), Is.EqualTo(0.4f).Within(0.0001f));
            Assert.That(GamePace.At(100f, 0.4f, 1f, 200f), Is.EqualTo(0.7f).Within(0.0001f));
            Assert.That(GamePace.At(999f, 0.4f, 1f, 200f), Is.EqualTo(1f).Within(0.0001f));
        }
    }
}

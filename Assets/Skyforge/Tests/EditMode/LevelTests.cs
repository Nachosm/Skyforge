using System.Collections.Generic;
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
            .Select(order => order.Design.CreateStructure())
            .ToArray();

        private static int RowsOf(Structure structure) => structure.HighestRow - structure.LowestRow + 1;

        [Test]
        public void AllLevels_HaveTheirWavesNamesAndDescriptions()
        {
            Assert.That(Levels().Select(level => level.Plan.Waves.Count), Is.EqualTo(new[] { 6 }.Concat(Enumerable.Repeat(8, 31))));
            Assert.That(Levels().Select(level => level.DisplayName), Is.Unique.And.All.Not.Empty);
            Assert.That(Levels().Select(level => level.Description), Is.All.Not.Empty);
            Assert.That(Levels().Select(level => level.Advice), Is.All.Not.Empty);
        }

        [Test]
        public void LaterLevels_BringBiggerEnemies()
        {
            float[] averageMass = Levels().Select(level => StructuresOf(level).Average(s => s.TotalMass)).ToArray();
            int[] tallest = Levels().Select(level => StructuresOf(level).Max(RowsOf)).ToArray();
            Assert.That(averageMass.First(), Is.EqualTo(averageMass.Min()));
            Assert.That(averageMass.Skip(1), Is.All.GreaterThan(averageMass.First()));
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
                Assert.That(types, Is.SupersetOf(new[] { PartType.Rocket, PartType.Drill }), level.name);
                Assert.That(types.Contains(PartType.Wheel), Is.EqualTo(level.HasGround), level.name);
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
            foreach (Wave<EnemyOrder> wave in Levels().SelectMany(level => level.Plan.Waves))
            {
                Assert.That(wave.Enemies.Select(order => order.Design), Is.Not.Empty.And.All.Not.Null);
                float[] speeds = wave.Enemies
                    .Select(order => order.Design.CreateStructure())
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
        public void EnemiesOfEveryLevel_CarryEveryKindOfCargo()
        {
            var used = new HashSet<Cargo>();
            foreach (LevelDefinition level in Levels())
            {
                Cargo[] cargos = level.Plan.Waves.SelectMany(wave => wave.Enemies).Select(order => order.Cargo).ToArray();
                Assert.That(cargos.Any(cargo => cargo.IsReward()), level.name);
                Assert.That(cargos.Any(cargo => cargo > Cargo.SafeLanding), level.name);
                used.UnionWith(cargos);
            }

            Assert.That(used.Count, Is.EqualTo(System.Enum.GetValues(typeof(Cargo)).Length));
        }

        [Test]
        public void EveryLevel_HasItsOwnMusic()
        {
            foreach (LevelDefinition level in Levels())
            {
                Assert.That(level.Music.Count, Is.GreaterThanOrEqualTo(3), level.name);
                Assert.That(level.Music, Is.Unique.And.All.Not.Null, level.name);
            }

            LevelList list = AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset");
            foreach (Chapter chapter in list.Chapters)
            {
                Assert.That(chapter.Levels.Select(level => level.Music[0]), Is.Unique, chapter.DisplayName);
            }
        }

        [Test]
        public void Pace_GrowsInEqualStepsFromStageToStage()
        {
            Assert.That(GamePace.At(0, 3, 0.4f, 1f), Is.EqualTo(0.4f).Within(0.0001f));
            Assert.That(GamePace.At(1, 3, 0.4f, 1f), Is.EqualTo(0.7f).Within(0.0001f));
            Assert.That(GamePace.At(2, 3, 0.4f, 1f), Is.EqualTo(1f).Within(0.0001f));
            Assert.That(GamePace.At(0, 1, 0.4f, 1f), Is.EqualTo(0.4f), "szünet nélkül nincs gyorsulás");
        }

        [Test]
        public void LaterLevels_AreHarderAndFaster()
        {
            LevelDefinition[] levels = Levels();
            Assert.That(levels.All(level => level.FinalPace > level.StartPace));
            Assert.That(levels.Select(level => level.StartPace), Is.Ordered.Ascending);
            Assert.That(levels.Select(level => level.FinalPace), Is.Ordered.Ascending);
            Assert.That(levels.Select(level => level.Difficulty), Is.Ordered.Ascending);
            Assert.That(levels.Skip(3).All(level => level.Difficulty >= Difficulty.Hard));
            Assert.That(levels.Take(3).All(level => level.Difficulty < Difficulty.Hard));
        }
    }
}

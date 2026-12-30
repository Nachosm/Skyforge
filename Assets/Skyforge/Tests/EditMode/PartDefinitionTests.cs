using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEditor;
using UnityEngine;

namespace Skyforge.Tests
{
    // A konkrét értékek hangolhatók, ezért a tesztek csak a szabályokat rögzítik.
    public class PartDefinitionTests
    {
        private const string PartsFolder = "Assets/Skyforge/Data/Parts";

        private static PartDefinition[] LoadParts() =>
            AssetDatabase.FindAssets("t:PartDefinition", new[] { PartsFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<PartDefinition>)
                .ToArray();

        [TestCase(PartType.Wheel, 10)]
        [TestCase(PartType.Rocket, 19)]
        [TestCase(PartType.Drill, 20)]
        [TestCase(PartType.Saucer, 12)]
        [TestCase(PartType.Armor, 15)]
        public void EachType_HasItsVariants(PartType type, int expectedCount)
        {
            Assert.That(LoadParts().Count(part => part.Type == type), Is.EqualTo(expectedCount));
        }

        [Test]
        public void Parts_HaveDistinctStats()
        {
            Assert.That(LoadParts().Select(part => part.Stats), Is.Unique);
        }

        [Test]
        public void Parts_HaveUniqueNamesAndVisualIds()
        {
            PartDefinition[] parts = LoadParts();
            Assert.That(parts.Select(part => part.DisplayName), Is.Unique.And.All.Not.Empty);
            Assert.That(parts.Select(part => part.VisualId), Is.Unique.And.All.Not.Empty);
        }

        [Test]
        public void Parts_HaveValidStats()
        {
            foreach (PartDefinition part in LoadParts())
            {
                PartStats stats = part.Stats;
                Assert.That(stats.Mass, Is.GreaterThan(0f), part.name);
                Assert.That(stats.LoadCapacity, Is.GreaterThan(0f), part.name);
                Assert.That(stats.Durability, Is.GreaterThan(0f), part.name);
                Assert.That(stats.Cooldown, Is.GreaterThan(0f), part.name);
            }
        }

        [Test]
        public void Parts_FollowTheRulesOfTheirType()
        {
            foreach (PartDefinition part in LoadParts())
            {
                PartStats stats = part.Stats;
                bool isRocket = part.Type == PartType.Rocket;
                bool isPassive = part.Type == PartType.Drill || part.Type == PartType.Armor;
                Assert.That(stats.Weight < 0f, Is.EqualTo(isRocket), $"{part.name}: csak a rakéta emel");
                Assert.That(stats.Speed == 0f, Is.EqualTo(isPassive), $"{part.name}: csak a fúró és a páncél nem hajt");
            }
        }

        [Test]
        public void EditingTheAsset_ChangesEveryStat()
        {
            var part = ScriptableObject.CreateInstance<PartDefinition>();
            try
            {
                var data = new SerializedObject(part);
                data.FindProperty("type").intValue = (int)PartType.Rocket;
                data.FindProperty("weight").floatValue = -1f;
                data.FindProperty("mass").floatValue = 2f;
                data.FindProperty("speed").floatValue = 3f;
                data.FindProperty("attack").floatValue = 4f;
                data.FindProperty("loadCapacity").floatValue = 5f;
                data.FindProperty("durability").floatValue = 6f;
                data.FindProperty("cooldown").floatValue = 7f;
                data.ApplyModifiedPropertiesWithoutUndo();

                Assert.That(part.Stats, Is.EqualTo(new PartStats(PartType.Rocket, -1f, 2f, 3f, 4f, 5f, 6f, 7f)));
            }
            finally
            {
                Object.DestroyImmediate(part);
            }
        }
    }
}

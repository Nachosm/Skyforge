using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEditor;

namespace Skyforge.Tests
{
    /// <summary>Az alkatrészek fejlődési vonalai és pályánkénti megnyílása.</summary>
    public class UpgradeTests
    {
        private static LevelDefinition[] Levels() =>
            AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Levels.ToArray();

        private static PartCollection Collection() =>
            AssetDatabase.LoadAssetAtPath<PartCollection>("Assets/Skyforge/Data/AllParts.asset");

        [Test]
        public void Upgrades_AreOfTheSameTypeLaterAndNeverWeaker()
        {
            foreach (PartDefinition part in Collection().Parts.Where(part => part.Upgrade != null))
            {
                PartDefinition better = part.Upgrade;
                string label = $"{part.name} > {better.name}";
                Assert.That(better.Type, Is.EqualTo(part.Type), label);
                Assert.That(better.Toolkit, Is.EqualTo(part.Toolkit), label);
                Assert.That(better.UnlockLevel, Is.GreaterThan(part.UnlockLevel), label);
                Assert.That(better.Stats.Speed, Is.GreaterThanOrEqualTo(part.Stats.Speed), label);
                Assert.That(better.Stats.Attack, Is.GreaterThanOrEqualTo(part.Stats.Attack), label);
                Assert.That(better.Stats.Durability, Is.GreaterThanOrEqualTo(part.Stats.Durability), label);
                Assert.That(better.Stats.LoadCapacity, Is.GreaterThanOrEqualTo(part.Stats.LoadCapacity), label);
                Assert.That(better.Stats, Is.Not.EqualTo(part.Stats), label);
            }
        }

        [Test]
        public void EveryPart_HasAtMostOnePredecessor()
        {
            PartDefinition[] upgrades = Collection().Parts.Select(part => part.Upgrade).Where(part => part != null).ToArray();
            Assert.That(upgrades, Is.Unique);
            Assert.That(upgrades, Is.SubsetOf(Collection().Parts));
        }

        [Test]
        public void EveryLevel_BringsSomethingNew()
        {
            LevelDefinition[] levels = Levels();
            PartCollection collection = Collection();
            Assert.That(collection.GetNew(0, levels[0]), Is.Empty);
            Assert.That(collection.DescribeNew(0, levels[0]), Is.Empty);
            for (int i = 1; i < levels.Length; i++)
            {
                if (levels[i].Toolkit == Toolkit.Magic && levels[i - 1].Toolkit != Toolkit.Magic)
                {
                    Assert.That(collection.GetNew(i, levels[i]), Is.Empty, "új készletnél nincs mit kiemelni");
                    Assert.That(collection.DescribeNew(i, levels[i]), Is.Not.Empty);
                    continue;
                }

                IReadOnlyList<PartDefinition> news = collection.GetNew(i, levels[i]);
                Assert.That(news.Count, Is.InRange(1, 3), levels[i].name);
                Assert.That(news, Is.SubsetOf(collection.GetAvailable(i, levels[i])), levels[i].name);
                Assert.That(collection.DescribeNew(i, levels[i]), Does.Contain(news[0].DisplayName));

                // Az újdonságot rögtön ki is lehet próbálni egy tervrajzban.
                IEnumerable<PartDefinition> used = level(i).Blueprints.SelectMany(blueprint => blueprint.GetParts().Values);
                Assert.That(news.Intersect(used), Is.Not.Empty, levels[i].name);
            }

            LevelDefinition level(int index) => levels[index];
        }

        [Test]
        public void OnlyTheBestAvailableVersion_IsOfferedFromEveryLine()
        {
            LevelDefinition[] levels = Levels();
            PartCollection collection = Collection();
            for (int i = 0; i < levels.Length; i++)
            {
                IReadOnlyList<PartDefinition> available = collection.GetAvailable(i, levels[i]);
                Assert.That(available.Count, Is.InRange(Loadout.Size + 1, 14), levels[i].name);
                foreach (PartDefinition part in available)
                {
                    Assert.That(part.UnlockLevel, Is.LessThanOrEqualTo(i + 1), $"{levels[i].name}, {part.name}");
                    for (PartDefinition better = part.Upgrade; better != null; better = better.Upgrade)
                    {
                        Assert.That(available, Has.No.Member(better), $"{levels[i].name}, {part.name}");
                    }
                }
            }
        }

        [Test]
        public void RecommendedPartsAndBlueprints_AreAvailableOnTheirLevel()
        {
            LevelDefinition[] levels = Levels();
            for (int i = 0; i < levels.Length; i++)
            {
                IReadOnlyList<PartDefinition> available = Collection().GetAvailable(i, levels[i]);
                Assert.That(levels[i].Parts, Is.SubsetOf(available), levels[i].name);
                Assert.That(
                    levels[i].Blueprints.SelectMany(blueprint => blueprint.GetParts().Values).Distinct(), Is.SubsetOf(levels[i].Parts), levels[i].name);
            }
        }

        [Test]
        public void SpecialAbilities_ArriveWithTheirHazard()
        {
            LevelDefinition[] levels = Levels();
            for (int i = 0; i < levels.Length; i++)
            {
                PartTrait[] offered = Collection().GetAvailable(i, levels[i]).Select(part => part.Stats.Trait).ToArray();
                Assert.That(levels[i].HasLaserGates && !offered.Contains(PartTrait.Mirror), Is.False, levels[i].name);
                Assert.That(levels[i].GravityPull > 0 && !offered.Contains(PartTrait.Stabilizer), Is.False, levels[i].name);
                Assert.That(levels[i].HasSleepSpells && !offered.Contains(PartTrait.Awake), Is.False, levels[i].name);
            }
        }

        [Test]
        public void Versions_AreCountedAlongTheLine()
        {
            PartCollection collection = Collection();
            PartDefinition first = collection.Parts.First(part => collection.PredecessorOf(part) == null && part.Upgrade != null);
            Assert.That(collection.VersionOf(first), Is.EqualTo(1));
            Assert.That(collection.VersionOf(first.Upgrade), Is.EqualTo(2));
            Assert.That(collection.PredecessorOf(first.Upgrade), Is.EqualTo(first));
        }
    }
}

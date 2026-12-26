using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEditor;

namespace Skyforge.Tests
{
    public class BlueprintTests
    {
        private static Blueprint BlueprintOf(float speed, float attack, float durability, params string[] rows) =>
            new Blueprint(
                TestParts.Build(rows).Parts.ToDictionary(part => part.Cell, part => part.Stats.Type),
                speed, attack, durability);

        private static readonly Blueprint Ram = BlueprintOf(1f, 1.5f, 1f, "wwd");

        [TestCase("wwd", TestName = "Pontos másolat")]
        [TestCase("...wwd", TestName = "Máshol a rácson")]
        [TestCase("WwD", TestName = "Más méretű alkatrészekből")]
        public void CorrectBuild_Matches(string row)
        {
            Assert.That(Ram.Matches(TestParts.Build(row)));
        }

        [TestCase("dww", TestName = "Tükrözve")]
        [TestCase("wdw", TestName = "Rossz sorrendben")]
        [TestCase("wwr", TestName = "Rossz típusból")]
        [TestCase("ww", TestName = "Hiányzó alkatrésszel")]
        [TestCase("wwdd", TestName = "Fölösleges alkatrésszel")]
        public void WrongBuild_DoesNotMatch(string row)
        {
            Assert.That(Ram.Matches(TestParts.Build(row)), Is.False);
        }

        [Test]
        public void TwoRows_MustMatchInBothDirections()
        {
            Blueprint blueprint = BlueprintOf(1f, 1f, 1.5f, "d.", "ww");
            Assert.That(blueprint.Matches(TestParts.Build("d.", "ww")));
            Assert.That(blueprint.Matches(TestParts.Build(".d", "ww")), Is.False);
        }

        [Test]
        public void Upgrade_ChangesOnlyTheBonusStats()
        {
            Structure structure = TestParts.Build("d", "w");
            Structure upgraded = BlueprintOf(1.2f, 1.5f, 2f, "d", "w").Upgrade(structure);
            for (int i = 0; i < structure.Parts.Count; i++)
            {
                PartStats before = structure.Parts[i].Stats;
                Assert.That(upgraded.Parts[i].Cell, Is.EqualTo(structure.Parts[i].Cell));
                Assert.That(upgraded.Parts[i].Stats, Is.EqualTo(new PartStats(
                    before.Type, before.Weight, before.Mass, before.Speed * 1.2f, before.Attack * 1.5f,
                    before.LoadCapacity, before.Durability * 2f, before.Cooldown)));
                Assert.That(upgraded.Parts[i].Durability, Is.EqualTo(before.Durability * 2f));
            }
        }

        private static BlueprintDefinition[] Definitions() =>
            AssetDatabase.LoadAssetAtPath<BlueprintBook>("Assets/Skyforge/Data/BlueprintBook.asset").Blueprints.ToArray();

        [Test]
        public void Book_HasDistinctBlueprintsWithVisibleBonus()
        {
            BlueprintDefinition[] definitions = Definitions();
            Assert.That(definitions, Is.Not.Empty.And.All.Not.Null);
            Assert.That(definitions.Select(definition => definition.DisplayName), Is.Unique.And.All.Not.Empty);
            Assert.That(definitions.Select(definition => definition.DescribeBonus()), Is.All.Not.Empty);
        }

        [Test]
        public void OfferedBlueprints_CanBeBuiltOnTheirLevelAndWork()
        {
            var book = AssetDatabase.LoadAssetAtPath<BlueprintBook>("Assets/Skyforge/Data/BlueprintBook.asset");
            var levels = AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset");
            foreach (LevelDefinition level in levels.Levels)
            {
                IReadOnlyList<BlueprintDefinition> offered = book.BuildableFrom(level.Parts);
                Assert.That(offered.Count, Is.EqualTo(4), level.name);
                foreach (BlueprintDefinition definition in offered)
                {
                    AssertWorks(definition, level);
                }
            }
        }

        private static void AssertWorks(BlueprintDefinition definition, LevelDefinition level)
        {
            string label = $"{level.name}, {definition.name}";

            // Az építőrács szabályai szerint, alulról fölfelé, a pálya első megfelelő alkatrészeiből.
            var grid = new BuildGrid();
            foreach (KeyValuePair<GridCell, PartType> placed in
                definition.GetPattern().OrderBy(entry => entry.Key.Y).ThenBy(entry => entry.Key.X))
            {
                Assert.That(grid.LandingCell(placed.Key.X), Is.EqualTo(placed.Key), label);
                PartStats stats = level.Parts.First(part => part.Type == placed.Value).Stats;
                Assert.That(grid.TryDrop(placed.Key.X, stats), label);
            }

            Structure structure = grid.CreateStructure();
            Assert.That(Definitions().Single(other => other.Blueprint.Matches(structure)), Is.EqualTo(definition));

            var battle = new BattleSimulation();
            BattleUnit unit = BattleUnit.Drop(definition.Blueprint.Upgrade(structure));
            battle.Add(unit);
            for (int i = 0; i < 150; i++)
            {
                battle.Step();
            }

            Assert.That(battle.Units.Single(), Is.SameAs(unit), $"{label}: épen landol");
            Assert.That(unit.Speed, Is.GreaterThan(0f), label);
        }
    }
}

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

        private static LevelDefinition[] Levels() =>
            AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Levels.ToArray();

        [Test]
        public void EveryLevel_HasItsOwnGroundAndAirBlueprint_WithoutGroundBothFly()
        {
            foreach (LevelDefinition level in Levels())
            {
                Assert.That(level.Blueprints.Count, Is.EqualTo(2), level.name);
                bool[] flying = level.Blueprints
                    .Select(blueprint => Lift.TargetHeight(blueprint.CreateStructure()) > 0f).ToArray();
                Assert.That(flying, Is.EqualTo(new[] { !level.HasGround, true }), level.name);
            }

            BlueprintDefinition[] all = Levels().SelectMany(level => level.Blueprints).ToArray();
            Assert.That(all, Is.Unique.And.All.Not.Null);
            Assert.That(all.Select(definition => definition.DisplayName), Is.Unique.And.All.Not.Empty);
            Assert.That(all.Select(definition => definition.DescribeBonus()), Is.All.Not.Empty);
        }

        [Test]
        public void Blueprints_CanBeBuiltOnTheirLevelAndArriveUndamaged()
        {
            foreach (LevelDefinition level in Levels())
            {
                foreach (BlueprintDefinition definition in level.Blueprints)
                {
                    AssertWorks(definition, level);
                }
            }
        }

        [Test]
        public void Blueprints_StopMostEnemiesOfTheirLevel()
        {
            foreach (LevelDefinition level in Levels())
            {
                EnemyDesign[] enemies = level.Plan.Waves.SelectMany(wave => wave.Enemies)
                    .Select(order => order.Design)
                    .Where(design => !design.IsBoss) // a főellenség nem egyetlen jármű ellenfele
                    .Distinct().ToArray();
                int stopped = enemies.Count(enemy => level.Blueprints.Any(blueprint => Stops(blueprint, enemy, level.HasGround)));
                Assert.That((float)stopped / enemies.Length, Is.GreaterThanOrEqualTo(0.75f), level.name);
            }
        }

        /// <summary>Párbaj: igaz, ha az ellenfél tömegének legfeljebb a negyede jut át.</summary>
        private static bool Stops(BlueprintDefinition blueprint, EnemyDesign enemy, bool hasGround)
        {
            var battle = new BattleSimulation(null, hasGround);
            battle.Add(BattleUnit.Drop(blueprint.Blueprint.Upgrade(blueprint.CreateStructure())));
            battle.Add(BattleUnit.Arrive(enemy.CreateStructure()));
            for (int i = 0; i < 2500 && battle.Units.Any(unit => unit.Heading == Heading.Left); i++)
            {
                battle.Step();
            }

            float damage = Mothership.MaxHealth - battle.Mothership.Health;
            return damage <= enemy.CreateStructure().TotalMass / 4f;
        }

        private static void AssertWorks(BlueprintDefinition definition, LevelDefinition level)
        {
            string label = $"{level.name}, {definition.name}";

            // Az építőrács szabályai szerint, alulról fölfelé, a pálya alkatrészeiből.
            var grid = new BuildGrid();
            foreach (KeyValuePair<GridCell, PartDefinition> placed in
                definition.GetParts().OrderBy(entry => entry.Key.Y).ThenBy(entry => entry.Key.X))
            {
                Assert.That(level.Parts, Does.Contain(placed.Value), label);
                Assert.That(grid.LandingCell(placed.Key.X), Is.EqualTo(placed.Key), label);
                Assert.That(grid.TryDrop(placed.Key.X, placed.Value.Stats), label);
            }

            Structure structure = grid.CreateStructure();
            Assert.That(level.Blueprints.Single(other => other.Blueprint.Matches(structure)), Is.EqualTo(definition));

            var battle = new BattleSimulation(null, level.HasGround);
            BattleUnit unit = BattleUnit.Drop(definition.Blueprint.Upgrade(structure));
            battle.Add(unit);
            for (int i = 0; i < 150; i++)
            {
                battle.Step();
            }

            Assert.That(battle.Units.Single(), Is.SameAs(unit), $"{label}: épen landol");
            Assert.That(unit.Structure.Parts.All(part => part.Durability == part.Stats.Durability), label);
            Assert.That(unit.Speed, Is.GreaterThan(0f), label);
        }
    }
}

using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEditor;

namespace Skyforge.Tests
{
    public class PrologueLevelTests
    {
        private static LevelDefinition Prologue() =>
            AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Prologue;

        [Test]
        public void Prologue_IsNotANumberedLevel()
        {
            LevelList list = AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset");
            Assert.That(Prologue(), Is.Not.Null);
            Assert.That(list.Levels, Has.No.Member(Prologue()));
        }

        [Test]
        public void Blueprints_UseItsPartsOnTheTaughtAltitudes()
        {
            LevelDefinition level = Prologue();
            Assert.That(level.Parts.Count, Is.EqualTo(GameRules.BuildColumns));
            Assert.That(level.Blueprints.SelectMany(blueprint => blueprint.GetParts().Values).Distinct(), Is.SubsetOf(level.Parts));
            float[] heights = level.Blueprints.Select(blueprint => Lift.TargetHeight(blueprint.CreateStructure())).ToArray();
            Assert.That(heights, Is.EqualTo(new[] { 0f, 3f }), "a földön és a 4. szinten");
            float[] enemies = level.Plan.Waves.SelectMany(wave => wave.Enemies).Select(order => order.Design.FlightHeight).Distinct().ToArray();
            Assert.That(enemies, Is.EquivalentTo(heights));
        }

        [Test]
        public void EachBlueprint_BeatsItsTrainingEnemy()
        {
            LevelDefinition level = Prologue();
            foreach (EnemyDesign enemy in level.Plan.Waves.SelectMany(wave => wave.Enemies).Select(order => order.Design).Distinct())
            {
                BlueprintDefinition blueprint = level.Blueprints.Single(
                    candidate => Lift.TargetHeight(candidate.CreateStructure()) == enemy.FlightHeight);
                var battle = new BattleSimulation();
                battle.Add(BattleUnit.Drop(blueprint.Blueprint.Upgrade(blueprint.CreateStructure())));
                battle.Add(enemy.CreateUnit());
                for (int i = 0; i < 2500 && battle.Units.Any(unit => unit.Heading == Heading.Left); i++)
                {
                    battle.Step();
                }

                Assert.That(battle.Mothership.Health, Is.EqualTo(Mothership.MaxHealth), enemy.name);
                Assert.That(battle.Units.Any(unit => unit.Heading == Heading.Left), Is.False, enemy.name);
            }
        }
    }
}

using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEditor;

namespace Skyforge.Tests
{
    /// <summary>A nagyváros szabályai: gyorsforgalmi sáv, impulzus, és a hazatérés története.</summary>
    public class CityTests
    {
        private static LevelDefinition[] Levels() =>
            AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Levels.ToArray();

        private static void Run(BattleSimulation battle, float seconds)
        {
            for (float time = 0f; time < seconds; time += GameRules.FixedTimeStep)
            {
                battle.Step();
            }
        }

        [Test]
        public void FastLane_SpeedsUpOnlyOwnUnitsInItsRows()
        {
            var battle = new BattleSimulation(null, hasGround: false) { FastLaneRow = 3 };
            var inside = new BattleUnit(TestParts.Build("S"), Heading.Right, 0f, 4f);
            var outside = new BattleUnit(TestParts.Build("r"), Heading.Right, 0f, 7f);
            var enemy = new BattleUnit(TestParts.Build("S"), Heading.Left, 30f, 4f);
            Assert.That(battle.IsInFastLane(inside));
            Assert.That(battle.IsInFastLane(outside), Is.False);
            Assert.That(battle.IsInFastLane(enemy), Is.False);

            battle.Add(inside);
            Run(battle, 0.5f);
            battle.FastLaneRow = (int)System.Math.Round(inside.Height);
            Run(battle, 2f);
            Assert.That(inside.Speed, Is.GreaterThan(1.5f * Drive.TargetSpeed(inside.Structure, false)));
            Assert.That(battle.Clone().FastLaneRow, Is.EqualTo(battle.FastLaneRow));
        }

        [Test]
        public void TrafficLane_ChangesItsRowInTurn()
        {
            var lane = new TrafficLane(new[] { 2, 4 }, 10f);
            Assert.That(lane.LowestRow, Is.EqualTo(2));
            lane.Tick(9f);
            Assert.That(lane.LowestRow, Is.EqualTo(2));
            lane.Tick(1f);
            Assert.That(lane.LowestRow, Is.EqualTo(4));
            lane.Tick(10f);
            Assert.That(lane.LowestRow, Is.EqualTo(2));
        }

        [Test]
        public void CityLevels_BringTheLaneThePulseAndTheBaron()
        {
            LevelDefinition[] city = Levels().Where(level => level.Scenery == Scenery.City).ToArray();
            Assert.That(city.Length, Is.EqualTo(8));
            Assert.That(city.Any(level => level.HasFastLane && !level.HasBoss));
            Assert.That(city.Any(level => level.HasSleepSpells));
            Assert.That(city.Any(level => level.HasLaserGates));
            foreach (LevelDefinition level in city)
            {
                Assert.That(level.LaneRows, Is.All.InRange(0, GameRules.BattleRows - TrafficLane.Height), level.name);
            }

            LevelDefinition last = city.Last();
            Assert.That(last.HasBoss && last.HasVanishingBoss);
            Structure structure = last.Plan.Waves.Last().Enemies.Single(order => order.Design.IsBoss).Design.CreateStructure();
            Assert.That(last.BossAltitudes, Is.All.InRange(0, GameRules.BattleRows - 1 - structure.HighestRow));
        }

        [Test]
        public void OnlyTheWitch_OpensThePortalHome()
        {
            LevelDefinition[] levels = Levels();
            Assert.That(levels.Where(level => level.OpensPortalHome), Is.EqualTo(new[] { levels[31] }));
            Assert.That(levels[31].Epilogue, Is.Not.Empty);
            Assert.That(levels[31].VictoryLine, Is.EqualTo(CaptainLine.WitchMercy));
            Assert.That(levels[39].Epilogue, Is.Not.Empty);
            Assert.That(levels[39].VictoryLine, Is.EqualTo(CaptainLine.BaronCaught));
        }
    }
}

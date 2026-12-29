using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEditor;

namespace Skyforge.Tests
{
    /// <summary>Az űrállomások szabályai: lézerkapu, tükör, mágnes, giroszkóp és pajzsgenerátor.</summary>
    public class StationTests
    {
        private static readonly PartStats Mirror = new PartStats(PartType.Armor, 4f, 5f, 0f, 3f, 45f, 38f, 5f, PartTrait.Mirror);
        private static readonly PartStats Gyro = new PartStats(PartType.Saucer, 4f, 4f, 8f, 4f, 20f, 20f, 7f, PartTrait.Stabilizer);
        private static readonly PartStats Generator =
            new PartStats(PartType.Armor, 4f, 4f, 0f, 6f, 999f, 10f, 1f, PartTrait.ShieldGenerator);

        private static readonly PartStats Rocket = new PartStats(PartType.Rocket, -4f, 4f, 7f, 3f, 5f, 6f, 3f);

        private static void Run(BattleSimulation battle, float seconds)
        {
            for (float time = 0f; time < seconds; time += GameRules.FixedTimeStep)
            {
                battle.Step();
            }
        }

        private static Structure Row(params PartStats[] stats) =>
            new Structure(stats.Select((part, x) => new StructurePart(new GridCell(x, 0), part)));

        [Test]
        public void LaserGate_WarnsClosesAndMovesOn()
        {
            var gate = new LaserGate(new[] { 10, 20 }, new[] { 0, 3, 5 }, 2, 10f, 3f);
            gate.Tick(4f);
            Assert.That(gate.IsWarning || gate.IsActive, Is.False);
            gate.Tick(2f);
            Assert.That(gate.IsWarning);
            gate.Tick(2f);
            Assert.That(gate.IsActive);
            Assert.That(gate.IsWarning, Is.False);
            Assert.That((gate.Beam.Column, gate.Beam.LowestRow, gate.Beam.HighestRow), Is.EqualTo((10, 0, 1)));
            gate.Tick(3f);
            Assert.That(gate.IsActive, Is.False);
            Assert.That((gate.Beam.Column, gate.Beam.LowestRow, gate.Beam.HighestRow), Is.EqualTo((20, 3, 4)));
        }

        [Test]
        public void Laser_HurtsOnlyOwnPartsInItsRows()
        {
            var battle = new BattleSimulation(null, hasGround: false) { Laser = new LaserBeam(10, 3, 4) };
            var inside = new BattleUnit(Row(Rocket), Heading.Right, 8.5f, 3f);
            var enemy = new BattleUnit(Row(Rocket), Heading.Left, 9.8f, 3f);
            var below = new BattleUnit(TestParts.Build("rdw"), Heading.Right, 7f, 0f);
            battle.Add(below);
            battle.Add(enemy);
            Run(battle, 0.5f);
            Assert.That(enemy.Structure.Parts[0].Durability, Is.EqualTo(Rocket.Durability));

            battle.Add(inside);
            Run(battle, 1f);
            Assert.That(battle.Units, Has.No.Member(inside), "a sugár elégeti");
            Assert.That(below.Structure.Parts.All(part => part.Durability == part.Stats.Durability), "másik sorban nem ér");
        }

        [Test]
        public void Mirror_ProtectsItselfAndItsNeighbours()
        {
            Structure structure = Row(Mirror, Rocket, Rocket);
            Assert.That(structure.Parts.Select(structure.IsMirrored), Is.EqualTo(new[] { true, true, false }));

            var battle = new BattleSimulation(null, hasGround: false) { Laser = new LaserBeam(10, 0, 7) };
            var unit = new BattleUnit(structure, Heading.Right, 6f, 3f);
            battle.Add(unit);
            Run(battle, 2.5f);
            Structure left = battle.Units.Single().Structure;
            Assert.That(left.Parts.Count, Is.EqualTo(2), "csak a tükörtől távoli rész veszett el");
            Assert.That(left.Parts.All(part => part.Durability == part.Stats.Durability));
        }

        [Test]
        public void Magnet_PullsFlyersToTheDeckButNotTheStabilized()
        {
            var battle = new BattleSimulation { GravityPull = 3f };
            var flyer = new BattleUnit(TestParts.Build("S"), Heading.Right, 1f, 5f);
            var stabilized = new BattleUnit(Row(Gyro), Heading.Right, 5f, 5f);
            battle.Add(flyer);
            battle.Add(stabilized);
            Run(battle, 4f);
            Assert.That(flyer.Height, Is.EqualTo(2f).Within(0.1f));
            Assert.That(stabilized.Height, Is.EqualTo(5f).Within(0.05f));
        }

        [Test]
        public void ShieldGenerator_ProtectsTheCoreUntilItIsLost()
        {
            PartStats hull = TestParts.Build("W").Parts[0].Stats;
            var structure = new Structure(new[]
            {
                new StructurePart(new GridCell(0, 0), hull), new StructurePart(new GridCell(1, 0), hull),
                new StructurePart(new GridCell(0, 1), Generator)
            });
            StructurePart core = structure.GetPart(new GridCell(0, 0));
            BattleUnit boss = BattleUnit.ArriveBoss(structure, core, 20f);
            boss.Push(-20f, 0f);
            Assert.That(boss.IsShielded);
            Assert.That(boss.Clone().IsShielded);

            var battle = new BattleSimulation();
            battle.Add(boss);
            battle.Add(new BattleUnit(TestParts.Build("WD"), Heading.Right, boss.X - 3f, 0f));
            Run(battle, 1f);
            Assert.That(core.Durability, Is.EqualTo(core.Stats.Durability), "a pajzs védi");

            BattleUnit opened = boss.BreakApart(new[] { structure.GetPart(new GridCell(0, 1)) }).Single();
            Assert.That(opened.IsShielded, Is.False);
            Assert.That(opened.CanBeDamaged(opened.Core));
        }

        [Test]
        public void Gatekeeper_HasItsGeneratorsInFrontAndGatesInFrontOfIt()
        {
            LevelDefinition level = AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Levels[15];
            BattleUnit boss = level.Plan.Waves.Last().Enemies.Single(order => order.Design.IsBoss).Design.CreateUnit();
            StructurePart[] generators = boss.Structure.Parts
                .Where(part => part.Stats.Trait == PartTrait.ShieldGenerator).ToArray();
            Assert.That(generators.Length, Is.EqualTo(2));
            foreach (StructurePart generator in generators)
            {
                int front = boss.Structure.Parts.Where(part => part.Cell.Y == generator.Cell.Y).Min(part => part.Cell.X);
                Assert.That(generator.Cell.X, Is.EqualTo(front), "szemből elérhető");
            }

            Assert.That(level.HasLaserGates);
        }

        [Test]
        public void StationLevels_IntroduceEveryHazard()
        {
            LevelDefinition[] levels = AssetDatabase
                .LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Chapters[1].Levels.ToArray();
            Assert.That(levels.Any(level => level.HasLaserGates && level.HasGround));
            Assert.That(levels.Any(level => level.HasLaserGates && !level.HasGround));
            Assert.That(levels.Any(level => level.HasGravityPulses && level.HasGround));
            Assert.That(levels.Any(level => level.HasShots && !level.HasBoss));
            foreach (LevelDefinition level in levels.Where(level => level.HasLaserGates))
            {
                LaserGate gate = level.CreateLaserGate();
                for (int i = 0; i < 12; i++)
                {
                    Assert.That(gate.Beam.HighestRow, Is.LessThan(GameRules.BattleRows), level.name);
                    Assert.That(gate.Beam.Column, Is.InRange(8, GameRules.BattleColumns - 1), level.name);
                    gate.Tick(11f);
                }
            }
        }
    }
}

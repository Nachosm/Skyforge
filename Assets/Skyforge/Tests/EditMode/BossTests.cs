using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEditor;

namespace Skyforge.Tests
{
    public class BossTests
    {
        private static void Run(BattleSimulation battle, float seconds)
        {
            for (float time = 0f; time < seconds; time += GameRules.FixedTimeStep)
            {
                battle.Step();
            }
        }

        /// <summary>Háromszor hármas hajó, a közepén a maggal.</summary>
        private static BattleUnit Boss()
        {
            Structure structure = TestParts.Build("SWS", "WdW", "SWS");
            return BattleUnit.ArriveBoss(structure, structure.GetPart(new GridCell(1, 1)), 20f);
        }

        [Test]
        public void Boss_StopsAtItsPlaceAndNeverBreaksThrough()
        {
            var battle = new BattleSimulation();
            BattleUnit boss = Boss();
            battle.Add(boss);
            Run(battle, 40f);
            Assert.That(battle.Units.Single(), Is.SameAs(boss));
            Assert.That(boss.X, Is.EqualTo(20f).Within(0.5f));
            Assert.That(boss.Structure.Parts.Count, Is.EqualTo(9), "a saját súlya nem törheti el");
            Assert.That(battle.Mothership.Health, Is.EqualTo(Mothership.MaxHealth));
        }

        [Test]
        public void LosingAnOuterPart_KeepsTheBoss_LosingTheCoreKillsIt()
        {
            BattleUnit boss = Boss();
            BattleUnit damaged = boss.BreakApart(new[] { boss.Structure.GetPart(new GridCell(0, 1)) }).Single();
            Assert.That(damaged.IsBoss);
            Assert.That(damaged.Structure.Parts.Count, Is.EqualTo(8));

            // A magtól elszakadt sarok elvész, a mag a helyén marad.
            BattleUnit remains = damaged.BreakApart(new[]
            {
                damaged.Structure.GetPart(new GridCell(1, 0)), damaged.Structure.GetPart(new GridCell(2, 1))
            }).Single();
            Assert.That(remains.Core.Cell, Is.EqualTo(new GridCell(1, 1)));
            Assert.That(remains.PartY(remains.Core), Is.EqualTo(1f));

            Assert.That(remains.BreakApart(new[] { remains.Core }), Is.Empty);
        }

        [Test]
        public void Clone_KeepsTheCoreOfItsOwnStructure()
        {
            BattleUnit boss = Boss();
            BattleUnit clone = boss.Clone();
            Assert.That(clone.IsBoss);
            Assert.That(clone.Core, Is.Not.SameAs(boss.Core));
            Assert.That(clone.Structure.Parts, Has.Member(clone.Core));
        }

        [Test]
        public void Projectile_FliesInItsRowThroughItsAlliesAndHitsOwnUnits()
        {
            var battle = new BattleSimulation();
            BattleUnit shot = BattleUnit.Fire(TestParts.Build("r"), 25f, 3);
            var ally = new BattleUnit(TestParts.Build("S"), Heading.Left, 20f, 3f);
            battle.Add(shot);
            battle.Add(ally);
            Run(battle, 2f);
            Assert.That(shot.Height, Is.EqualTo(3f).Within(0.01f));
            Assert.That(shot.X, Is.LessThan(20f));
            Assert.That(ally.Structure.Parts[0].Durability, Is.EqualTo(ally.Structure.Parts[0].Stats.Durability));

            var own = new BattleUnit(TestParts.Build("R"), Heading.Right, shot.X - 4f, 3f);
            battle.Add(own);
            StructurePart target = own.Structure.Parts[0];
            Run(battle, 1f);
            Assert.That(target.Durability, Is.LessThan(target.Stats.Durability));
        }

        [Test]
        public void MissedProjectile_DamagesTheMothership()
        {
            var battle = new BattleSimulation();
            battle.Add(BattleUnit.Fire(TestParts.Build("r"), 3f, 2));
            Run(battle, 3f);
            Assert.That(battle.Mothership.Health, Is.EqualTo(Mothership.MaxHealth - 4f));
        }

        [Test]
        public void Cannon_ChargesThenShootsTheRowsInTurn()
        {
            var cannon = new IonCannon(new[] { 0, 3 }, 4f);
            Assert.That(cannon.IsCharging, Is.False);
            Assert.That(cannon.Tick(3f), Is.Null);
            Assert.That(cannon.IsCharging);
            Assert.That(cannon.TargetRow, Is.EqualTo(0));
            Assert.That(cannon.Tick(1f), Is.EqualTo(0));
            Assert.That(cannon.IsCharging, Is.False);
            Assert.That(cannon.Tick(4f), Is.EqualTo(3));
            Assert.That(cannon.Tick(4f), Is.EqualTo(0));
        }

        [Test]
        public void OnlyTheLastLevel_EndsWithTheBoss()
        {
            IReadOnlyList<LevelDefinition> levels =
                AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Levels;
            foreach (LevelDefinition level in levels)
            {
                bool isLast = level == levels[levels.Count - 1];
                Assert.That(level.HasBoss, Is.EqualTo(isLast), level.name);
                int[] wavesWithBoss = Enumerable.Range(0, level.Plan.Waves.Count)
                    .Where(i => level.Plan.Waves[i].Enemies.Any(order => order.Design.IsBoss)).ToArray();
                Assert.That(wavesWithBoss, Is.EqualTo(isLast ? new[] { level.Plan.Waves.Count - 1 } : new int[0]), level.name);
            }

            BattleUnit boss = levels[levels.Count - 1].Plan.Waves.Last().Enemies
                .Single(order => order.Design.IsBoss).Design.CreateUnit();
            Assert.That(boss.Structure.FindComponents().Count, Is.EqualTo(1));
            Assert.That(boss.Structure.LeftmostColumn, Is.LessThan(boss.Core.Cell.X), "a magot burkolat védi");
        }
    }
}

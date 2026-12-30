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
        public void Cannon_AvoidsTheRowsOfItsOwnSide()
        {
            var cannon = new IonCannon(new[] { 0, 1, 2 }, 4f);
            Assert.That(cannon.Tick(4f, row => row == 0), Is.EqualTo(1));
            Assert.That(cannon.Tick(4f, row => row != 0), Is.EqualTo(0));
            Assert.That(cannon.Tick(4f, row => true), Is.EqualTo(1), "ha minden sor foglalt, akkor is lő");

            // Amit a töltés közben jelzett, azon már nem változtat.
            Assert.That(cannon.Tick(3.5f, row => false), Is.Null);
            int announced = cannon.TargetRow;
            Assert.That(cannon.Tick(0.5f, row => row == announced), Is.EqualTo(announced));
        }

        [Test]
        public void EscortYard_BuildsInTurnUpToTheLimit()
        {
            var yard = new EscortYard<string>(new[] { "a", "b" }, 4f, 2);
            Assert.That(yard.TryBuild(1f, 0, out _), Is.False);
            Assert.That(yard.TryBuild(1f, 0, out string first), Is.True);
            Assert.That(first, Is.EqualTo("a"));
            Assert.That(yard.TryBuild(4f, 2, out _), Is.False, "tele a pálya");
            Assert.That(yard.TryBuild(0.1f, 1, out string second), Is.True);
            Assert.That(second, Is.EqualTo("b"));
        }

        [Test]
        public void LosingTheBoss_DestroysItsEscortsAndShots()
        {
            var battle = new BattleSimulation();
            BattleUnit boss = Boss();
            boss.Push(-20f, 0f);
            boss.Core.TakeDamage(1000f);
            battle.Add(boss);
            battle.Add(new BattleUnit(TestParts.Build("S"), Heading.Left, 25f, 5f));
            battle.Add(BattleUnit.Fire(TestParts.Build("r"), 20f, 6));
            var own = new BattleUnit(TestParts.Build("W"), Heading.Right, boss.X - 1.5f, 0f);
            battle.Add(own);
            Run(battle, 1f);
            Assert.That(battle.Units.Any(unit => unit.Heading == Heading.Left), Is.False);
            Assert.That(battle.Mothership.Health, Is.EqualTo(Mothership.MaxHealth));
        }

        [TestCase(7)]
        [TestCase(15)]
        [TestCase(23)]
        [TestCase(31)]
        [TestCase(39)]
        public void FightingBoss_ShootsHarderAndFaster(int levelIndex)
        {
            LevelDefinition level =
                AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Levels[levelIndex];
            PartStats chase = level.BossProjectile.CreateStructure().Parts[0].Stats;
            PartStats fight = level.FightProjectile.CreateStructure().Parts[0].Stats;
            Assert.That(fight.Attack, Is.GreaterThan(chase.Attack));
            Assert.That(fight.Mass, Is.GreaterThan(chase.Mass));
            Assert.That(fight.Durability, Is.GreaterThan(chase.Durability));
            Assert.That(level.CreateEscortYard().TryBuild(100f, 0, out EnemyOrder escort));
            Assert.That(escort.Design.CreateStructure().Parts.Count, Is.LessThanOrEqualTo(3), "kisebb építmények");
        }

        [Test]
        public void EveryChapter_EndsWithItsBoss()
        {
            IReadOnlyList<LevelDefinition> levels =
                AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Levels;
            LevelDefinition[] bossLevels = { levels[7], levels[15], levels[23], levels[31], levels[39] };
            foreach (LevelDefinition level in levels)
            {
                bool endsWithBoss = bossLevels.Contains(level);
                Assert.That(level.HasBoss, Is.EqualTo(endsWithBoss), level.name);
                Assert.That(level.DistantBoss != null, Is.EqualTo(endsWithBoss), level.name);
                int[] wavesWithBoss = Enumerable.Range(0, level.Plan.Waves.Count)
                    .Where(i => level.Plan.Waves[i].Enemies.Any(order => order.Design.IsBoss)).ToArray();
                Assert.That(wavesWithBoss, Is.EqualTo(endsWithBoss ? new[] { level.Plan.Waves.Count - 1 } : new int[0]), level.name);
            }

            EnemyDesign[] designs = bossLevels
                .Select(level => level.Plan.Waves.Last().Enemies.Single(order => order.Design.IsBoss).Design).ToArray();
            Assert.That(designs, Is.Unique);
            foreach (BattleUnit boss in designs.Select(design => design.CreateUnit()))
            {
                Assert.That(boss.Structure.FindComponents().Count, Is.EqualTo(1));
                Assert.That(boss.Structure.LeftmostColumn, Is.LessThan(boss.Core.Cell.X), "a magot burkolat védi");
            }
        }
    }
}

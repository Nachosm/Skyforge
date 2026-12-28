using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class BattleSimulationTests
    {
        private static BattleUnit Unit(string row, float x = 0f, float height = 0f, Heading heading = Heading.Right) =>
            new BattleUnit(TestParts.Build(row), heading, x, height);

        private static void Run(BattleSimulation battle, float seconds)
        {
            int steps = (int)Math.Round(seconds / GameRules.FixedTimeStep);
            for (int i = 0; i < steps; i++)
            {
                battle.Step();
            }
        }

        [Test]
        public void T01_LoneSaucer_ReachesHeightFiveAndMovesOn()
        {
            var battle = new BattleSimulation();
            BattleUnit saucer = Unit("S", height: 7f);
            battle.Add(saucer);

            Run(battle, 4f);
            Assert.That(saucer.Height, Is.EqualTo(5f).Within(0.05f));
            Assert.That(saucer.X, Is.GreaterThan(5f));
        }

        [Test]
        public void T02_LoneDrill_DoesNotMoveAndIsDestroyed()
        {
            var battle = new BattleSimulation();
            BattleUnit drill = Unit("d", x: 3f);
            battle.Add(drill);

            Run(battle, 0.4f);
            Assert.That(battle.Units, Does.Contain(drill));

            Run(battle, 0.2f);
            Assert.That(drill.X, Is.EqualTo(3f));
            Assert.That(battle.Units, Is.Empty);
            Assert.That(battle.Mothership.Health, Is.EqualTo(Mothership.MaxHealth));
        }

        [TestCase("wd", TestName = "Guruló jármű megmarad")]
        [TestCase("S", TestName = "Repülő csészealj megmarad")]
        [TestCase("rD", TestName = "Rakétával vonszolt fúró megmarad")]
        public void MovingUnit_IsNeverTreatedAsStranded(string row)
        {
            var battle = new BattleSimulation();
            battle.Add(Unit(row));
            Run(battle, 3f);
            Assert.That(battle.Units.Count, Is.EqualTo(1));
        }

        [Test]
        public void WheelAboveTheGround_CannotSaveTheUnit()
        {
            var battle = new BattleSimulation();
            battle.Add(new BattleUnit(TestParts.Build("w", "d"), Heading.Right, 0f, 0f));
            Run(battle, 1f);
            Assert.That(battle.Units, Is.Empty);
        }

        [Test]
        public void FallingWheel_StartsOnlyAfterTouchingTheGround()
        {
            BattleUnit wheel = Unit("w", x: 3f, height: 7f);
            var battle = new BattleSimulation();
            battle.Add(wheel);

            while (!wheel.IsOnGround)
            {
                Assert.That(wheel.X, Is.EqualTo(3f));
                battle.Step();
            }

            Run(battle, 1f);
            Assert.That(wheel.X, Is.GreaterThan(4f));
        }

        [Test]
        public void DifferentStructures_HaveDifferentSpeeds()
        {
            BattleUnit[] units = { Unit("w"), Unit("W"), Unit("r"), Unit("S"), Unit("wd") };
            foreach (BattleUnit unit in units)
            {
                var battle = new BattleSimulation();
                battle.Add(unit);
                Run(battle, 3f);
            }

            Assert.That(units.Select(unit => unit.Speed), Is.Unique);
        }

        [Test]
        public void FasterAlly_CatchesUpWithTheSlowerOneAndHitsIt()
        {
            BattleUnit slow = Unit("wd", x: 5f);
            BattleUnit fast = Unit("W", x: 0f);
            StructurePart hitWheel = slow.Structure.GetPart(new GridCell(0, 0));
            StructurePart hittingWheel = fast.Structure.Parts[0];
            var battle = new BattleSimulation();
            battle.Add(slow);
            battle.Add(fast);

            Run(battle, 8f);
            Assert.That(hitWheel.Durability, Is.LessThan(hitWheel.Stats.Durability));
            Assert.That(hittingWheel.Durability, Is.LessThan(hittingWheel.Stats.Durability));
        }

        [TestCase(Heading.Right, 30f, "jobb")]
        [TestCase(Heading.Left, 1f, "bal")]
        public void UnitLeavingTheBattlefield_IsRemovedAndLogged(Heading heading, float x, string side)
        {
            var messages = new List<string>();
            var battle = new BattleSimulation(messages.Add);
            battle.Add(Unit("w", x, heading: heading));

            Run(battle, 0.2f);
            Assert.That(battle.Units.Count, Is.EqualTo(1));
            Assert.That(messages, Is.Empty);

            Run(battle, 3f);
            Assert.That(battle.Units, Is.Empty);
            Assert.That(messages.Count, Is.EqualTo(1));
            Assert.That(messages[0], Does.Contain(side));
        }

        [Test]
        public void EnemyBreakingThrough_DamagesTheMothership()
        {
            var battle = new BattleSimulation();
            battle.Add(Unit("wd", x: 1f, heading: Heading.Left));
            Run(battle, 4f);
            Assert.That(battle.Units, Is.Empty);
            Assert.That(battle.Mothership.Health, Is.EqualTo(Mothership.MaxHealth - 7f));
            Assert.That(battle.Mothership.IsDestroyed, Is.False);
        }

        [Test]
        public void HugeEnemyBreakingThrough_TakesALimitedAmount()
        {
            var battle = new BattleSimulation();
            BattleUnit announced = null;
            battle.BrokeThrough += unit => announced = unit;
            BattleUnit enemy = Unit("WWWWWWWW", x: -5f, heading: Heading.Left);
            Assert.That(enemy.Structure.TotalMass, Is.GreaterThan(BattleUnit.MaxHullDamage));
            battle.Add(enemy);
            Run(battle, 4f);
            Assert.That(announced, Is.SameAs(enemy));
            Assert.That(battle.Mothership.Health, Is.EqualTo(Mothership.MaxHealth - BattleUnit.MaxHullDamage));
        }

        [Test]
        public void OwnUnitLeaving_DoesNotDamageTheMothership()
        {
            var battle = new BattleSimulation();
            battle.Add(Unit("w", x: 30f));
            Run(battle, 3f);
            Assert.That(battle.Units, Is.Empty);
            Assert.That(battle.Mothership.Health, Is.EqualTo(Mothership.MaxHealth));
        }

        [Test]
        public void ArrivingEnemy_ComesFromOutsideAtItsFlyingHeight()
        {
            BattleUnit enemy = BattleUnit.Arrive(TestParts.Build("S"));
            Assert.That(enemy.Heading, Is.EqualTo(Heading.Left));
            Assert.That(enemy.X - 0.5f, Is.GreaterThanOrEqualTo(ScreenLayout.View.XMax));
            Assert.That(enemy.Height, Is.EqualTo(5f));
        }

        [Test]
        public void EnemyKnockedOutOfTheBattlefield_IsDestroyed()
        {
            // A nehéz saját jármű a jobb szélen eltalálja a könnyű ellenfelet, majd kihajt.
            var battle = new BattleSimulation();
            battle.Add(Unit("WWW", x: 27.5f));

            // Annyira strapabíró, hogy a sebzésbe ne pusztuljon bele.
            var toughWheel = new PartStats(PartType.Wheel, 4f, 4f, 6f, 2f, 20f, 1000f, 3f);
            battle.Add(new BattleUnit(
                new Structure(new[] { new StructurePart(new GridCell(0, 0), toughWheel) }), Heading.Left, 32.5f, 0f));
            Run(battle, 4f);
            Assert.That(battle.Units, Is.Empty);
            Assert.That(battle.Mothership.Health, Is.EqualTo(Mothership.MaxHealth));
        }

        [Test]
        public void HeavyEnemyHitAtTheEdge_KeepsComing()
        {
            var battle = new BattleSimulation();
            BattleUnit enemy = Unit("WWWW", x: 32f, heading: Heading.Left);
            StructurePart front = enemy.Structure.Parts[0];
            battle.Add(Unit("w", x: 29f));
            battle.Add(enemy);
            Run(battle, 2f);
            Assert.That(front.Durability, Is.LessThan(front.Stats.Durability), "volt ütközés");
            Assert.That(battle.Units, Does.Contain(enemy));
        }

        [Test]
        public void EnemiesBumpingIntoEachOtherOnArrival_AreNotRemoved()
        {
            var battle = new BattleSimulation();
            battle.Add(Unit("wd", x: 33f, heading: Heading.Left));
            battle.Add(Unit("W", x: 36f, heading: Heading.Left));
            Run(battle, 1.5f);
            Assert.That(battle.Units.Count, Is.EqualTo(2));
        }

        [Test]
        public void ArrivingUnit_IsNotRemovedOutsideTheBattlefield()
        {
            BattleUnit enemy = Unit("w", x: 34f, heading: Heading.Left);
            var battle = new BattleSimulation();
            battle.Add(enemy);

            Run(battle, 2f);
            Assert.That(battle.Units, Does.Contain(enemy));
            Assert.That(enemy.X, Is.LessThan(31f));
        }

        [Test]
        public void SameInput_GivesExactlyTheSameResult()
        {
            float[] Result()
            {
                var battle = new BattleSimulation();
                battle.Add(Unit("rw", height: 7f));
                battle.Add(Unit("wd", x: 4f, height: 6f));
                battle.Add(Unit("S", x: 28f, heading: Heading.Left));
                Run(battle, 2f);
                return battle.Units.SelectMany(unit => new[] { unit.X, unit.Height, unit.Speed }).ToArray();
            }

            Assert.That(Result(), Is.EqualTo(Result()));
        }
    }
}

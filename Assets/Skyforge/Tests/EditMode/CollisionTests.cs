using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class CollisionTests
    {
        private static BattleUnit Unit(string row, float x, Heading heading, float height = 0f) =>
            new BattleUnit(TestParts.Build(row), heading, x, height);

        private static BattleSimulation Battle(Action<string> log, params BattleUnit[] units)
        {
            var battle = new BattleSimulation(log);
            foreach (BattleUnit unit in units)
            {
                battle.Add(unit);
            }

            return battle;
        }

        private static void Run(BattleSimulation battle, float seconds)
        {
            int steps = (int)Math.Round(seconds / GameRules.FixedTimeStep);
            for (int i = 0; i < steps; i++)
            {
                battle.Step();
            }
        }

        private static void RunUntil(BattleSimulation battle, Func<bool> condition)
        {
            for (int i = 0; i < 1000 && !condition(); i++)
            {
                battle.Step();
            }

            Assert.That(condition(), "a várt esemény nem történt meg");
        }

        [Test]
        public void HeadOnCollision_DamagesBothByTheFormula()
        {
            BattleUnit a = Unit("w", 0f, Heading.Right);
            BattleUnit b = Unit("W", 20f, Heading.Left);
            StructurePart small = a.Structure.Parts[0];
            StructurePart large = b.Structure.Parts[0];
            BattleSimulation battle = Battle(null, a, b);
            RunUntil(battle, () => small.Durability < 8f);

            // Mindkettő végsebességgel halad: 4 / 1,2 és 6 / 1,4.
            float speedFactor = 1f + 0.1f * (4f / 1.2f + 6f / 1.4f);
            Assert.That(small.Durability, Is.EqualTo(8f - (2f + 0.2f * 4f) * speedFactor).Within(0.001f));
            Assert.That(large.Durability, Is.EqualTo(15f - (1f + 0.2f * 2f) * speedFactor).Within(0.001f));
        }

        [Test]
        public void RelativeSpeed_CountsInsteadOfTheSumOfSpeeds()
        {
            BattleUnit slow = Unit("w", 3f, Heading.Right);
            BattleUnit fast = Unit("W", 0f, Heading.Right);
            StructurePart hit = slow.Structure.Parts[0];
            RunUntil(Battle(null, slow, fast), () => hit.Durability < 8f);

            // A különbség legfeljebb 1 mező/s, így a sebzés alig több az alapértéknél.
            Assert.That(8f - hit.Durability, Is.InRange(2.8f, 2.8f * 1.1f));
        }

        [Test]
        public void OneContact_DamagesOnlyOnce()
        {
            BattleUnit a = Unit("W", 0f, Heading.Right);
            BattleUnit b = Unit("W", 20f, Heading.Left);
            StructurePart part = a.Structure.Parts[0];
            BattleSimulation battle = Battle(null, a, b);
            RunUntil(battle, () => part.Durability < 15f);
            float afterFirstHit = part.Durability;

            Run(battle, 0.2f);
            Assert.That(part.Durability, Is.EqualTo(afterFirstHit), "a szétpattanás alatt nincs újabb sebzés");

            Run(battle, 3f);
            Assert.That(part.Durability, Is.LessThan(afterFirstHit), "az újabb ütközés ismét sebez");
        }

        [Test]
        public void Units_NeverPassThroughEachOther()
        {
            BattleUnit a = Unit("W", 0f, Heading.Right);
            BattleUnit b = Unit("W", 15f, Heading.Left);
            BattleSimulation battle = Battle(null, a, b);
            for (int i = 0; i < 400 && battle.Units.Count == 2; i++)
            {
                battle.Step();
                Assert.That(b.X - a.X, Is.GreaterThan(0.99f));
            }
        }

        [Test]
        public void LighterUnit_IsPushedBackMore()
        {
            BattleUnit light = Unit("w", 0f, Heading.Right);
            BattleUnit heavy = Unit("WWWW", 20f, Heading.Left);
            StructurePart part = light.Structure.Parts[0];
            RunUntil(Battle(null, light, heavy), () => part.Durability < 8f);

            Assert.That(light.VelocityX, Is.LessThan(0f));
            Assert.That(heavy.VelocityX, Is.LessThan(0f), "a nehéz egység tovább nyomul balra");
        }

        [Test]
        public void EveryTouchingPair_IsCounted_TheOthersAreNot()
        {
            var a = new BattleUnit(TestParts.Build("wW", "WW"), Heading.Right, 0f, 0f);
            var b = new BattleUnit(TestParts.Build("W", "W"), Heading.Left, 15f, 0f);
            StructurePart Part(int x, int y) => a.Structure.GetPart(new GridCell(x, y));
            StructurePart upperFront = Part(1, 1), lowerFront = Part(1, 0), back = Part(0, 0);
            RunUntil(Battle(null, a, b), () => upperFront.Durability < 15f);

            Assert.That(lowerFront.Durability, Is.EqualTo(upperFront.Durability));
            Assert.That(back.Durability, Is.EqualTo(15f));
        }

        [Test]
        public void T05_ShootingTheRocketOff_CausesFallAndSecondaryBreak()
        {
            var messages = new List<string>();
            BattleUnit own = Unit("DR", 0f, Heading.Right, height: 1f);
            BattleUnit enemy = Unit("DR", 15f, Heading.Left, height: 1f);
            StructurePart rocket = own.Structure.GetPart(new GridCell(1, 0));
            StructurePart drill = own.Structure.GetPart(new GridCell(0, 0));
            BattleSimulation battle = Battle(messages.Add, own, enemy);

            RunUntil(battle, () => rocket.IsDestroyed);
            Assert.That(drill.IsDestroyed, Is.False);
            Assert.That(battle.Units.Any(unit => unit.Structure.Parts.Contains(drill)));

            RunUntil(battle, () => drill.IsDestroyed);
            Assert.That(messages.Any(message => message.Contains("Becsapódás")));
        }

        [Test]
        public void CollisionDamage_CanStartACollapse()
        {
            // A két láb együtt elbírja a terhet, egyedül egyik sem.
            var vehicle = new BattleUnit(TestParts.Build("ddd", "w.w"), Heading.Right, 0f, 0f);
            BattleUnit attacker = Unit("Dww", 12f, Heading.Left);
            var messages = new List<string>();
            BattleSimulation battle = Battle(messages.Add, vehicle, attacker);

            Run(battle, 1f);
            Assert.That(vehicle.Structure.Parts.Count, Is.EqualTo(5));

            Run(battle, 5f);
            int hit = messages.FindIndex(message => message.Contains("Ütközés miatt"));
            int overload = messages.FindIndex(message => message.Contains("Túlterhelés miatt"));
            Assert.That(hit, Is.GreaterThanOrEqualTo(0));
            Assert.That(overload, Is.GreaterThan(hit));
        }

        [Test]
        public void StructureDroppedOnAnotherOne_DamagesIt()
        {
            BattleUnit lower = Unit("Dw", 0f, Heading.Right);
            StructurePart drill = lower.Structure.GetPart(new GridCell(0, 0));
            BattleUnit dropped = BattleUnit.Drop(TestParts.Build("W"));
            BattleSimulation battle = Battle(null, lower, dropped);

            RunUntil(battle, () => drill.Durability < 18f);
            Assert.That(dropped.Height, Is.GreaterThanOrEqualTo(0.99f));
            Assert.That(lower.Height, Is.EqualTo(0f));
        }

        [Test]
        public void T08_SameBattle_GivesExactlyTheSameResult()
        {
            string Result()
            {
                BattleSimulation battle = Battle(
                    null,
                    Unit("wdW", 0f, Heading.Right), Unit("DwW", 25f, Heading.Left),
                    Unit("S", 2f, Heading.Right, 5f), Unit("dR", 24f, Heading.Left, 4f));
                Run(battle, 6f);
                return string.Join(";", battle.Units.Select(unit =>
                    $"{unit.X:R},{unit.Height:R},{unit.Speed:R}:" +
                    string.Join(",", unit.Structure.Parts.Select(part => $"{part.Cell}={part.Durability:R}"))));
            }

            Assert.That(Result(), Is.EqualTo(Result()));
        }
    }
}

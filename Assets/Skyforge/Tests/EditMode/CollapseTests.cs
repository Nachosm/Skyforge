using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class CollapseTests
    {
        private static BattleSimulation Battle(params BattleUnit[] units)
        {
            var battle = new BattleSimulation();
            foreach (BattleUnit unit in units)
            {
                battle.Add(unit);
            }

            return battle;
        }

        private static BattleUnit Grounded(params string[] rows) =>
            new BattleUnit(TestParts.Build(rows), Heading.Right, 0f, 0f);

        private static void Run(BattleSimulation battle, float seconds)
        {
            int steps = (int)Math.Round(seconds / GameRules.FixedTimeStep);
            for (int i = 0; i < steps; i++)
            {
                battle.Step();
            }
        }

        [Test]
        public void StableStructure_Survives()
        {
            BattleUnit unit = Grounded("d", "d", "w");
            BattleSimulation battle = Battle(unit);
            Run(battle, 2f);
            Assert.That(battle.Units.Single(), Is.SameAs(unit));
            Assert.That(unit.Structure.Parts.Count, Is.EqualTo(3));
        }

        [Test]
        public void OverloadedStructure_DropsItsRemainsWhichCannotMove()
        {
            BattleSimulation battle = Battle(Grounded("d", "d", "d", "w"));

            battle.Step();
            BattleUnit remains = battle.Units.Single();
            Assert.That(remains.Structure.Parts.Count, Is.EqualTo(2));
            Assert.That(remains.Height, Is.EqualTo(2f), "a megmaradt rész a helyéről indul");

            Run(battle, 3f);
            Assert.That(battle.Units.Single().IsOnGround);
            Assert.That(battle.Units.Single().Speed, Is.EqualTo(0f));
        }

        [Test]
        public void Collapse_ContinuesWhenTheLoadShiftsToTheRemainingSupport()
        {
            BattleSimulation battle = Battle(Grounded(
                "wDw",
                "r.w"));

            // Először a gyengébb láb (a kis rakéta) törik el.
            battle.Step();
            Assert.That(battle.Units.Single().Structure.Parts.Count, Is.EqualTo(4));

            // Ezután minden súly a kerékre jut, és az is eltörik.
            battle.Step();
            Assert.That(battle.Units.Single().Structure.Parts.Count, Is.EqualTo(3));

            // A maradék leesik, és stabilan megáll a talajon.
            Run(battle, 2f);
            Assert.That(battle.Units.Single().IsOnGround);
            Assert.That(battle.Units.Single().Structure.Parts.Count, Is.EqualTo(3));
        }

        [Test]
        public void FlyingStructure_IsNotLoadedByItsOwnWeight()
        {
            var unit = new BattleUnit(TestParts.Build("d", "S", "R", "R"), Heading.Right, 0f, 4f);
            BattleSimulation battle = Battle(unit);
            Run(battle, 1f);
            Assert.That(battle.Units.Single(), Is.SameAs(unit));
        }

        [Test]
        public void T05_LosingTheRocket_MakesTheRestFall()
        {
            var unit = new BattleUnit(TestParts.Build("Rd"), Heading.Right, 0f, 4f);
            StructurePart rocket = unit.Structure.GetPart(new GridCell(0, 0));

            BattleSimulation battle = Battle(unit.BreakApart(new[] { rocket }).ToArray());
            Assert.That(battle.Units.Single().Height, Is.EqualTo(4f));

            Run(battle, 3f);
            Assert.That(battle.Units.Single().IsOnGround);
        }

        [Test]
        public void T09_WorkingPiecesMoveOn_TheOthersStop()
        {
            BattleUnit unit = Grounded("wdd");
            BattleSimulation moving = Battle(unit);
            Run(moving, 1f);
            float speed = unit.Speed;

            List<BattleUnit> pieces = unit.BreakApart(new[] { unit.Structure.GetPart(new GridCell(1, 0)) });
            Assert.That(pieces.Count, Is.EqualTo(2));
            Assert.That(pieces.Select(piece => piece.Speed), Is.All.EqualTo(speed));

            BattleSimulation battle = Battle(pieces.ToArray());
            Run(battle, 3f);
            BattleUnit wheel = battle.Units.Single(piece => piece.Structure.Parts[0].Stats.Type == PartType.Wheel);
            BattleUnit drill = battle.Units.Single(piece => piece.Structure.Parts[0].Stats.Type == PartType.Drill);
            Assert.That(wheel.Speed, Is.GreaterThan(speed));
            Assert.That(drill.Speed, Is.EqualTo(0f));
        }
    }
}

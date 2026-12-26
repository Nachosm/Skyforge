using System;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class LandingTests
    {
        private const float Tolerance = 0.0001f;

        /// <summary>Ledobja a szerkezetet, és megvárja, amíg a landolás és az omlás lezajlik.</summary>
        private static BattleSimulation Drop(params string[] rows)
        {
            var battle = new BattleSimulation();
            battle.Add(BattleUnit.Drop(TestParts.Build(rows)));
            int steps = (int)Math.Round(7f / GameRules.FixedTimeStep);
            for (int i = 0; i < steps; i++)
            {
                battle.Step();
            }

            return battle;
        }

        private static int PartCount(BattleSimulation battle) =>
            battle.Units.Sum(unit => unit.Structure.Parts.Count);

        [Test]
        public void Damage_IsSharedByThePartsTouchingTheGround()
        {
            Structure structure = TestParts.Build(
                "d.",
                "wW");
            Landing.ApplyDamage(structure, 2f);

            // 0,15 · 11 · 2² = 6,6, két alkatrész között elosztva.
            Assert.That(structure.GetPart(new GridCell(0, 0)).Durability, Is.EqualTo(8f - 3.3f).Within(Tolerance));
            Assert.That(structure.GetPart(new GridCell(1, 0)).Durability, Is.EqualTo(15f - 3.3f).Within(Tolerance));
            Assert.That(structure.GetPart(new GridCell(0, 1)).Durability, Is.EqualTo(12f));
        }

        [Test]
        public void IntactLanding_KeepsEveryPart()
        {
            BattleSimulation battle = Drop("d", "w");
            Assert.That(PartCount(battle), Is.EqualTo(2));
            Assert.That(battle.Units.Single().Speed, Is.GreaterThan(0f));
        }

        [Test]
        public void PartialLanding_LosesPartsButSomethingSurvives()
        {
            BattleSimulation battle = Drop("w", "d", "d", "w");
            Assert.That(PartCount(battle), Is.EqualTo(1));
            Assert.That(battle.Units.Single().IsOnGround);
        }

        [Test]
        public void FailedLanding_DestroysEverything()
        {
            Assert.That(PartCount(Drop("D", "D", "w")), Is.EqualTo(0));
        }

        [Test]
        public void T04_Rocket_SavesTheSameStructure()
        {
            Assert.That(PartCount(Drop("d", "d", "w")), Is.LessThan(3));
            Assert.That(PartCount(Drop("r", "d", "d", "w")), Is.EqualTo(4));
        }

        [Test]
        public void LandingDamage_IsAppliedOnlyOnce()
        {
            StructurePart wheel = Drop("d", "w").Units.Single().Structure.GetPart(new GridCell(0, 0));

            // 0,15 · 7 · 2,5² = 6,5625
            Assert.That(wheel.Durability, Is.EqualTo(8f - 6.5625f).Within(Tolerance));
        }

        [Test]
        public void FlyingStructure_DoesNotTouchTheGround()
        {
            StructurePart saucer = Drop("S").Units.Single().Structure.Parts.Single();
            Assert.That(saucer.Durability, Is.EqualTo(saucer.Stats.Durability));
        }

        [Test]
        public void Drop_StartsFromTheBuildPosition()
        {
            BattleUnit unit = BattleUnit.Drop(TestParts.Build("w", ".", "."));
            Assert.That(unit.X, Is.EqualTo(0f));
            Assert.That(unit.Height - 0.5f, Is.EqualTo(ScreenLayout.Build.YMin + 2f).Within(Tolerance));
        }

        [TestCase("rD", 0f, TestName = "Rakétás szerkezet a talajig függőlegesen ereszkedik")]
        [TestCase("S", 5.1f, TestName = "Csészealj a repülési magasságáig függőlegesen ereszkedik")]
        public void Drop_IsVerticalUntilArrival(string row, float arrivalHeight)
        {
            var battle = new BattleSimulation();
            battle.Add(BattleUnit.Drop(TestParts.Build(row)));
            for (int i = 0; i < 1000 && battle.Units.Single().Height > arrivalHeight; i++)
            {
                Assert.That(battle.Units.Single().X, Is.EqualTo(0f));
                battle.Step();
            }

            for (int i = 0; i < 50; i++)
            {
                battle.Step();
            }

            Assert.That(battle.Units.First().X, Is.GreaterThan(0.5f));
        }

        [TestCase("w")]
        [TestCase("rD")]
        public void Drop_ReachesTheGroundInAboutHalfASecond(string row)
        {
            var battle = new BattleSimulation();
            BattleUnit unit = BattleUnit.Drop(TestParts.Build(row));
            battle.Add(unit);
            while (!unit.IsOnGround && battle.Time < 5f)
            {
                battle.Step();
            }

            Assert.That(battle.Time, Is.InRange(0.4f, 0.8f));
        }

        [Test]
        public void SameStructure_AlwaysLandsTheSameWay()
        {
            string[] rows = { "wdD", "d.w", "w.r" };
            string Result(BattleSimulation battle) => string.Join(";", battle.Units.Select(unit =>
                $"{unit.X:R},{unit.Height:R}:" +
                string.Join(",", unit.Structure.Parts.Select(part => $"{part.Cell}={part.Durability:R}"))));

            Assert.That(Result(Drop(rows)), Is.EqualTo(Result(Drop(rows))));
        }
    }
}

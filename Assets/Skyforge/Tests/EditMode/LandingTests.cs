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
                "w.",
                "dD");
            Landing.ApplyDamage(structure, 2f);

            // 0,15 · 15 · 2² = 9, két alkatrész között elosztva.
            Assert.That(structure.GetPart(new GridCell(0, 0)).Durability, Is.EqualTo(12f - 4.5f).Within(Tolerance));
            Assert.That(structure.GetPart(new GridCell(1, 0)).Durability, Is.EqualTo(18f - 4.5f).Within(Tolerance));
            Assert.That(structure.GetPart(new GridCell(0, 1)).Durability, Is.EqualTo(8f));
        }

        [TestCase("w", TestName = "Egyetlen kerék")]
        [TestCase("wwd", TestName = "Kerekek mellett a talajt érő fúró is ép marad")]
        [TestCase("dd", "ww", TestName = "Kétszintes jármű")]
        [TestCase("dd", "ww", "WW", TestName = "Háromszintes jármű")]
        public void LandingOnWheels_IsUndamaged(params string[] rows)
        {
            StructurePart[] parts = Drop(rows).Units.Single().Structure.Parts.ToArray();
            Assert.That(parts.Length, Is.EqualTo(TestParts.Build(rows).Parts.Count));
            Assert.That(parts.All(part => part.Durability == part.Stats.Durability));
        }

        [Test]
        public void HardFallOnWheels_StillHurtsButLess()
        {
            Structure onWheels = TestParts.Build("d", "w");
            Structure onDrill = TestParts.Build("w", "d");
            Landing.ApplyDamage(onWheels, 4f);
            Landing.ApplyDamage(onDrill, 4f);

            // 0,15 · 7 · (4 − 3)² = 1,05
            Assert.That(onWheels.GetPart(new GridCell(0, 0)).Durability, Is.EqualTo(8f - 1.05f).Within(Tolerance));
            Assert.That(onDrill.GetPart(new GridCell(0, 0)).IsDestroyed);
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
            Assert.That(PartCount(Drop("D", "d", "w")), Is.LessThan(3));
            Assert.That(PartCount(Drop("r", "D", "d", "w")), Is.EqualTo(4));
        }

        [Test]
        public void LandingDamage_IsAppliedOnlyOnce()
        {
            StructurePart rocket = Drop("rD").Units.Single().Structure.GetPart(new GridCell(0, 0));

            // A rakéta lassít: 0,15 · 12 · (0,3 · 2,5)² = 1,0125, két alkatrész között elosztva.
            Assert.That(rocket.Durability, Is.EqualTo(6f - 0.50625f).Within(Tolerance));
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

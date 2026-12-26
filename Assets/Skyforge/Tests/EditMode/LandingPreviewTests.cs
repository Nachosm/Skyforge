using System.Linq;
using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class LandingPreviewTests
    {
        private static BattleSimulation BattleWithEnemies()
        {
            var battle = new BattleSimulation();
            battle.Add(new BattleUnit(TestParts.Build("dw"), Heading.Left, 12f, 0f));
            battle.Add(new BattleUnit(TestParts.Build("S"), Heading.Right, 4f, 5f));
            battle.Add(BattleUnit.Drop(TestParts.Build("..W")));
            return battle;
        }

        private static string StateOf(BattleSimulation battle) => string.Join(";", battle.Units.Select(unit =>
            $"{unit.X:R},{unit.Height:R},{unit.Speed:R},{unit.IsDropping}:" +
            string.Join(",", unit.Structure.Parts.Select(part => $"{part.Cell}={part.Durability:R}"))));

        private static PartOutcome[] Outcomes(params string[] rows) =>
            LandingPreview.Create(new BattleSimulation(), TestParts.Build(rows), GamePace.Start)
                .Parts.Select(part => part.Outcome).ToArray();

        [Test]
        public void T07_Preview_DoesNotChangeTheBattle()
        {
            BattleSimulation battle = BattleWithEnemies();
            BattleSimulation untouched = BattleWithEnemies();
            Structure structure = TestParts.Build("d", "w");
            for (int i = 0; i < 100; i++)
            {
                if (i % 10 == 0)
                {
                    string before = StateOf(battle);
                    LandingPreview.Create(battle, structure, GamePace.Start);
                    Assert.That(StateOf(battle), Is.EqualTo(before));
                }

                battle.Step();
                untouched.Step();
            }

            Assert.That(StateOf(battle), Is.EqualTo(StateOf(untouched)));
            Assert.That(structure.Parts.All(part => part.Durability == part.Stats.Durability));
        }

        [Test]
        public void Outcomes_ShowIntactDamagedAndDestroyedParts()
        {
            // A kerék megsérül, a rajta lévő fúró ép marad.
            Assert.That(Outcomes("d", "w"), Is.EqualTo(new[] { PartOutcome.Damaged, PartOutcome.Intact }));
            Assert.That(Outcomes("D", "D", "w"), Is.All.EqualTo(PartOutcome.Destroyed));
            Assert.That(Outcomes("S"), Is.EqualTo(new[] { PartOutcome.Intact }));
        }

        [Test]
        public void Preview_MatchesTheRealLanding()
        {
            Structure structure = TestParts.Build("w", "d", "d", "w");
            LandingPreview preview = LandingPreview.Create(new BattleSimulation(), structure, 1f);

            var battle = new BattleSimulation();
            battle.Add(BattleUnit.Drop(TestParts.Build("w", "d", "d", "w")));
            for (int i = 0; i < 200; i++)
            {
                battle.Step();
            }

            int survivors = battle.Units.Sum(unit => unit.Structure.Parts.Count);
            Assert.That(preview.Parts.Count(part => part.Outcome != PartOutcome.Destroyed), Is.EqualTo(survivors));
        }

        [Test]
        public void Preview_SeesTheUnitsAlreadyOnTheBattlefield()
        {
            var battle = new BattleSimulation();
            battle.Add(new BattleUnit(TestParts.Build("D"), Heading.Left, 0f, 0f));
            LandingPreview preview = LandingPreview.Create(battle, TestParts.Build("w"), GamePace.Start);
            Assert.That(preview.Parts.Single().Outcome, Is.EqualTo(PartOutcome.Destroyed));
        }

        [Test]
        public void Preview_IsShortAndTracksEveryFrame()
        {
            LandingPreview preview = LandingPreview.Create(
                new BattleSimulation(), TestParts.Build("d", "w"), GamePace.Start);
            Assert.That(preview.FrameCount * GameRules.FixedTimeStep, Is.InRange(2f, 4f));
            Assert.That(preview.Parts.All(part => part.Positions.Length == preview.FrameCount));
            Assert.That(preview.Parts[0].Positions[0].Y, Is.GreaterThan(7f));
            Assert.That(preview.Parts[0].Positions.Last().Y, Is.EqualTo(0f));
        }

        [Test]
        public void Pace_StartsTwoAndAHalfTimesSlowerAndSpeedsUp()
        {
            Assert.That(GamePace.At(0f), Is.EqualTo(1f / 2.5f).Within(0.0001f));
            Assert.That(GamePace.At(GamePace.SecondsUntilFinal / 2f), Is.EqualTo(0.7f).Within(0.0001f));
            Assert.That(GamePace.At(GamePace.SecondsUntilFinal), Is.EqualTo(1f).Within(0.0001f));
            Assert.That(GamePace.At(1000f), Is.EqualTo(1f).Within(0.0001f));
        }
    }
}

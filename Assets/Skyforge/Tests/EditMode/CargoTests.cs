using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class CargoTests
    {
        private static void Run(BattleSimulation battle, float seconds)
        {
            for (float time = 0f; time < seconds; time += GameRules.FixedTimeStep)
            {
                battle.Step();
            }
        }

        /// <summary>Balra haladó kerék a megadott csomaggal.</summary>
        private static BattleUnit Enemy(Cargo cargo, float x)
        {
            Structure structure = TestParts.Build("w");
            structure.Parts[0].Cargo = cargo;
            return new BattleUnit(structure, Heading.Left, x, 0f);
        }

        [Test]
        public void DestroyedCarrier_ReleasesItsReward()
        {
            var battle = new BattleSimulation();
            var sent = new List<PickupType>();
            battle.PickupSent += pickup => sent.Add(pickup.Type);
            BattleUnit enemy = Enemy(Cargo.FastBuild, 20f);
            battle.Add(enemy);
            battle.Add(new BattleUnit(TestParts.Build("WWD"), Heading.Right, 14f, 0f));

            // A roncsoló jármű továbbhaladva rögtön fel is szedi.
            var collected = new List<PickupType>();
            battle.PickupCollected += pickup => collected.Add(pickup.Type);
            Run(battle, 5f);
            Assert.That(battle.Units.Any(unit => unit.Heading == Heading.Left), Is.False);
            Assert.That(sent, Is.EqualTo(new[] { PickupType.FastBuild }));
            Assert.That(collected, Is.EqualTo(new[] { PickupType.FastBuild }));
        }

        [TestCase(Cargo.Repair)]
        [TestCase(Cargo.GridLock)]
        public void CargoThatGetsThrough_IsAnnouncedButReleasesNothing(Cargo cargo)
        {
            var battle = new BattleSimulation();
            var arrived = new List<Cargo>();
            battle.BrokeThrough += unit => arrived.AddRange(unit.Cargos);
            battle.Add(Enemy(cargo, 1f));
            Run(battle, 3f);
            Assert.That(arrived, Is.EqualTo(new[] { cargo }));
            Assert.That(battle.Pickups, Is.Empty);
        }

        [Test]
        public void DestroyedThreat_HasNoEffect()
        {
            var battle = new BattleSimulation();
            battle.Add(Enemy(Cargo.Bomb, 20f));
            battle.Add(new BattleUnit(TestParts.Build("WWD"), Heading.Right, 14f, 0f));
            Run(battle, 10f);
            Assert.That(battle.Pickups, Is.Empty);
            Assert.That(battle.Mothership.Health, Is.EqualTo(Mothership.MaxHealth));
        }

        [Test]
        public void Bomb_AddsToTheDamage()
        {
            var battle = new BattleSimulation();
            BattleUnit enemy = Enemy(Cargo.Bomb, 1f);
            Assert.That(enemy.BreakthroughDamage, Is.EqualTo(2f + BattleUnit.BombDamage));
            battle.Add(enemy);
            Run(battle, 3f);
            Assert.That(battle.Mothership.Health, Is.EqualTo(Mothership.MaxHealth - 2f - BattleUnit.BombDamage));
        }

        [TestCase(true, 4, TestName = "Védett érkezés: a túlterhelt torony is épen marad")]
        [TestCase(false, 0, TestName = "Védelem nélkül ugyanaz a torony összeomlik")]
        public void SafeLanding_ProtectsTheDroppedStructure(bool isReinforced, int expectedIntactParts)
        {
            Structure structure = TestParts.Build("D", "D", "D", "w");
            var battle = new BattleSimulation();
            battle.Add(BattleUnit.Drop(structure, isReinforced));
            Run(battle, 3f);
            int intact = battle.Units.Where(unit => unit.Structure.Parts.Count == 4)
                .SelectMany(unit => unit.Structure.Parts).Count(part => part.Durability == part.Stats.Durability);
            Assert.That(intact, Is.EqualTo(expectedIntactParts));
        }

        [Test]
        public void SafeLanding_IsKnownByThePreview()
        {
            Structure structure = TestParts.Build("D", "D", "D", "w");
            LandingPreview Preview(bool isReinforced) =>
                LandingPreview.Create(new BattleSimulation(), structure, 0.4f, isReinforced);
            Assert.That(Preview(true).Parts.All(part => part.Outcome == PartOutcome.Intact));
            Assert.That(Preview(false).Parts.Any(part => part.Outcome == PartOutcome.Destroyed));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void StructureBuiltAboveTheLockedRows_ArrivesIntact(bool isReinforced)
        {
            Structure structure = TestParts.Build("WR", "..", "..");
            LandingPreview preview = LandingPreview.Create(new BattleSimulation(), structure, 0.4f, isReinforced);
            Assert.That(preview.Parts.Select(part => part.Outcome), Is.All.EqualTo(PartOutcome.Intact));
        }

        [Test]
        public void Workshop_EffectsChangeTheCooldownSpeedAndExpire()
        {
            var workshop = new Workshop();
            Assert.That(workshop.CooldownSpeed, Is.EqualTo(1f));
            workshop.Apply(Cargo.CooldownJam);
            Assert.That(workshop.CooldownSpeed, Is.LessThan(1f));
            workshop.Tick(Workshop.JamDuration);
            Assert.That(workshop.CooldownSpeed, Is.EqualTo(1f));
            workshop.Apply(Cargo.FastBuild);
            Assert.That(workshop.CooldownSpeed, Is.GreaterThan(1f));
        }

        [Test]
        public void GridLocks_AddUpFromTheBottomAndExpireSeparately()
        {
            var workshop = new Workshop();
            workshop.Apply(Cargo.GridLock);
            Assert.That(workshop.LockedRows, Is.EqualTo(Workshop.RowsPerLock));
            workshop.Tick(5f);
            workshop.Apply(Cargo.GridLock);
            Assert.That(workshop.LockedRows, Is.EqualTo(2 * Workshop.RowsPerLock));
            workshop.Tick(Workshop.LockDuration - 5f);
            Assert.That(workshop.LockedRows, Is.EqualTo(Workshop.RowsPerLock));
            workshop.Tick(5f);
            Assert.That(workshop.LockedRows, Is.EqualTo(0));

            for (int i = 0; i < 9; i++)
            {
                workshop.Apply(Cargo.GridLock);
            }

            Assert.That(workshop.LockedRows, Is.EqualTo(Workshop.MaxLockedRows), "felül mindig marad hely");
        }

        [Test]
        public void LockedRows_MoveTheBuildingUpwards()
        {
            PartStats wheel = TestParts.Build("w").Parts[0].Stats;
            var grid = new BuildGrid { LockedRows = 2 };
            Assert.That(grid.TryDrop(3, wheel));
            Assert.That(grid.GetPart(new GridCell(3, 2)), Is.Not.Null);

            Assert.That(grid.TryDrop(4, wheel));
            Assert.That(grid.TryDrop(4, wheel));
            Assert.That(grid.GetPart(new GridCell(4, 3)), Is.Not.Null);

            // A zár lejárta után az egész szerkezet leesik, és onnan folytatható.
            grid.LockedRows = 0;
            Assert.That(grid.Settle(), Is.EqualTo(2));
            Assert.That(
                grid.CreateStructure().Parts.Select(part => part.Cell),
                Is.EquivalentTo(new[] { new GridCell(3, 0), new GridCell(4, 0), new GridCell(4, 1) }));
            Assert.That(grid.LandingCell(4), Is.EqualTo(new GridCell(4, 2)));
            Assert.That(grid.TryDrop(2, wheel));
            Assert.That(grid.GetPart(new GridCell(2, 0)), Is.Not.Null);
            Assert.That(grid.Settle(), Is.EqualTo(0));
        }

        [Test]
        public void PartlyExpiredLock_LowersTheBuildingOnlyToTheFreeRows()
        {
            PartStats wheel = TestParts.Build("w").Parts[0].Stats;
            var grid = new BuildGrid { LockedRows = 4 };
            grid.TryDrop(0, wheel);
            grid.LockedRows = 2;
            Assert.That(grid.Settle(), Is.EqualTo(2));
            Assert.That(grid.GetPart(new GridCell(0, 2)), Is.Not.Null);
        }

        [Test]
        public void LockedRows_KeepThePartsAlreadyThere()
        {
            PartStats wheel = TestParts.Build("w").Parts[0].Stats;
            var grid = new BuildGrid();
            grid.TryDrop(0, wheel);
            grid.LockedRows = 2;
            Assert.That(grid.CanDrop(1), Is.False, "a zárolt sor fölött nincs mihez csatlakozni");
            Assert.That(grid.CanDrop(0), Is.False);
            grid.LockedRows = 0;
            Assert.That(grid.CanDrop(0));
            Assert.That(grid.PartCount, Is.EqualTo(1));
        }
    }
}

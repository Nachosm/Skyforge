using System.Collections.Generic;
using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class PickupTests
    {
        private static void Run(BattleSimulation battle, float seconds)
        {
            for (float time = 0f; time < seconds; time += GameRules.FixedTimeStep)
            {
                battle.Step();
            }
        }

        [Test]
        public void OwnUnit_CollectsThePickupOnceAndRepairsTheMothership()
        {
            var battle = new BattleSimulation();
            var collected = new List<PickupType>();
            battle.PickupCollected += pickup => collected.Add(pickup.Type);
            battle.Mothership.TakeDamage(40f);
            battle.SendPickup(PickupType.Repair, 0);
            battle.Add(new BattleUnit(TestParts.Build("w"), Heading.Right, 15f, 0f));

            Run(battle, 5f);
            Assert.That(collected, Is.EqualTo(new[] { PickupType.Repair }));
            Assert.That(battle.Pickups, Is.Empty);
            Assert.That(battle.Mothership.Health, Is.EqualTo(Mothership.MaxHealth - 40f + BattleSimulation.RepairAmount));
        }

        [Test]
        public void Repair_DoesNotExceedTheMaximum()
        {
            var mothership = new Mothership();
            mothership.TakeDamage(5f);
            mothership.Repair(25f);
            Assert.That(mothership.Health, Is.EqualTo(Mothership.MaxHealth));
        }

        [Test]
        public void EnemiesAndUnitsAtAnotherHeight_DoNotCollect()
        {
            var battle = new BattleSimulation();
            battle.SendPickup(PickupType.FastBuild, 3);
            battle.Add(new BattleUnit(TestParts.Build("S"), Heading.Left, 33f, 5f));
            battle.Add(new BattleUnit(TestParts.Build("w"), Heading.Right, 15f, 0f));

            Run(battle, 8f);
            Assert.That(battle.Pickups.Count, Is.EqualTo(1));
        }

        [Test]
        public void MissedPickup_DisappearsOnTheLeft()
        {
            var battle = new BattleSimulation();
            battle.SendPickup(PickupType.Repair, 0);
            Run(battle, 16f);
            Assert.That(battle.Pickups, Is.Empty);
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEditor;

namespace Skyforge.Tests
{
    /// <summary>Talaj nélküli pályák: a mélybe zuhanás és a gravitációs hullám.</summary>
    public class AbyssTests
    {
        private static BattleSimulation Battle() => new BattleSimulation(null, hasGround: false);

        private static void Run(BattleSimulation battle, float seconds)
        {
            for (float time = 0f; time < seconds; time += GameRules.FixedTimeStep)
            {
                battle.Step();
            }
        }

        private static LevelDefinition[] AbyssLevels() => AssetDatabase
            .LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Levels
            .Where(level => !level.HasGround).ToArray();

        [TestCase("w", TestName = "Emelő nélkül")]
        [TestCase("rDD", TestName = "Túl nehéz a rakétának")]
        [TestCase("SDD", TestName = "Túl nehéz a csészealjnak")]
        public void TooHeavyStructure_FallsOutOfTheBattle(string row)
        {
            BattleSimulation battle = Battle();
            battle.Add(BattleUnit.Drop(TestParts.Build(row)));
            Run(battle, 3f);
            Assert.That(battle.Units, Is.Empty);
            Assert.That(battle.Mothership.Health, Is.EqualTo(Mothership.MaxHealth));
        }

        [TestCase("r", 3f)]
        [TestCase("rdw", 0f)]
        public void LightStructure_HoversEvenOnTheLowestLevel(string row, float height)
        {
            BattleSimulation battle = Battle();
            BattleUnit unit = BattleUnit.Drop(TestParts.Build(row));
            battle.Add(unit);
            Run(battle, 3f);
            Assert.That(battle.Units.Single(), Is.SameAs(unit));
            Assert.That(unit.Height, Is.EqualTo(height).Within(0.05f));
            Assert.That(unit.IsOnGround, Is.False);
            Assert.That(unit.IsDropping, Is.False);
            Assert.That(unit.Speed, Is.GreaterThan(0f));
        }

        [Test]
        public void EnemyLosingItsLift_FallsAndLeavesItsRewardWithinReach()
        {
            BattleSimulation battle = Battle();
            Structure structure = TestParts.Build("d", "r");
            structure.GetPart(new GridCell(0, 1)).Cargo = Cargo.Repair;
            var enemy = new BattleUnit(structure, Heading.Left, 20f, 1f);
            battle.Add(enemy);
            BattleUnit rest = enemy.BreakApart(new[] { structure.GetPart(new GridCell(0, 0)) }).Single();
            Assert.That(rest.HasGround, Is.False, "a letört rész is zuhan");

            battle = Battle();
            battle.Add(rest);
            Run(battle, 2f);
            Assert.That(battle.Units, Is.Empty);
            Assert.That(battle.Mothership.Health, Is.EqualTo(Mothership.MaxHealth));
            Assert.That(battle.Pickups.Single().Height, Is.GreaterThanOrEqualTo(1f));
        }

        [Test]
        public void GravityPull_LowersOwnUnitsOnlyAndDropsTheLowOnes()
        {
            BattleSimulation battle = Battle();
            var high = new BattleUnit(TestParts.Build("r"), Heading.Right, 14f, 3f);
            var low = new BattleUnit(TestParts.Build("rdw"), Heading.Right, 20f, 0f);
            var enemy = new BattleUnit(TestParts.Build("r"), Heading.Left, 12f, 3f);
            battle.Add(high);
            battle.Add(low);
            battle.Add(enemy);
            battle.GravityPull = 2f;
            Run(battle, 1.5f);
            Assert.That(battle.Units, Is.EquivalentTo(new[] { high, enemy }));
            Assert.That(high.Height, Is.EqualTo(1f).Within(0.3f));
            Assert.That(enemy.Height, Is.EqualTo(3f).Within(0.05f));

            battle.GravityPull = 0f;
            Run(battle, 1.8f);
            Assert.That(high.Height, Is.EqualTo(3f).Within(0.2f));
        }

        [Test]
        public void Updraft_LiftsOwnUnitsButNeverOutOfTheBattlefield()
        {
            BattleSimulation battle = Battle();
            var low = new BattleUnit(TestParts.Build("rdw"), Heading.Right, 2f, 0f);
            var high = new BattleUnit(TestParts.Build("R"), Heading.Right, 10f, 5f);
            var heavy = new BattleUnit(TestParts.Build("rdd"), Heading.Right, 18f, 0f);
            Assume.That(Lift.HoverLevel(heavy.Structure), Is.EqualTo(-2f));
            battle.Add(low);
            battle.Add(high);
            battle.Add(heavy);
            battle.GravityPull = -4f;
            Run(battle, 1.5f);
            Assert.That(low.Height, Is.EqualTo(4f).Within(0.5f));
            Assert.That(high.Height, Is.LessThanOrEqualTo(GameRules.BattleRows - 1));
            Assert.That(battle.Units, Has.Member(heavy), "amíg tart, a túl nehezet is megtartja");

            battle.GravityPull = 0f;
            Run(battle, 2f);
            Assert.That(battle.Units, Has.No.Member(heavy));
        }

        [Test]
        public void TimedEffect_WarnsThenPullsThenRests()
        {
            var pulse = new TimedEffect(10f, 3f);
            Assert.That(pulse.Tick(4f), Is.False);
            Assert.That(pulse.IsWarning || pulse.IsActive, Is.False);
            pulse.Tick(1.5f);
            Assert.That(pulse.IsWarning);
            Assert.That(pulse.IsActive, Is.False);
            pulse.Tick(1.5f);
            Assert.That(pulse.IsActive);
            Assert.That(pulse.IsWarning, Is.False);
            Assert.That(pulse.Tick(3f), Is.True, "a végét jelzi");
            Assert.That(pulse.IsActive, Is.False);
        }

        [Test]
        public void Boss_ChangesItsAltitudeEvenWithoutItsLowestRow()
        {
            BattleSimulation battle = Battle();
            Structure structure = TestParts.Build("SWS", "WdW", "SWS");
            BattleUnit boss = BattleUnit.ArriveBoss(structure, structure.GetPart(new GridCell(1, 1)), 20f);
            battle.Add(boss);
            Run(battle, 10f);
            Assert.That(boss.PartY(boss.Core), Is.EqualTo(1f).Within(0.05f), "nem zuhan le");
            boss.MoveBossTo(3f);
            Run(battle, 4f);
            Assert.That(boss.PartY(boss.Core), Is.EqualTo(4f).Within(0.05f));

            BattleUnit damaged = boss.BreakApart(Enumerable.Range(0, 3)
                .Select(x => structure.GetPart(new GridCell(x, 0))).ToArray()).Single();
            damaged.MoveBossTo(2f);
            battle = Battle();
            battle.Add(damaged);
            Run(battle, 4f);
            Assert.That(damaged.PartY(damaged.Core), Is.EqualTo(3f).Within(0.05f));
        }

        [Test]
        public void Preview_ShowsTheFall()
        {
            LandingPreview heavy = LandingPreview.Create(Battle(), TestParts.Build("rDD"), 0.5f);
            Assert.That(heavy.Parts.All(part => part.Outcome == PartOutcome.Destroyed));
            LandingPreview light = LandingPreview.Create(Battle(), TestParts.Build("r"), 0.5f);
            Assert.That(light.Parts.All(part => part.Outcome == PartOutcome.Intact));
        }

        [Test]
        public void NothingOnTheAbyssLevels_NeedsTheGround()
        {
            LevelDefinition[] levels = AbyssLevels();
            Assert.That(levels.Length, Is.EqualTo(22), "a féreglyuk, a varázsvilág, két állomásközi és négy városi pálya");
            foreach (LevelDefinition level in levels)
            {
                Assert.That(level.Parts.All(level.Allows), level.name);
                IEnumerable<EnemyDesign> enemies = level.Plan.Waves.SelectMany(wave => wave.Enemies)
                    .Select(order => order.Design).Where(design => !design.IsBoss);
                foreach (EnemyDesign enemy in enemies)
                {
                    Structure structure = enemy.CreateStructure();
                    Assert.That(Lift.CanHover(structure), $"{level.name}, {enemy.name}");
                    Assert.That(structure.Parts.Any(part => part.Stats.Type == PartType.Wheel), Is.False, enemy.name);
                }

                // Földet érés nélkül a védett érkezésnek nincs haszna.
                for (int wave = 0; wave < level.Plan.Waves.Count; wave++)
                {
                    Assert.That(level.Plan.GetSupply(wave).type, Is.Not.EqualTo(PickupType.SafeLanding));
                    Assert.That(level.Plan.Waves[wave].Enemies.Any(order => order.Cargo == Cargo.SafeLanding), Is.False);
                }
            }
        }

        [Test]
        public void Leviathan_FitsTheBattlefieldAtEveryAltitude()
        {
            LevelDefinition level = AbyssLevels().Last(candidate => candidate.HasBoss && candidate.HasGravityPulses);
            Structure boss = level.Plan.Waves.Last().Enemies.Single(order => order.Design.IsBoss).Design.CreateStructure();
            Assert.That(level.GravityPull, Is.GreaterThan(0));
            Assert.That(level.RiftColumns, Is.Not.Empty.And.All.InRange(8, GameRules.BattleColumns - 1));
            Assert.That(level.BossAltitudes.First(), Is.EqualTo(0));
            Assert.That(level.BossAltitudes, Is.All.InRange(0, GameRules.BattleRows - 1 - boss.HighestRow));

            // A hullámot legalább az egyik tervrajz átvészeli.
            Assert.That(level.Blueprints.Any(
                blueprint => Lift.TargetHeight(blueprint.CreateStructure()) >= level.GravityPull));
        }
    }
}

using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEditor;

namespace Skyforge.Tests
{
    /// <summary>A varázsvilág szabályai: külön készlet, altató bűbáj és a köddé váló boszorkány.</summary>
    public class MagicTests
    {
        private static readonly PartStats Horn = new PartStats(PartType.Drill, 4f, 5f, 0f, 29f, 8f, 15f, 6f, PartTrait.Awake);

        private static LevelDefinition[] Levels() =>
            AssetDatabase.LoadAssetAtPath<LevelList>("Assets/Skyforge/Data/LevelList.asset").Levels.ToArray();

        private static void Run(BattleSimulation battle, float seconds)
        {
            for (float time = 0f; time < seconds; time += GameRules.FixedTimeStep)
            {
                battle.Step();
            }
        }

        [Test]
        public void Toolkits_NeverMix()
        {
            PartCollection collection = AssetDatabase.LoadAssetAtPath<PartCollection>("Assets/Skyforge/Data/AllParts.asset");
            LevelDefinition[] levels = Levels();
            for (int i = 0; i < levels.Length; i++)
            {
                Toolkit expected = i >= 24 && i < 32 ? Toolkit.Magic : Toolkit.Technology;
                Assert.That(levels[i].Toolkit, Is.EqualTo(expected), levels[i].name);
                Assert.That(collection.GetAvailable(i, levels[i]).Select(part => part.Toolkit), Is.All.EqualTo(expected), levels[i].name);
            }
        }

        [Test]
        public void SleepingSpell_SlowsOwnShipsExceptTheAwake()
        {
            var battle = new BattleSimulation(null, hasGround: false) { OwnSpeedFactor = 0.2f };
            var sleeping = new BattleUnit(TestParts.Build("S"), Heading.Right, 0f, 5f);
            var awake = new BattleUnit(
                new Structure(TestParts.Build("S").Parts.Append(new StructurePart(new GridCell(1, 0), Horn))), Heading.Right, 0f, 3f);
            var enemy = new BattleUnit(TestParts.Build("r"), Heading.Left, 30f, 3f);
            battle.Add(sleeping);
            battle.Add(enemy);
            Run(battle, 1.5f);
            Assert.That(sleeping.Speed, Is.EqualTo(0.2f * Drive.TargetSpeed(sleeping.Structure, false)).Within(0.01f));
            Assert.That(enemy.Speed, Is.EqualTo(Drive.TargetSpeed(enemy.Structure, false)).Within(0.01f));

            battle = new BattleSimulation(null, hasGround: false) { OwnSpeedFactor = 0.2f };
            battle.Add(awake);
            Run(battle, 1.5f);
            Assert.That(awake.Speed, Is.EqualTo(Drive.TargetSpeed(awake.Structure, false)).Within(0.01f));
        }

        [Test]
        public void EtherealBoss_CannotBeHit()
        {
            Structure structure = TestParts.Build("SWS", "WdW", "SWS");
            BattleUnit boss = BattleUnit.ArriveBoss(structure, structure.GetPart(new GridCell(1, 1)), 20f);
            boss.Push(-20f, 0f);
            boss.IsEthereal = true;
            var battle = new BattleSimulation(null, hasGround: false);
            battle.Add(boss);
            battle.Add(new BattleUnit(TestParts.Build("RD"), Heading.Right, boss.X - 3f, 0f));
            Run(battle, 1f);
            Assert.That(structure.Parts.All(part => part.Durability == part.Stats.Durability));
            Assert.That(boss.Clone().IsEthereal);
        }

        [Test]
        public void MagicLevels_BringLightningSleepAndTheVanishingWitch()
        {
            LevelDefinition[] levels = Levels().Where(level => level.Toolkit == Toolkit.Magic).ToArray();
            Assert.That(levels.Length, Is.EqualTo(8));
            Assert.That(levels.Any(level => level.HasLaserGates));
            Assert.That(levels.Any(level => level.HasSleepSpells && !level.HasBoss));
            Assert.That(levels.Count(level => level.HasVanishingBoss), Is.EqualTo(1));
            LevelDefinition witch = levels.Last();
            Assert.That(witch.HasBoss && witch.HasVanishingBoss && witch.HasSleepSpells);
            Structure structure = witch.Plan.Waves.Last().Enemies.Single(order => order.Design.IsBoss).Design.CreateStructure();
            Assert.That(witch.BossAltitudes, Is.All.InRange(0, GameRules.BattleRows - 1 - structure.HighestRow));
            Assert.That(witch.BossAltitudes.Distinct().Count(), Is.GreaterThan(1));
        }
    }
}

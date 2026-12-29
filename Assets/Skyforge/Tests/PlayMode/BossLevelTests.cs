using System.Collections;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Skyforge.Tests
{
    public class BossLevelTests : KeyboardTestBase
    {
        private const int RaiderLevel = 7;
        private const int LeviathanLevel = 15;
        private const int RiftStormLevel = 10;
        private const int UpdraftLevel = 12;

        private BattleRunner battle;
        private EnemySpawner spawner;
        private BossController boss;

        protected override string SceneName => GameSession.MenuScene;

        private IEnumerator Open(int levelIndex)
        {
            GameSession.StartLevel(levelIndex);
            yield return null;
            yield return null;
            battle = Object.FindFirstObjectByType<BattleRunner>();
            spawner = Object.FindFirstObjectByType<EnemySpawner>();
            boss = Object.FindFirstObjectByType<BossController>(FindObjectsInactive.Include);
        }

        [UnityTest]
        public IEnumerator FleeingShip_IsVisibleAndShootsWithAWarning([Values(RaiderLevel, LeviathanLevel)] int level)
        {
            yield return Open(level);
            Assert.That(boss.IsShipVisible);
            Time.timeScale = 5f;
            yield return new WaitUntil(() => boss.IsCharging);
            Assert.That(battle.Simulation.Units.Any(unit => unit.IsProjectile), Is.False);
            yield return new WaitUntil(() => battle.Simulation.Units.Any(unit => unit.IsProjectile));
            float x = battle.Simulation.Units.First(unit => unit.IsProjectile).X;
            Assert.That(x < ScreenLayout.Battle.XMax, Is.EqualTo(level == LeviathanLevel), "a hasadék a harctéren nyílik");
        }

        [UnityTest]
        public IEnumerator Leviathan_PullsOwnUnitsDownThenChangesAltitude()
        {
            yield return Open(LeviathanLevel);
            BattleUnit leviathan = SpawnBoss();
            Time.timeScale = 5f;
            yield return new WaitUntil(() => battle.Simulation.GravityPull > 0f);
            Assert.That(battle.Simulation.GravityPull, Is.EqualTo(battle.Level.GravityPull));
            yield return new WaitUntil(() => battle.Simulation.GravityPull <= 0f);
            yield return new WaitUntil(() => leviathan.Height > 1.5f);
        }

        [UnityTest]
        public IEnumerator RiftStorm_ShootsWithoutABoss()
        {
            yield return Open(RiftStormLevel);
            Assert.That(boss.IsShipVisible, Is.False);
            Time.timeScale = 5f;
            yield return new WaitUntil(() => battle.Simulation.Units.Any(unit => unit.IsProjectile));
        }

        [UnityTest]
        public IEnumerator Updraft_LiftsWithoutABoss()
        {
            yield return Open(UpdraftLevel);
            Time.timeScale = 5f;
            yield return new WaitUntil(() => battle.Simulation.GravityPull < 0f);
            yield return new WaitUntil(() => battle.Simulation.GravityPull >= 0f);
        }

        [UnityTest]
        public IEnumerator EndOfTheFirstChapter_IsAnnounced()
        {
            yield return Open(RaiderLevel);
            Assert.That(battle.EndsChapter);
            battle.DeclareVictory();
            yield return null;
            yield return null;
            Assert.That(
                Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None).Any(label => label.text.StartsWith("Chapter complete")));
        }

        [UnityTest]
        public IEnumerator Wormhole_HidesTheLandscapeAndSwallowsHeavyBuilds()
        {
            yield return Open(8);
            Assert.That(GameObject.Find("Ground"), Is.Null);
            Assert.That(GameObject.Find("Wormhole"), Is.Not.Null);

            // A 4. alkatrész fúró: magában nem repül.
            yield return Press(Key.RightArrow, Key.RightArrow, Key.RightArrow, Key.Space, Key.Space);
            yield return null;
            Assert.That(Object.FindFirstObjectByType<LandingPreviewView>().Summary, Does.Contain("abyss"));
            yield return Press(Key.Enter);
            Assert.That(battle.Simulation.Units.Count, Is.EqualTo(1));
            float limit = Time.time + 5f;
            yield return new WaitUntil(() => battle.Simulation.Units.Count == 0 || Time.time > limit);
            Assert.That(battle.Simulation.Units, Is.Empty);
        }

        /// <summary>Hullámok nélkül, rögtön a főellenség érkezik.</summary>
        private BattleUnit SpawnBoss()
        {
            while (!spawner.Schedule.HasEveryoneArrived)
            {
                foreach (EnemyOrder order in spawner.Schedule.Tick(0.5f, 0.5f, false))
                {
                    if (order.Design.IsBoss)
                    {
                        spawner.Spawn(order);
                    }
                }
            }

            return battle.Simulation.Units.Single(unit => unit.IsBoss);
        }

        [UnityTest]
        public IEnumerator OtherLevels_HaveNoFleeingShip()
        {
            yield return Open(0);
            Assert.That(boss.IsShipVisible, Is.False);
            Assert.That(GameObject.Find("Ground"), Is.Not.Null);
            Assert.That(GameObject.Find("Wormhole"), Is.Null);
        }

        [UnityTest]
        public IEnumerator DestroyingTheCore_WinsTheLevel([Values(RaiderLevel, LeviathanLevel)] int level)
        {
            yield return Open(level);
            BattleUnit ship = SpawnBoss();
            yield return null;
            Assert.That(Object.FindFirstObjectByType<EnemyLabels>().Texts.Any(text => text.StartsWith("Core")));
            Assert.That(battle.IsWon, Is.False);

            Time.timeScale = 5f;
            yield return new WaitUntil(() => ship.X + ship.Structure.LeftmostColumn < ScreenLayout.Battle.XMax - 1f);
            yield return new WaitUntil(() => battle.Simulation.Units.Any(unit => unit.IsEscort));
            ship.Core.TakeDamage(ship.Core.Durability);

            // A mag elvesztését a következő ütközés számolja el: egy odaküldött jármű váltja ki.
            yield return Press(Key.Space, Key.Space, Key.Enter);
            float limit = Time.time + 90f;
            yield return new WaitUntil(() => battle.IsOver || Time.time > limit);
            Assert.That(battle.IsWon);
            Assert.That(battle.Simulation.Units.Any(unit => unit.Heading == Heading.Left), Is.False);
        }
    }
}

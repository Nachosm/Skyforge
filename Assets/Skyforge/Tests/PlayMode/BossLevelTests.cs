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
        private const int BossLevel = 7;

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
        public IEnumerator FleeingShip_IsVisibleAndShootsWithAWarning()
        {
            yield return Open(BossLevel);
            Assert.That(boss.IsShipVisible);
            Time.timeScale = 5f;
            yield return new WaitUntil(() => boss.IsCharging);
            Assert.That(battle.Simulation.Units.Any(unit => unit.IsProjectile), Is.False);
            yield return new WaitUntil(() => battle.Simulation.Units.Any(unit => unit.IsProjectile));
        }

        [UnityTest]
        public IEnumerator OtherLevels_HaveNoFleeingShip()
        {
            yield return Open(0);
            Assert.That(boss.IsShipVisible, Is.False);
        }

        [UnityTest]
        public IEnumerator DestroyingTheCore_WinsTheLastLevel()
        {
            yield return Open(BossLevel);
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

            BattleUnit ship = battle.Simulation.Units.Single(unit => unit.IsBoss);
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

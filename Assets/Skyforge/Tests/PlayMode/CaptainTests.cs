using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;
using Skyforge.Game;
using UnityEngine;
using UnityEngine.TestTools;

namespace Skyforge.Tests
{
    /// <summary>A kapitány megjegyzései a csata közben.</summary>
    public class CaptainTests : KeyboardTestBase
    {
        protected override string SceneName => GameSession.BattleScene;

        [UnityTest]
        public IEnumerator Hits_AreCommentedWithEveryLineBeforeRepeating()
        {
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            var captain = Object.FindFirstObjectByType<CaptainView>();
            yield return null;
            var heard = new List<string>();
            for (int i = 0; i < 12; i++)
            {
                battle.Simulation.Mothership.TakeDamage(1f);
                yield return null;
                yield return null;
                heard.Add(captain.Message);
                Assert.That(captain.Message, Does.Contain("Hull: -1"));
                battle.Simulation.Mothership.Repair(1f);
                yield return null;
            }

            Assert.That(heard.Distinct().Count(), Is.EqualTo(6));
            Assert.That(heard.Zip(heard.Skip(1), (a, b) => a != b), Is.All.True, "nincs közvetlen ismétlés");
        }

        [UnityTest]
        public IEnumerator DefeatedEnemies_ArePraised()
        {
            var spawner = Object.FindFirstObjectByType<EnemySpawner>();
            var captain = Object.FindFirstObjectByType<CaptainView>();
            var battle = Object.FindFirstObjectByType<BattleRunner>();
            Time.timeScale = 5f;
            yield return new WaitUntil(() => spawner.Schedule.LaunchedWaves == 1 && !spawner.Schedule.IsWaveArriving);
            Time.timeScale = 1f;
            yield return null;
            yield return null;
            foreach (BattleUnit unit in battle.Simulation.Units.Where(unit => unit.Heading == Heading.Left).ToList())
            {
                // Mintha egy saját jármű kilökte volna a pályáról.
                unit.HasFought = true;
                unit.Push(ScreenLayout.Battle.Width, 0f);
                unit.VelocityX = 5f;
            }

            string[] praises = { "last one", "Nobody left", "Good work", "field is ours", "counted them" };
            float limit = Time.time + 3f;
            yield return new WaitUntil(() => praises.Any(captain.Message.Contains) || Time.time > limit);
            Assert.That(praises.Any(captain.Message.Contains), captain.Message);
        }
    }
}

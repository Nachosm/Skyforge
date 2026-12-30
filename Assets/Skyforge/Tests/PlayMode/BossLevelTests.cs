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
        private const int LeviathanLevel = 23;
        private const int WitchLevel = 31;
        private const int BaronLevel = 39;
        private const int CordonLevel = 35;
        private const int RushHourLevel = 33;
        private const int ForestLevel = 27;
        private const int GatekeeperLevel = 15;
        private const int LaserLevel = 12;
        private const int MagnetLevel = 11;
        private const int WormholeLevel = 16;
        private const int RiftStormLevel = 18;
        private const int UpdraftLevel = 20;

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
        public IEnumerator FleeingShip_IsVisibleAndShootsWithAWarning([Values(RaiderLevel, GatekeeperLevel, LeviathanLevel, WitchLevel, BaronLevel)] int level)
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
        public IEnumerator Station_HasItsDeckAndLaserGates()
        {
            yield return Open(LaserLevel);
            Assert.That(GameObject.Find("StationDeck"), Is.Not.Null);
            Assert.That(GameObject.Find("City"), Is.Null);
            Assert.That(GameObject.Find("Wormhole"), Is.Null);
            var gates = Object.FindFirstObjectByType<LaserGateView>();
            Assert.That(gates.IsActive, Is.False);
            Time.timeScale = 5f;
            yield return new WaitUntil(() => gates.IsWarning);
            yield return new WaitUntil(() => gates.IsActive);
            Assert.That(battle.Simulation.Laser, Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator BetweenStations_ThereIsNoDeck()
        {
            yield return Open(10);
            Assert.That(GameObject.Find("StationDeck"), Is.Null);
            Assert.That(GameObject.Find("Ground"), Is.Null);
            Assert.That(GameObject.Find("StationShips"), Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator MagneticHull_PullsWithoutABoss()
        {
            yield return Open(MagnetLevel);
            Time.timeScale = 5f;
            yield return new WaitUntil(() => battle.Simulation.GravityPull > 0f);
        }

        [UnityTest]
        public IEnumerator Gatekeeper_LosesItsShieldWithItsGenerators()
        {
            yield return Open(GatekeeperLevel);
            BattleUnit gatekeeper = SpawnBoss();
            yield return null;
            Assert.That(boss.IsShieldVisible);
            Assert.That(Object.FindFirstObjectByType<EnemyLabels>().Texts.Any(text => text.Contains("shielded: 2")));
            foreach (StructurePart part in gatekeeper.Structure.Parts.ToList())
            {
                if (part.Stats.Trait == PartTrait.ShieldGenerator)
                {
                    gatekeeper.Structure.Remove(part);
                }
            }

            yield return null;
            yield return null;
            Assert.That(boss.IsShieldVisible, Is.False);
            Assert.That(Object.FindFirstObjectByType<CaptainView>().Message, Does.Contain("shield is down"));
        }

        [UnityTest]
        public IEnumerator Witch_VanishesAndReturnsAtAnotherAltitude([Values(WitchLevel, BaronLevel)] int level)
        {
            yield return Open(level);
            BattleUnit witch = SpawnBoss();
            float before = witch.Height;
            Time.timeScale = 5f;
            yield return new WaitUntil(() => witch.IsEthereal);
            yield return null;
            Assert.That(Object.FindFirstObjectByType<EnemyLabels>().Texts, Has.Member(level == WitchLevel ? "Vanished!" : "Hologram!"));
            yield return new WaitUntil(() => !witch.IsEthereal);
            Assert.That(witch.Height, Is.Not.EqualTo(before).Within(0.5f));
        }

        [UnityTest]
        public IEnumerator DefeatedWitch_IsSparedAndOpensTheWayHome()
        {
            yield return Open(WitchLevel);
            var homeward = Object.FindFirstObjectByType<HomewardView>();
            Assert.That(homeward.IsPortalOpen, Is.False);
            battle.DeclareVictory();
            yield return null;
            yield return null;
            Assert.That(homeward.IsPortalOpen);
            Assert.That(Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None).Any(label => label.text.Contains("Witch")));
            float limit = Time.time + 15f;
            yield return new WaitUntil(() => homeward.HasShipLeft || Time.time > limit);
            Assert.That(homeward.HasShipLeft);
        }

        [UnityTest]
        public IEnumerator OtherLevels_EndWithoutAPortal()
        {
            yield return Open(LeviathanLevel);
            battle.DeclareVictory();
            yield return null;
            yield return null;
            Assert.That(Object.FindFirstObjectByType<HomewardView>(FindObjectsInactive.Include).IsPortalOpen, Is.False);
        }

        [UnityTest]
        public IEnumerator PoliceCordon_StallsTheEnginesInTheCity()
        {
            yield return Open(CordonLevel);
            Assert.That(GameObject.Find("Mothership"), Is.Not.Null);
            Assert.That(GameObject.Find("CloudGalleon"), Is.Null);
            Assert.That(GameObject.Find("CitySky"), Is.Not.Null);
            Assert.That(GameObject.Find("MagicSky"), Is.Null);
            Time.timeScale = 5f;
            yield return new WaitUntil(() => battle.Simulation.OwnSpeedFactor < 1f);
            Assert.That(Object.FindFirstObjectByType<CaptainView>().Message, Does.Not.Contain("spell"));
        }

        [UnityTest]
        public IEnumerator RushHour_MovesTheExpressLane()
        {
            yield return Open(RushHourLevel);
            yield return null;
            Assert.That(battle.Simulation.FastLaneRow, Is.EqualTo(battle.Level.LaneRows[0]));
            Time.timeScale = 5f;
            yield return new WaitUntil(() => battle.Simulation.FastLaneRow == battle.Level.LaneRows[1]);
        }

        [UnityTest]
        public IEnumerator Forest_PutsShipsToSleepAndUsesTheCloudGalleon()
        {
            yield return Open(ForestLevel);
            Assert.That(GameObject.Find("CloudGalleon"), Is.Not.Null);
            Assert.That(GameObject.Find("Mothership"), Is.Null);
            Assert.That(GameObject.Find("MagicSky"), Is.Not.Null);
            Assert.That(GameObject.Find("Wormhole"), Is.Null);
            Time.timeScale = 5f;
            yield return new WaitUntil(() => battle.Simulation.OwnSpeedFactor < 1f);
            yield return new WaitUntil(() => battle.Simulation.OwnSpeedFactor >= 1f);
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
            yield return Open(WormholeLevel);
            Assert.That(GameObject.Find("Ground"), Is.Null);
            Assert.That(GameObject.Find("Wormhole"), Is.Not.Null);

            // A 3. alkatrész fúró: magában nem repül.
            yield return Press(Key.RightArrow, Key.RightArrow, Key.Space, Key.Space);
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
        public IEnumerator DestroyingTheCore_WinsTheLevel([Values(RaiderLevel, GatekeeperLevel, LeviathanLevel, BaronLevel)] int level)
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

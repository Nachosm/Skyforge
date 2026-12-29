using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// A pálya veszélyei és főellensége. A főellenség a pálya alatt a távolban repül előttünk, és
    /// lő felénk; az utolsó hullámban maga is a harctérre ér. Onnan erősebb lövedékekkel tüzel,
    /// és kisebb építményeket küld ellenünk. A féreglyukban a lövések hasadékokból jönnek, és
    /// gravitációs hullámok mozdítják el a járműveinket; ezek főellenség nélkül is előfordulnak.
    /// </summary>
    public class BossController : MonoBehaviour
    {
        // Hangolandó értékek.
        private const float EscapeSpeed = 6f;
        private const float BobHeight = 0.15f;
        private const float BlinksPerSecond = 6f;
        private const float RiftDegreesPerSecond = 220f;

        [SerializeField] private BattleRunner battle;
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private MusicPlayer music;
        [SerializeField] private SoundPlayer sounds;
        [SerializeField] private BattleEffects effects;
        [SerializeField] private CaptainView captain;

        [Tooltip("A távoli hajó helye.")]
        [SerializeField] private Transform distantAnchor;

        [Tooltip("Az ágyú töltését jelzi abban a sorban, ahová lőni fog.")]
        [SerializeField] private GameObject chargeMarker;

        [Tooltip("A nyíló hasadék, ahonnan a lövés jön.")]
        [SerializeField] private Transform riftMarker;

        [Tooltip("Gravitációs hullám alatt látszik; előtte villog.")]
        [SerializeField] private GameObject gravityEffect;

        [Tooltip("A főellenség magja körül látszik, amíg a generátorai működnek.")]
        [SerializeField] private Transform shieldEffect;

        private IonCannon cannon;
        private EnemyDesign projectile;
        private EscortYard<EnemyOrder> yard;
        private TimedEffect gravity;
        private Transform distantShip;
        private Vector3 shipHome;
        private int shotCount;
        private int altitudeIndex;
        private bool hasArrived;
        private bool wasCharging;
        private bool wasWarning;
        private bool wasShielded;

        public bool IsShipVisible => distantShip != null && distantShip.gameObject.activeSelf;
        public bool IsShieldVisible => shieldEffect.gameObject.activeSelf;
        public bool IsCharging => chargeMarker.activeSelf || riftMarker.gameObject.activeSelf;

        private IReadOnlyList<int> RiftColumns => battle.Level.RiftColumns;
        private bool UsesRifts => RiftColumns.Count > 0;

        private void Start()
        {
            HideCharge();
            gravityEffect.SetActive(false);
            shieldEffect.gameObject.SetActive(false);
            LevelDefinition level = battle.Level;
            enabled = level.HasBoss || level.HasShots || level.HasGravityPulses;
            if (level.HasShots)
            {
                cannon = level.CreateCannon();
                projectile = level.BossProjectile;
            }

            if (level.HasBoss)
            {
                distantShip = Instantiate(level.DistantBoss, distantAnchor).transform;
                shipHome = distantShip.position;
            }
            else if (level.HasGravityPulses)
            {
                gravity = level.CreateGravityPulse();
            }

            // A feláramlás nyilai fölfelé haladnak.
            gravityEffect.transform.rotation = Quaternion.Euler(0f, 0f, level.GravityPull < 0 ? 180f : 0f);
        }

        private void Update()
        {
            BattleUnit boss = battle.Simulation.Units.FirstOrDefault(unit => unit.IsBoss);
            if (boss != null && !hasArrived)
            {
                Arrive();
            }

            ShowShield(boss);
            if (distantShip != null)
            {
                MoveDistantShip();
            }

            float battleTime = Time.deltaTime * battle.Pace;
            bool isCalm = battle.IsOver || IsCalm(boss);
            UpdateGravity(battleTime, boss, isCalm);
            if (isCalm || cannon == null || (boss != null && boss.IsEthereal))
            {
                HideCharge();
                return;
            }

            int? row = cannon.Tick(battleTime, IsRowTaken);
            float muzzle = boss != null
                ? boss.X + boss.Structure.LeftmostColumn - 1f
                : ScreenLayout.View.XMax + 0.5f;
            float shotOrigin = UsesRifts ? RiftColumns[shotCount % RiftColumns.Count] : muzzle;
            if (row is int target)
            {
                shotCount++;
                spawner.Fire(projectile, shotOrigin, target);
                sounds.Play(Sound.Deploy);
            }

            if (boss != null)
            {
                BuildEscort(battleTime, muzzle);
            }

            ShowCharge(Mathf.Min(shotOrigin, ScreenLayout.Battle.XMax + 1f));
        }

        private void ShowShield(BattleUnit boss)
        {
            bool isShielded = boss != null && boss.IsShielded;
            if (wasShielded && !isShielded && boss != null)
            {
                sounds.Play(Sound.PerfectBuild);
                captain.AnnounceShieldDown();
            }

            wasShielded = isShielded;
            shieldEffect.gameObject.SetActive(isShielded);
            if (isShielded)
            {
                shieldEffect.position = new Vector3(boss.PartX(boss.Core), boss.PartY(boss.Core), shieldEffect.position.z);
            }
        }

        /// <summary>A szünetben, a főellenség halála után és az utolsó ellenfél nélkül nincs veszély.</summary>
        private bool IsCalm(BattleUnit boss)
        {
            switch (spawner.Schedule.Phase)
            {
                case WavePhase.Break:
                case WavePhase.ClearingBeforeBreak:
                    return true;
                case WavePhase.Finished when battle.Level.HasBoss:
                    return boss == null && hasArrived;
                case WavePhase.Finished:
                    return spawner.Schedule.HasEveryoneArrived && !battle.Simulation.Units.Any(unit => unit.IsEscort);
                default:
                    return false;
            }
        }

        private void Arrive()
        {
            hasArrived = true;
            cannon = battle.Level.CreateFightCannon();
            projectile = battle.Level.FightProjectile;
            yard = battle.Level.CreateEscortYard();
            gravity = battle.Level.HasGravityPulses ? battle.Level.CreateGravityPulse() : null;
            music.PlayFinal();
        }

        /// <summary>A hullám elmozdítja a saját egységeket, a végén pedig a főellenség magasságot vált.</summary>
        private void UpdateGravity(float battleTime, BattleUnit boss, bool isCalm)
        {
            if (gravity == null || isCalm)
            {
                battle.Simulation.GravityPull = 0f;
                gravityEffect.SetActive(false);
                return;
            }

            IReadOnlyList<int> altitudes = battle.Level.BossAltitudes;
            if (gravity.Tick(battleTime) && boss != null && altitudes.Count > 0)
            {
                altitudeIndex = (altitudeIndex + 1) % altitudes.Count;
                boss.MoveBossTo(altitudes[altitudeIndex]);
            }

            if (gravity.IsWarning && !wasWarning)
            {
                sounds.Play(Sound.Alarm);
                captain.WarnOfGravity();
            }

            wasWarning = gravity.IsWarning;
            battle.Simulation.GravityPull = gravity.IsActive ? battle.Level.GravityPull : 0f;
            gravityEffect.SetActive(gravity.IsActive || (gravity.IsWarning && IsBlinkOn));
        }

        private static bool IsBlinkOn => Mathf.Repeat(Time.time * BlinksPerSecond, 1f) < 0.65f;

        /// <summary>A saját építményei sorába nem céloz.</summary>
        private bool IsRowTaken(int row) =>
            battle.Simulation.Units.Any(unit => unit.IsEscort && unit.Occupies(row));

        private void BuildEscort(float battleTime, float rightEdge)
        {
            int escortCount = battle.Simulation.Units.Count(unit => unit.IsEscort);
            if (yard.TryBuild(battleTime, escortCount, out EnemyOrder order))
            {
                BattleUnit escort = spawner.SpawnEscort(order, rightEdge);
                effects.PartHit(new Vector3(rightEdge, escort.Height, 0f));
                sounds.Play(Sound.Place);
            }
        }

        private void ShowCharge(float x)
        {
            if (cannon.IsCharging && !wasCharging)
            {
                sounds.Play(Sound.Warning);
            }

            wasCharging = cannon.IsCharging;
            Transform marker = UsesRifts ? riftMarker : chargeMarker.transform;
            marker.gameObject.SetActive(cannon.IsCharging && (UsesRifts || IsBlinkOn));
            marker.position = new Vector3(x, cannon.TargetRow, marker.position.z);
            if (UsesRifts)
            {
                // A hasadék a lövésig egyre nagyobbra nyílik.
                marker.localScale = Vector3.one * Mathf.Lerp(0.2f, 1f, cannon.ChargeProgress);
                marker.Rotate(0f, 0f, RiftDegreesPerSecond * Time.deltaTime);
            }
        }

        private void HideCharge()
        {
            chargeMarker.SetActive(false);
            riftMarker.gameObject.SetActive(false);
        }

        private void MoveDistantShip()
        {
            if (!hasArrived)
            {
                distantShip.position = shipHome + Vector3.up * (Mathf.Sin(Time.time * 1.7f) * BobHeight);
                return;
            }

            // Megfordul és a harctérre ereszkedik, ezért a távoli mása eltűnik.
            distantShip.position += new Vector3(EscapeSpeed, -EscapeSpeed / 3f, 0f) * Time.deltaTime;
            if (distantShip.position.x > ScreenLayout.View.XMax + 4f)
            {
                distantShip.gameObject.SetActive(false);
            }
        }
    }
}

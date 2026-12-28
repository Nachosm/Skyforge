using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Az üldözött hajó. A pálya alatt a távolban repül előttünk, és ionágyúval lő felénk; az
    /// utolsó hullámban maga is a harctérre ér, és onnan tüzel tovább.
    /// </summary>
    public class BossController : MonoBehaviour
    {
        // Hangolandó értékek.
        private const float EscapeSpeed = 6f;
        private const float BobHeight = 0.15f;
        private const float BlinksPerSecond = 6f;

        [SerializeField] private BattleRunner battle;
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private MusicPlayer music;
        [SerializeField] private SoundPlayer sounds;

        [Tooltip("A távolban menekülő hajó modellje.")]
        [SerializeField] private Transform distantShip;

        [Tooltip("Az ágyú töltését jelzi abban a sorban, ahová lőni fog.")]
        [SerializeField] private GameObject chargeMarker;

        private IonCannon cannon;
        private Vector3 shipHome;
        private bool hasArrived;
        private bool wasCharging;

        public bool IsShipVisible => distantShip.gameObject.activeSelf;
        public bool IsCharging => chargeMarker.activeSelf;

        private void Start()
        {
            chargeMarker.SetActive(false);
            distantShip.gameObject.SetActive(battle.Level.HasBoss);
            if (!battle.Level.HasBoss)
            {
                enabled = false;
                return;
            }

            cannon = battle.Level.CreateCannon();
            shipHome = distantShip.position;
        }

        private void Update()
        {
            BattleUnit boss = battle.Simulation.Units.FirstOrDefault(unit => unit.IsBoss);
            if (boss != null && !hasArrived)
            {
                hasArrived = true;
                music.PlayFinal();
            }

            MoveDistantShip();

            // A szünetben és a főellenség halála után nincs lövés.
            WavePhase phase = spawner.Schedule.Phase;
            bool canShoot = !battle.IsOver && phase != WavePhase.Break && phase != WavePhase.ClearingBeforeBreak &&
                (boss != null || !hasArrived);
            if (!canShoot)
            {
                chargeMarker.SetActive(false);
                return;
            }

            int? row = cannon.Tick(Time.deltaTime * battle.Pace);
            float muzzle = boss != null
                ? boss.X + boss.Structure.LeftmostColumn - 1f
                : ScreenLayout.View.XMax + 0.5f;
            if (row is int target)
            {
                spawner.Fire(battle.Level.BossProjectile, muzzle, target);
                sounds.Play(Sound.Deploy);
            }

            ShowCharge(Mathf.Min(muzzle, ScreenLayout.Battle.XMax + 1f));
        }

        private void ShowCharge(float x)
        {
            if (cannon.IsCharging && !wasCharging)
            {
                sounds.Play(Sound.Warning);
            }

            wasCharging = cannon.IsCharging;
            chargeMarker.SetActive(cannon.IsCharging && Mathf.Repeat(Time.time * BlinksPerSecond, 1f) < 0.65f);
            chargeMarker.transform.position = new Vector3(x, cannon.TargetRow, chargeMarker.transform.position.z);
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

using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// A varázsvilág bűbájai: az altató lelassítja a járműveinket, a boszorkány pedig időnként
    /// köddé válik, és másik magasságban jelenik meg újra. A nagyvárosban ugyanez elektromágneses
    /// impulzus, illetve a báró hologramja.
    /// </summary>
    public class SpellController : MonoBehaviour
    {
        // Hangolandó értékek.
        private const float SleepingSpeed = 0.2f;
        private const float BlinksPerSecond = 6f;
        private const float MistDegreesPerSecond = 90f;

        [SerializeField] private BattleRunner battle;
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private CaptainView captain;
        [SerializeField] private SoundPlayer sounds;

        [Tooltip("Altató alatt látszik; előtte villog.")]
        [SerializeField] private GameObject sleepEffect;

        [Tooltip("Az eltűnt boszorkány helyén kavargó köd.")]
        [SerializeField] private Transform mistEffect;

        [Header("A nagyvárosban ezekkel látszik ugyanez")]
        [SerializeField] private Material pulseMaterial;
        [SerializeField] private Material hologramMaterial;

        private TimedEffect sleep;
        private TimedEffect vanishing;
        private bool wasWarning;
        private bool isCity;
        private int altitudeIndex;

        private void Start()
        {
            sleepEffect.SetActive(false);
            mistEffect.gameObject.SetActive(false);
            LevelDefinition level = battle.Level;
            enabled = level.HasSleepSpells || level.HasVanishingBoss;
            sleep = level.HasSleepSpells ? level.CreateSleepSpell() : null;
            vanishing = level.HasVanishingBoss ? level.CreateVanishing() : null;
            isCity = level.Scenery == Scenery.City;
            if (isCity)
            {
                sleepEffect.GetComponent<Renderer>().sharedMaterial = pulseMaterial;
                mistEffect.GetComponent<Renderer>().sharedMaterial = hologramMaterial;
            }
        }

        private void Update()
        {
            float battleTime = Time.deltaTime * battle.Pace;
            WavePhase phase = spawner.Schedule.Phase;
            bool isCalm = battle.IsOver || phase == WavePhase.Break || phase == WavePhase.ClearingBeforeBreak;
            if (sleep != null)
            {
                UpdateSleep(battleTime, isCalm);
            }

            BattleUnit boss = battle.Simulation.Units.FirstOrDefault(unit => unit.IsBoss);
            if (vanishing != null && boss != null && !battle.IsOver)
            {
                UpdateVanishing(battleTime, boss);
            }
            else
            {
                mistEffect.gameObject.SetActive(false);
            }
        }

        private void UpdateSleep(float battleTime, bool isCalm)
        {
            if (isCalm)
            {
                battle.Simulation.OwnSpeedFactor = 1f;
                sleepEffect.SetActive(false);
                return;
            }

            sleep.Tick(battleTime);
            if (sleep.IsWarning && !wasWarning)
            {
                sounds.Play(Sound.Alarm);
                captain.WarnOfSleep();
            }

            wasWarning = sleep.IsWarning;
            battle.Simulation.OwnSpeedFactor = sleep.IsActive ? SleepingSpeed : 1f;
            bool isBlinkOn = Mathf.Repeat(Time.time * BlinksPerSecond, 1f) < 0.5f;
            sleepEffect.SetActive(sleep.IsActive || (sleep.IsWarning && isBlinkOn));
        }

        private void UpdateVanishing(float battleTime, BattleUnit boss)
        {
            vanishing.Tick(battleTime);
            if (vanishing.IsActive && !boss.IsEthereal)
            {
                IReadOnlyList<int> altitudes = battle.Level.BossAltitudes;
                altitudeIndex = (altitudeIndex + 1) % altitudes.Count;
                boss.MoveBossTo(altitudes[altitudeIndex]);
                captain.AnnounceVanishing();
                sounds.Play(Sound.Supply);
            }

            boss.IsEthereal = vanishing.IsActive;
            mistEffect.gameObject.SetActive(vanishing.IsActive);
            mistEffect.position = new Vector3(boss.PartX(boss.Core), boss.PartY(boss.Core), mistEffect.position.z);
            if (!isCity)
            {
                mistEffect.Rotate(0f, 0f, MistDegreesPerSecond * Time.deltaTime);
            }
        }
    }
}

using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// Az űrállomás és a nagyváros lézerkapui. Zárás előtt villogva jelzik, hol lesz a sugár; a szünetben
    /// kikapcsolnak. A varázsvilágban ugyanez a szabály villámként jelenik meg.
    /// </summary>
    public class LaserGateView : MonoBehaviour
    {
        private const float BlinksPerSecond = 6f;
        private const float WarningWidth = 0.12f;
        private const float FlickerPerSecond = 25f;

        [SerializeField] private BattleRunner battle;
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private SoundPlayer sounds;

        [Tooltip("Egy mező széles és magas sugár; a játék a sorok számára nyújtja.")]
        [SerializeField] private Transform beam;
        [SerializeField] private Transform topEmitter;
        [SerializeField] private Transform bottomEmitter;

        [Header("A varázsvilágban villám csap le egy viharfelhőből")]
        [SerializeField] private Material lightningMaterial;
        [SerializeField] private Transform stormCloud;

        private LaserGate gate;
        private bool isLightning;
        private bool wasWarning;

        public bool IsActive => battle.Simulation.Laser != null;
        public bool IsWarning => gate != null && gate.IsWarning;

        private void Start()
        {
            Hide();
            enabled = battle.Level.HasLaserGates;
            if (enabled)
            {
                gate = battle.Level.CreateLaserGate();
                isLightning = battle.Level.Scenery == Scenery.Magic;
                if (isLightning)
                {
                    beam.GetComponent<Renderer>().sharedMaterial = lightningMaterial;
                }
            }
        }

        private void Update()
        {
            WavePhase phase = spawner.Schedule.Phase;
            bool isCalm = battle.IsOver || phase == WavePhase.Break || phase == WavePhase.ClearingBeforeBreak ||
                (spawner.Schedule.HasEveryoneArrived && !battle.Simulation.Units.Any(unit => unit.Heading == Heading.Left));
            if (isCalm)
            {
                battle.Simulation.Laser = null;
                Hide();
                return;
            }

            gate.Tick(Time.deltaTime * battle.Pace);
            battle.Simulation.Laser = gate.IsActive ? gate.Beam : (LaserBeam?)null;
            if (gate.IsWarning && !wasWarning)
            {
                sounds.Play(Sound.Warning);
            }

            wasWarning = gate.IsWarning;
            Show();
        }

        private void Hide()
        {
            beam.gameObject.SetActive(false);
            topEmitter.gameObject.SetActive(false);
            bottomEmitter.gameObject.SetActive(false);
            stormCloud.gameObject.SetActive(false);
        }

        private void Show()
        {
            bool isVisible = gate.IsActive || gate.IsWarning;
            topEmitter.gameObject.SetActive(isVisible && !isLightning);
            bottomEmitter.gameObject.SetActive(isVisible && !isLightning);
            stormCloud.gameObject.SetActive(isVisible && isLightning);
            beam.gameObject.SetActive(gate.IsActive || (gate.IsWarning && Mathf.Repeat(Time.time * BlinksPerSecond, 1f) < 0.5f));

            LaserBeam place = gate.Beam;
            float bottom = place.LowestRow - 0.5f;
            float top = place.HighestRow + 0.5f;
            float width = gate.IsActive ? 0.8f + 0.2f * Mathf.PerlinNoise(Time.time * FlickerPerSecond, 0f) : WarningWidth;
            beam.localScale = new Vector3(width, top - bottom, 1f);
            beam.position = new Vector3(place.Column, (top + bottom) / 2f, beam.position.z);
            topEmitter.position = new Vector3(place.Column, top, topEmitter.position.z);
            bottomEmitter.position = new Vector3(place.Column, bottom, bottomEmitter.position.z);
            stormCloud.position = new Vector3(place.Column, top, stormCloud.position.z);
        }
    }
}

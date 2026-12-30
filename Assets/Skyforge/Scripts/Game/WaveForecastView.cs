using System.Collections.Generic;
using System.Linq;
using Skyforge.Core;
using UnityEngine;

namespace Skyforge.Game
{
    /// <summary>
    /// A következő hullám sorszáma és ideje, valamint a harctér jobb szélén villogó nyilak
    /// minden szinten, amelyet valamelyik érkező ellenfél elfoglal.
    /// </summary>
    public class WaveForecastView : MonoBehaviour
    {
        /// <summary>Ennyi valós másodperccel a hullám előtt jelez a játék. Hangolandó.</summary>
        public const float WarningSeconds = 10f;

        private const float BlinksPerSecond = 2f;

        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private BattleRunner battle;
        [SerializeField] private TextMesh waveLabel;

        [Tooltip("Kikapcsolt minta; ebből készül minden nyíl.")]
        [SerializeField] private GameObject markerTemplate;

        private readonly List<GameObject> markers = new List<GameObject>();
        private int markedWave;

        public bool IsWarning => !battle.IsOver && spawner.SecondsUntilNextWave <= WarningSeconds;
        public IReadOnlyList<GameObject> Markers => markers;

        private void Update()
        {
            int wave = spawner.Schedule.NextWaveNumber;
            waveLabel.text = DescribeState();
            if (markedWave != wave)
            {
                markedWave = wave;
                PlaceMarkers();
            }

            bool isLit = Mathf.Repeat(Time.time * BlinksPerSecond, 1f) < 0.7f;
            foreach (GameObject marker in markers)
            {
                marker.SetActive(IsWarning && isLit);
            }
        }

        private string DescribeState()
        {
            if (spawner.IsHeld)
            {
                return Localization.Text("Training", "Gyakorlás");
            }

            WaveSchedule<EnemyOrder> schedule = spawner.Schedule;
            switch (schedule.Phase)
            {
                case WavePhase.Finished:
                    return Localization.Text("Last wave!", "Utolsó hullám!");
                case WavePhase.ClearingBeforeBreak:
                    return Localization.Text("Break ahead", "Szünet következik");
            }

            int seconds = Mathf.CeilToInt(spawner.SecondsUntilNextWave);
            return schedule.Phase == WavePhase.Break && !IsWarning
                ? Localization.Text($"Break: {seconds} s", $"Szünet: {seconds} mp")
                : Localization.Text(
                    $"Wave {schedule.NextWaveNumber} / {schedule.WaveCount}: {seconds} s",
                    $"{schedule.NextWaveNumber} / {schedule.WaveCount}. hullám: {seconds} mp");
        }

        private static IEnumerable<float> OccupiedHeights(EnemyDesign design)
        {
            Structure structure = design.CreateStructure();
            float lowest = design.FlightHeight;
            return structure.Parts.Select(part => lowest + part.Cell.Y - structure.LowestRow);
        }

        private void PlaceMarkers()
        {
            foreach (GameObject marker in markers)
            {
                Destroy(marker);
            }

            markers.Clear();
            IEnumerable<float> heights = spawner.Schedule.NextEnemies
                .SelectMany(order => OccupiedHeights(order.Design))
                .Distinct();
            foreach (float height in heights)
            {
                GameObject marker = Instantiate(markerTemplate, transform);
                Vector3 position = marker.transform.position;
                position.y = height;
                marker.transform.position = position;
                markers.Add(marker);
            }
        }
    }
}

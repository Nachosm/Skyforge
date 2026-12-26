using System;
using System.Collections.Generic;

namespace Skyforge.Core
{
    /// <summary>Egy hullám: kik jönnek, és mennyivel az előző hullám után.</summary>
    public class Wave<T>
    {
        public IReadOnlyList<T> Enemies { get; }
        public float Delay { get; }

        public Wave(IReadOnlyList<T> enemies, float delay)
        {
            Enemies = enemies;
            Delay = delay;
        }
    }

    /// <summary>
    /// A hullámok ütemezése játékidőben. A terv végén elölről kezdi, és minden újabb körben
    /// eggyel több ellenfél jön hullámonként, így a játék végtelen, de egyre nehezebb.
    /// </summary>
    public class WaveSchedule<T>
    {
        private readonly IReadOnlyList<Wave<T>> waves;
        private readonly float spacing;
        private readonly Queue<T> arriving = new Queue<T>();
        private float timeUntilNextEnemy;

        /// <param name="spacing">Az egy hullámon belüli ellenfelek közötti idő.</param>
        public WaveSchedule(IReadOnlyList<Wave<T>> waves, float spacing)
        {
            if (waves.Count == 0)
            {
                throw new ArgumentException("Legalább egy hullám kell.", nameof(waves));
            }

            this.waves = waves;
            this.spacing = spacing;
            PrepareWave(1);
        }

        /// <summary>A következő hullám sorszáma, 1-től.</summary>
        public int NextWaveNumber { get; private set; }
        public float TimeUntilNextWave { get; private set; }

        /// <summary>A következő hullám ellenfelei, az érkezés sorrendjében.</summary>
        public IReadOnlyList<T> NextEnemies { get; private set; }

        /// <returns>A most érkező ellenfelek.</returns>
        public List<T> Tick(float deltaTime)
        {
            timeUntilNextEnemy = Math.Max(0f, timeUntilNextEnemy - deltaTime);
            TimeUntilNextWave -= deltaTime;
            if (TimeUntilNextWave <= 0f)
            {
                foreach (T enemy in NextEnemies)
                {
                    arriving.Enqueue(enemy);
                }

                PrepareWave(NextWaveNumber + 1);
            }

            var arrivals = new List<T>();
            if (arriving.Count > 0 && timeUntilNextEnemy <= 0f)
            {
                arrivals.Add(arriving.Dequeue());
                timeUntilNextEnemy = spacing;
            }

            return arrivals;
        }

        private void PrepareWave(int number)
        {
            NextWaveNumber = number;
            Wave<T> wave = waves[(number - 1) % waves.Count];
            TimeUntilNextWave = wave.Delay;

            // A ráadás a hullám elejére kerül: ott a leggyorsabb jön, nem ütközik a társaiba.
            int completedRounds = (number - 1) / waves.Count;
            var enemies = new List<T>();
            for (int i = 0; i < completedRounds; i++)
            {
                enemies.Add(wave.Enemies[0]);
            }

            enemies.AddRange(wave.Enemies);
            NextEnemies = enemies;
        }
    }
}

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

    public enum WavePhase
    {
        /// <summary>Visszaszámlálás a következő hullámig, játékidőben.</summary>
        Countdown,

        /// <summary>Szünet jön, amint a pályán lévő ellenfelek elfogytak.</summary>
        ClearingBeforeBreak,

        /// <summary>Szünet, valós időben; a végén indul a következő hullám.</summary>
        Break,

        /// <summary>Az utolsó hullám is elindult.</summary>
        Finished
    }

    /// <summary>Véges számú hullám ütemezése, néhány hullámonként szünettel.</summary>
    public class WaveSchedule<T>
    {
        private readonly IReadOnlyList<Wave<T>> waves;
        private readonly float spacing;
        private readonly int wavesPerBreak;
        private readonly float breakSeconds;
        private readonly float idleSeconds;
        private readonly Queue<T> arriving = new Queue<T>();
        private float timeUntilNextEnemy;
        private float timeUntilNextWave;
        private float remainingBreak;

        /// <param name="spacing">Az egy hullámon belüli ellenfelek közötti játékidő.</param>
        /// <param name="wavesPerBreak">Ennyi hullámonként van szünet; az utolsó után nincs.</param>
        /// <param name="breakSeconds">A szünet hossza valós másodpercben.</param>
        /// <param name="idleSeconds">
        /// Ha a pálya üres, legfeljebb ennyi valós másodperc múlva jön a következő hullám.
        /// </param>
        public WaveSchedule(
            IReadOnlyList<Wave<T>> waves, float spacing, int wavesPerBreak, float breakSeconds,
            float idleSeconds = float.PositiveInfinity)
        {
            if (waves.Count == 0)
            {
                throw new ArgumentException("Legalább egy hullám kell.", nameof(waves));
            }

            this.waves = waves;
            this.spacing = spacing;
            this.wavesPerBreak = wavesPerBreak;
            this.breakSeconds = breakSeconds;
            this.idleSeconds = idleSeconds;
            timeUntilNextWave = waves[0].Delay;
        }

        public int WaveCount => waves.Count;
        public WavePhase Phase { get; private set; }

        /// <summary>Az eddig elindult hullámok száma.</summary>
        public int LaunchedWaves { get; private set; }

        /// <summary>A következő hullám sorszáma, 1-től.</summary>
        public int NextWaveNumber => LaunchedWaves + 1;

        /// <summary>A szünetekkel elválasztott szakaszok száma.</summary>
        public int StageCount => (waves.Count - 1) / wavesPerBreak + 1;

        /// <summary>
        /// A jelenlegi szakasz, 0-tól. A szünet végén, a következő hullám indulásakor nő.
        /// </summary>
        public int Stage => Math.Max(0, LaunchedWaves - 1) / wavesPerBreak;

        /// <summary>Ennyi szünet kezdődött el vagy következik most.</summary>
        public int BreakNumber => LaunchedWaves / wavesPerBreak;

        /// <summary>A következő hullám ellenfelei, az érkezés sorrendjében; a végén üres.</summary>
        public IReadOnlyList<T> NextEnemies =>
            Phase == WavePhase.Finished ? Array.Empty<T>() : waves[LaunchedWaves].Enemies;

        /// <summary>Az elindult hullámból még nem érkezett meg mindenki.</summary>
        public bool IsWaveArriving => arriving.Count > 0;

        /// <summary>Minden hullám minden ellenfele megérkezett.</summary>
        public bool HasEveryoneArrived => Phase == WavePhase.Finished && arriving.Count == 0;

        /// <summary>A következő hullámig hátralévő valós idő; végtelen, ha még nem tudható.</summary>
        public float SecondsUntilNextWave(float pace) => Phase switch
        {
            WavePhase.Countdown => timeUntilNextWave / pace,
            WavePhase.Break => remainingBreak,
            _ => float.PositiveInfinity
        };

        /// <param name="battleTime">Az eltelt játékidő.</param>
        /// <param name="realTime">Az eltelt valós idő.</param>
        /// <param name="enemiesRemain">Van-e még ellenfél a harctéren.</param>
        /// <returns>A most érkező ellenfelek.</returns>
        public List<T> Tick(float battleTime, float realTime, bool enemiesRemain)
        {
            timeUntilNextEnemy = Math.Max(0f, timeUntilNextEnemy - battleTime);
            switch (Phase)
            {
                case WavePhase.Countdown:
                    if (!enemiesRemain && arriving.Count == 0 && realTime > 0f)
                    {
                        float pace = battleTime / realTime;
                        timeUntilNextWave = Math.Min(timeUntilNextWave, idleSeconds * pace);
                    }

                    timeUntilNextWave -= battleTime;
                    if (timeUntilNextWave <= 0f)
                    {
                        Launch();
                    }

                    break;

                case WavePhase.ClearingBeforeBreak:
                    if (!enemiesRemain && arriving.Count == 0)
                    {
                        Phase = WavePhase.Break;
                        remainingBreak = breakSeconds;
                    }

                    break;

                case WavePhase.Break:
                    remainingBreak -= realTime;
                    if (remainingBreak <= 0f)
                    {
                        Launch();
                    }

                    break;
            }

            var arrivals = new List<T>();
            if (arriving.Count > 0 && timeUntilNextEnemy <= 0f)
            {
                arrivals.Add(arriving.Dequeue());
                timeUntilNextEnemy = spacing;
            }

            return arrivals;
        }

        private void Launch()
        {
            foreach (T enemy in NextEnemies)
            {
                arriving.Enqueue(enemy);
            }

            LaunchedWaves++;
            if (LaunchedWaves == waves.Count)
            {
                Phase = WavePhase.Finished;
                return;
            }

            timeUntilNextWave = waves[LaunchedWaves].Delay;
            Phase = LaunchedWaves % wavesPerBreak == 0 ? WavePhase.ClearingBeforeBreak : WavePhase.Countdown;
        }
    }
}

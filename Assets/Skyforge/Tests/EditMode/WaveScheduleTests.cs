using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class WaveScheduleTests
    {
        private const float Step = 0.125f;

        /// <summary>Négy hullám, kettő után szünettel.</summary>
        private static WaveSchedule<string> Schedule() => new WaveSchedule<string>(
            new[]
            {
                new Wave<string>(new[] { "a" }, 5f),
                new Wave<string>(new[] { "b", "c" }, 10f),
                new Wave<string>(new[] { "d" }, 10f),
                new Wave<string>(new[] { "e" }, 4f)
            },
            spacing: 2f, wavesPerBreak: 2, breakSeconds: 8f);

        private static List<(float time, string enemy)> Run(
            WaveSchedule<string> schedule, float seconds, bool enemiesRemain = false, float pace = 1f)
        {
            var arrivals = new List<(float, string)>();
            for (float time = Step; time <= seconds; time += Step)
            {
                arrivals.AddRange(schedule.Tick(Step * pace, Step, enemiesRemain).Select(enemy => (time, enemy)));
            }

            return arrivals;
        }

        [Test]
        public void Forecast_ShowsTheNextWaveBeforeItArrives()
        {
            WaveSchedule<string> schedule = Schedule();
            Assert.That(schedule.NextWaveNumber, Is.EqualTo(1));
            Assert.That(schedule.NextEnemies, Is.EqualTo(new[] { "a" }));
            Assert.That(schedule.SecondsUntilNextWave(1f), Is.EqualTo(5f));
            Assert.That(schedule.SecondsUntilNextWave(0.5f), Is.EqualTo(10f), "fele tempónál kétszer annyi valós idő");

            Assert.That(Run(schedule, 4f), Is.Empty);
            Assert.That(Run(schedule, 1f).Count, Is.EqualTo(1));
            Assert.That(schedule.NextWaveNumber, Is.EqualTo(2));
            Assert.That(schedule.NextEnemies, Is.EqualTo(new[] { "b", "c" }));
        }

        [Test]
        public void EnemiesOfAWave_ArriveInOrderWithSpacing()
        {
            Assert.That(Run(Schedule(), 18f), Is.EqualTo(new[] { (5f, "a"), (15f, "b"), (17f, "c") }));
        }

        [Test]
        public void Stage_GrowsOnlyWhenTheBreakEnds()
        {
            WaveSchedule<string> schedule = Schedule();
            Assert.That(schedule.StageCount, Is.EqualTo(2));
            Run(schedule, 17f);
            Assert.That(schedule.LaunchedWaves, Is.EqualTo(2));
            Assert.That(schedule.Stage, Is.EqualTo(0));

            Run(schedule, 7.5f);
            Assert.That(schedule.Phase, Is.EqualTo(WavePhase.Break));
            Assert.That(schedule.Stage, Is.EqualTo(0), "a szünetben még nem gyorsul");

            Run(schedule, 2f);
            Assert.That(schedule.LaunchedWaves, Is.EqualTo(3));
            Assert.That(schedule.Stage, Is.EqualTo(1));
            Run(schedule, 5f);
            Assert.That(schedule.Phase, Is.EqualTo(WavePhase.Finished));
            Assert.That(schedule.Stage, Is.EqualTo(1));
        }

        [Test]
        public void Break_StartsWhenTheFieldIsClearAndRunsInRealTime()
        {
            WaveSchedule<string> schedule = Schedule();
            Run(schedule, 17f);
            Assert.That(schedule.Phase, Is.EqualTo(WavePhase.ClearingBeforeBreak));

            Run(schedule, 5f, enemiesRemain: true);
            Assert.That(schedule.Phase, Is.EqualTo(WavePhase.ClearingBeforeBreak));
            Assert.That(float.IsPositiveInfinity(schedule.SecondsUntilNextWave(1f)));

            Run(schedule, Step);
            Assert.That(schedule.Phase, Is.EqualTo(WavePhase.Break));
            Assert.That(schedule.BreakNumber, Is.EqualTo(1));
            Assert.That(schedule.SecondsUntilNextWave(0.4f), Is.EqualTo(8f));

            // A lassú tempó a szünetet nem nyújtja meg, a végén rögtön jön a hullám.
            Assert.That(Run(schedule, 8f, pace: 0.4f), Is.EqualTo(new[] { (8f, "d") }));
            Assert.That(schedule.Phase, Is.EqualTo(WavePhase.Countdown));
        }

        [Test]
        public void EmptyField_BringsTheNextWaveSooner()
        {
            WaveSchedule<string> Impatient() => new WaveSchedule<string>(
                new[] { new Wave<string>(new[] { "a" }, 20f), new Wave<string>(new[] { "b" }, 20f) },
                spacing: 0.5f, wavesPerBreak: 5, breakSeconds: 8f, idleSeconds: 3f);

            Assert.That(Run(Impatient(), 6f, pace: 0.5f), Is.EqualTo(new[] { (3f, "a"), (6f, "b") }));
            Assert.That(Run(Impatient(), 6f, enemiesRemain: true), Is.Empty);
        }

        [Test]
        public void AfterTheLastWave_TheScheduleIsFinished()
        {
            WaveSchedule<string> schedule = Schedule();
            List<(float time, string enemy)> arrivals = Run(schedule, 40f);
            Assert.That(arrivals.Select(arrival => arrival.enemy), Is.EqualTo(new[] { "a", "b", "c", "d", "e" }));
            Assert.That(schedule.Phase, Is.EqualTo(WavePhase.Finished));
            Assert.That(schedule.LaunchedWaves, Is.EqualTo(schedule.WaveCount));
            Assert.That(schedule.HasEveryoneArrived);
            Assert.That(schedule.NextEnemies, Is.Empty);
        }
    }
}

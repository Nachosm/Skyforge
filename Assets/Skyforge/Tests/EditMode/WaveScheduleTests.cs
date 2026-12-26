using System.Collections.Generic;
using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class WaveScheduleTests
    {
        private const float Spacing = 2f;

        private static WaveSchedule<string> Schedule() => new WaveSchedule<string>(
            new[]
            {
                new Wave<string>(new[] { "a" }, 5f),
                new Wave<string>(new[] { "b", "c" }, 10f)
            },
            Spacing);

        private static List<(float time, string enemy)> Run(WaveSchedule<string> schedule, float seconds)
        {
            const float step = 0.125f;
            var arrivals = new List<(float, string)>();
            for (float time = step; time <= seconds; time += step)
            {
                foreach (string enemy in schedule.Tick(step))
                {
                    arrivals.Add((time, enemy));
                }
            }

            return arrivals;
        }

        [Test]
        public void Forecast_ShowsTheNextWaveBeforeItArrives()
        {
            WaveSchedule<string> schedule = Schedule();
            Assert.That(schedule.NextWaveNumber, Is.EqualTo(1));
            Assert.That(schedule.TimeUntilNextWave, Is.EqualTo(5f));
            Assert.That(schedule.NextEnemies, Is.EqualTo(new[] { "a" }));

            Assert.That(Run(schedule, 4f), Is.Empty);
            Assert.That(schedule.TimeUntilNextWave, Is.EqualTo(1f));

            Assert.That(Run(schedule, 1f).Count, Is.EqualTo(1));
            Assert.That(schedule.NextWaveNumber, Is.EqualTo(2));
            Assert.That(schedule.TimeUntilNextWave, Is.EqualTo(10f));
            Assert.That(schedule.NextEnemies, Is.EqualTo(new[] { "b", "c" }));
        }

        [Test]
        public void EnemiesOfAWave_ArriveInOrderWithSpacing()
        {
            Assert.That(Run(Schedule(), 18f), Is.EqualTo(new[] { (5f, "a"), (15f, "b"), (17f, "c") }));
        }

        [Test]
        public void PlanRepeats_WithOneMoreEnemyInEachRound()
        {
            WaveSchedule<string> schedule = Schedule();
            Run(schedule, 15f);
            Assert.That(schedule.NextWaveNumber, Is.EqualTo(3));
            Assert.That(schedule.NextEnemies, Is.EqualTo(new[] { "a", "a" }));

            Run(schedule, 5f);
            Assert.That(schedule.NextEnemies, Is.EqualTo(new[] { "b", "b", "c" }));
        }
    }
}

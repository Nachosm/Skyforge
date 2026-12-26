using System;
using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class VerticalMotionTests
    {
        private static void Simulate(VerticalMotion motion, float target, float seconds, Action afterStep = null)
        {
            int steps = (int)Math.Round(seconds / GameRules.FixedTimeStep);
            for (int i = 0; i < steps; i++)
            {
                motion.Step(target, GameRules.FixedTimeStep);
                afterStep?.Invoke();
            }
        }

        [TestCase(0f)]
        [TestCase(7f)]
        public void LoneSaucer_SettlesAtHeightFive(float startHeight)
        {
            float target = Lift.TargetHeight(TestParts.Build("S"));
            var motion = new VerticalMotion(startHeight);
            Simulate(motion, target, 6f);

            Assert.That(motion.Height, Is.EqualTo(5f).Within(0.01f));
            Assert.That(motion.Velocity, Is.EqualTo(0f).Within(0.01f));
        }

        [Test]
        public void Climb_IsSmoothAndDoesNotOvershoot()
        {
            const float target = 5f;
            var motion = new VerticalMotion(0f);
            float previousHeight = 0f;
            float maxStep = VerticalMotion.MaxSpeed * GameRules.FixedTimeStep + 0.0001f;

            Simulate(motion, target, 6f, () =>
            {
                Assert.That(Math.Abs(motion.Height - previousHeight), Is.LessThanOrEqualTo(maxStep));
                Assert.That(motion.Height, Is.LessThanOrEqualTo(target + 0.001f));
                previousHeight = motion.Height;
            });
        }

        [Test]
        public void WithoutLift_FallsAtLimitedSpeedAndStopsOnTheGround()
        {
            var motion = new VerticalMotion(7f);
            float fastest = 0f;
            Simulate(motion, 0f, 4f, () => fastest = Math.Min(fastest, motion.Velocity));

            Assert.That(fastest, Is.EqualTo(-VerticalMotion.MaxSpeed));
            Assert.That(motion.Height, Is.EqualTo(0f));
            Assert.That(motion.Velocity, Is.EqualTo(0f));
        }

        [Test]
        public void SameInput_GivesExactlyTheSameResult()
        {
            var first = new VerticalMotion(7f);
            var second = new VerticalMotion(7f);
            Simulate(first, 3f, 1.5f);
            Simulate(second, 3f, 1.5f);

            Assert.That(second.Height, Is.EqualTo(first.Height));
            Assert.That(second.Velocity, Is.EqualTo(first.Velocity));
        }
    }
}

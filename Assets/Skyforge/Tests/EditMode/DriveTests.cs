using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class DriveTests
    {
        private const float Tolerance = 0.0001f;

        [TestCase("w", 4f / 1.2f)]
        [TestCase("W", 6f / 1.4f)]
        [TestCase("r", 7f / 1.4f)]
        [TestCase("S", 5f / 1.3f)]
        [TestCase("d", 0f)]
        [TestCase("wd", 4f / 1.7f)]
        [TestCase("ww", 8f / 1.4f)]
        public void TargetSpeed_OnTheGround(string row, float expected)
        {
            Assert.That(Drive.TargetSpeed(TestParts.Build(row), true), Is.EqualTo(expected).Within(Tolerance));
        }

        [Test]
        public void Wheel_DoesNotDriveInTheAir()
        {
            Assert.That(Drive.TargetSpeed(TestParts.Build("w"), false), Is.EqualTo(0f));

            // A rakéta hajt, a kerék csak a tömegével számít.
            Assert.That(Drive.TargetSpeed(TestParts.Build("rw"), false), Is.EqualTo(7f / 1.6f).Within(Tolerance));
        }

        [Test]
        public void Wheel_DrivesOnlyInTheLowestRow()
        {
            Assert.That(Drive.TargetSpeed(TestParts.Build("w", "d"), true), Is.EqualTo(0f));
            Assert.That(Drive.TargetSpeed(TestParts.Build("w", "w"), true), Is.EqualTo(4f / 1.4f).Within(Tolerance));
        }

        [Test]
        public void Approach_ChangesSpeedGraduallyAndStopsAtTheTarget()
        {
            float speed = Drive.Approach(0f, 3f, GameRules.FixedTimeStep);
            Assert.That(speed, Is.GreaterThan(0f).And.LessThan(0.2f));

            for (int i = 0; i < 100; i++)
            {
                speed = Drive.Approach(speed, 3f, GameRules.FixedTimeStep);
            }

            Assert.That(speed, Is.EqualTo(3f));
            Assert.That(Drive.Approach(speed, 0f, GameRules.FixedTimeStep), Is.LessThan(3f).And.GreaterThan(2.8f));
        }
    }
}

using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class CooldownTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void NewCooldown_IsReady()
        {
            var cooldown = new Cooldown();
            Assert.That(cooldown.IsReady);
            Assert.That(cooldown.RemainingFraction, Is.EqualTo(0f));
        }

        [Test]
        public void StartedCooldown_BecomesReadyAfterItsDuration()
        {
            var cooldown = new Cooldown();
            cooldown.Start(2f);
            Assert.That(cooldown.IsReady, Is.False);
            Assert.That(cooldown.RemainingFraction, Is.EqualTo(1f));

            cooldown.Tick(0.5f);
            Assert.That(cooldown.IsReady, Is.False);
            Assert.That(cooldown.RemainingFraction, Is.EqualTo(0.75f).Within(Tolerance));

            cooldown.Tick(5f);
            Assert.That(cooldown.IsReady);
            Assert.That(cooldown.Remaining, Is.EqualTo(0f));
        }

        [Test]
        public void Cooldown_CanBeRestarted()
        {
            var cooldown = new Cooldown();
            cooldown.Start(1f);
            cooldown.Tick(1f);
            cooldown.Start(4f);
            cooldown.Tick(1f);
            Assert.That(cooldown.RemainingFraction, Is.EqualTo(0.75f).Within(Tolerance));
        }
    }
}

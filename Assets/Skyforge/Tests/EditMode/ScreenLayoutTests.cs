using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class ScreenLayoutTests
    {
        [Test]
        public void Grids_HaveSpecifiedSize()
        {
            Assert.That(ScreenLayout.Build.Width, Is.EqualTo(6f));
            Assert.That(ScreenLayout.Build.Height, Is.EqualTo(8f));
            Assert.That(ScreenLayout.Battle.Width, Is.EqualTo(32f));
            Assert.That(ScreenLayout.Battle.Height, Is.EqualTo(8f));
        }

        [Test]
        public void Areas_DoNotOverlap()
        {
            Assert.That(ScreenLayout.Build.Overlaps(ScreenLayout.Battle), Is.False);
            Assert.That(ScreenLayout.Info.Overlaps(ScreenLayout.Battle), Is.False);
            Assert.That(ScreenLayout.Info.Overlaps(ScreenLayout.Build), Is.False);
        }

        [Test]
        public void Areas_AreInsideView()
        {
            Assert.That(ScreenLayout.View.Contains(ScreenLayout.Battle));
            Assert.That(ScreenLayout.View.Contains(ScreenLayout.Build));
            Assert.That(ScreenLayout.View.Contains(ScreenLayout.Info));
        }

        [Test]
        public void BuildGrid_IsInUpperLeftOfView()
        {
            Assert.That(ScreenLayout.Build.XMax, Is.LessThan(ScreenLayout.View.CenterX));
            Assert.That(ScreenLayout.Build.YMin, Is.GreaterThan(ScreenLayout.View.CenterY));
        }
    }
}

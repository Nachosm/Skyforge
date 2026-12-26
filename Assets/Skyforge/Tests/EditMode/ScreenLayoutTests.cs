using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class ScreenLayoutTests
    {
        [Test]
        public void Grids_HaveSpecifiedSize()
        {
            Assert.That(ScreenLayout.Build.Width, Is.EqualTo(7f));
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
            Assert.That(ScreenLayout.Palette.Overlaps(ScreenLayout.Build), Is.False);
            Assert.That(ScreenLayout.Palette.Overlaps(ScreenLayout.Info), Is.False);
        }

        [Test]
        public void Areas_AreInsideView()
        {
            Assert.That(ScreenLayout.View.Contains(ScreenLayout.Battle));
            Assert.That(ScreenLayout.View.Contains(ScreenLayout.Build));
            Assert.That(ScreenLayout.View.Contains(ScreenLayout.Info));
            Assert.That(ScreenLayout.View.Contains(ScreenLayout.Palette));
        }

        [Test]
        public void Palette_IsOneRowOfCellsDirectlyAboveTheBuildColumns()
        {
            Assert.That(ScreenLayout.Palette.XMin, Is.EqualTo(ScreenLayout.Build.XMin));
            Assert.That(ScreenLayout.Palette.XMax, Is.EqualTo(ScreenLayout.Build.XMax));
            Assert.That(ScreenLayout.Palette.Height, Is.EqualTo(1f).Within(0.0001f));
            Assert.That(ScreenLayout.Palette.YMin, Is.GreaterThan(ScreenLayout.Build.YMax));
        }

        [Test]
        public void BuildGrid_IsInUpperLeftOfView()
        {
            Assert.That(ScreenLayout.Build.XMax, Is.LessThan(ScreenLayout.View.CenterX));
            Assert.That(ScreenLayout.Build.CenterY, Is.GreaterThan(ScreenLayout.View.CenterY));
        }
    }
}

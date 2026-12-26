using System.Linq;
using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class StructuralLoadTests
    {
        private const float Tolerance = 0.0001f;

        private static float LoadAt(Structure structure, int x, int y) =>
            StructuralLoad.Compute(structure)[structure.GetPart(new GridCell(x, y))];

        private static GridCell[] OverloadedCells(Structure structure) =>
            StructuralLoad.FindOverloaded(structure).Select(part => part.Cell).ToArray();

        [Test]
        public void Column_CarriesEverythingAboveIt()
        {
            Structure structure = TestParts.Build("d", "d", "w");
            Assert.That(LoadAt(structure, 0, 0), Is.EqualTo(10f).Within(Tolerance));
            Assert.That(LoadAt(structure, 0, 1), Is.EqualTo(5f).Within(Tolerance));
            Assert.That(LoadAt(structure, 0, 2), Is.EqualTo(0f));
        }

        [Test]
        public void LoadExactlyAtTheLimit_DoesNotBreak()
        {
            Assert.That(OverloadedCells(TestParts.Build("d", "d", "w")), Is.Empty);
        }

        [Test]
        public void T03_TooManyDrills_OverloadTheWheel()
        {
            Assert.That(
                OverloadedCells(TestParts.Build("d", "d", "d", "w")),
                Is.EqualTo(new[] { new GridCell(0, 0), new GridCell(0, 1) }));
        }

        [Test]
        public void T04_RocketOnTop_ReducesTheLoad()
        {
            Structure structure = TestParts.Build("R", "d", "d", "d", "w");
            Assert.That(LoadAt(structure, 0, 0), Is.EqualTo(7f).Within(Tolerance));
            Assert.That(OverloadedCells(structure), Is.Empty);
        }

        [Test]
        public void Load_IsNeverNegative()
        {
            Assert.That(LoadAt(TestParts.Build("R", "w"), 0, 0), Is.EqualTo(0f));
        }

        [Test]
        public void OverhangingPart_LoadsThePartItHangsFrom()
        {
            Structure structure = TestParts.Build(
                "wd",
                "w.");
            Assert.That(LoadAt(structure, 0, 1), Is.EqualTo(5f).Within(Tolerance));
            Assert.That(LoadAt(structure, 0, 0), Is.EqualTo(7f).Within(Tolerance));
        }

        [Test]
        public void PartBetweenTwoColumns_IsSharedEqually()
        {
            Structure structure = TestParts.Build(
                "wDw",
                "w.w");
            Assert.That(LoadAt(structure, 0, 0), Is.EqualTo(6f).Within(Tolerance));
            Assert.That(LoadAt(structure, 2, 0), Is.EqualTo(6f).Within(Tolerance));
        }
    }
}

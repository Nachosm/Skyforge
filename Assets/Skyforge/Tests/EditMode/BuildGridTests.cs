using System.Linq;
using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class BuildGridTests
    {
        private static readonly PartStats Wheel = new PartStats(PartType.Wheel, 2f, 2f, 4f, 1f, 10f, 8f, 1f);
        private static readonly PartStats Drill = new PartStats(PartType.Drill, 5f, 5f, 0f, 10f, 6f, 12f, 2f);

        [TestCase(0, 0, true)]
        [TestCase(6, 7, true)]
        [TestCase(-1, 0, false)]
        [TestCase(0, -1, false)]
        [TestCase(7, 0, false)]
        [TestCase(0, 8, false)]
        public void FirstPart_CanBePlacedAnywhereInsideTheGrid(int x, int y, bool expected)
        {
            var grid = new BuildGrid();
            Assert.That(grid.TryPlace(new GridCell(x, y), Wheel), Is.EqualTo(expected));
            Assert.That(grid.PartCount, Is.EqualTo(expected ? 1 : 0));
        }

        [Test]
        public void OccupiedCell_KeepsItsPart()
        {
            var grid = new BuildGrid();
            var cell = new GridCell(2, 3);
            grid.TryPlace(cell, Wheel);

            Assert.That(grid.TryPlace(cell, Drill), Is.False);
            Assert.That(grid.GetPart(cell), Is.EqualTo(Wheel));
            Assert.That(grid.PartCount, Is.EqualTo(1));
        }

        [TestCase(0, 1, true)]
        [TestCase(0, -1, true)]
        [TestCase(1, 0, true)]
        [TestCase(-1, 0, true)]
        [TestCase(1, 1, false)]
        [TestCase(-1, 1, false)]
        [TestCase(2, 0, false)]
        public void NextPart_MustTouchAnotherPartOnOneOfFourSides(int dx, int dy, bool expected)
        {
            var grid = new BuildGrid();
            var first = new GridCell(2, 3);
            grid.TryPlace(first, Wheel);

            Assert.That(grid.CanPlace(first + new GridCell(dx, dy)), Is.EqualTo(expected));
        }

        [Test]
        public void CreateStructure_CopiesThePartsAndKeepsTheGrid()
        {
            var grid = new BuildGrid();
            grid.TryPlace(new GridCell(2, 0), Wheel);
            grid.TryPlace(new GridCell(2, 1), Drill);

            Structure structure = grid.CreateStructure();
            structure.Remove(structure.GetPart(new GridCell(2, 1)));

            Assert.That(structure.Parts.Single().Stats, Is.EqualTo(Wheel));
            Assert.That(grid.PartCount, Is.EqualTo(2));
            Assert.That(grid.GetPart(new GridCell(2, 1)), Is.EqualTo(Drill));
        }

        [Test]
        public void WholeGrid_CanBeFilled()
        {
            var grid = new BuildGrid();
            for (int y = 0; y < GameRules.BuildRows; y++)
            {
                for (int x = 0; x < GameRules.BuildColumns; x++)
                {
                    Assert.That(grid.TryPlace(new GridCell(x, y), Wheel));
                }
            }

            Assert.That(grid.PartCount, Is.EqualTo(56));
        }
    }
}

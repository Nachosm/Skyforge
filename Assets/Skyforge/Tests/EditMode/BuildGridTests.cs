using System.Linq;
using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class BuildGridTests
    {
        private static readonly PartStats Wheel = new PartStats(PartType.Wheel, 2f, 2f, 4f, 1f, 10f, 8f, 1f);
        private static readonly PartStats Drill = new PartStats(PartType.Drill, 5f, 5f, 0f, 10f, 6f, 12f, 2f);

        [Test]
        public void FirstPart_FallsToTheBottomOfAnyColumn()
        {
            for (int column = 0; column < GameRules.BuildColumns; column++)
            {
                var grid = new BuildGrid();
                Assert.That(grid.TryDrop(column, Wheel));
                Assert.That(grid.GetPart(new GridCell(column, 0)), Is.EqualTo(Wheel));
            }
        }

        [Test]
        public void NextPart_LandsOnTopOfTheColumn()
        {
            var grid = new BuildGrid();
            grid.TryDrop(2, Wheel);
            Assert.That(grid.LandingCell(2), Is.EqualTo(new GridCell(2, 1)));

            Assert.That(grid.TryDrop(2, Drill));
            Assert.That(grid.GetPart(new GridCell(2, 0)), Is.EqualTo(Wheel));
            Assert.That(grid.GetPart(new GridCell(2, 1)), Is.EqualTo(Drill));
            Assert.That(grid.PartCount, Is.EqualTo(2));
        }

        [TestCase(1, true)]
        [TestCase(2, true)]
        [TestCase(3, true)]
        [TestCase(0, false)]
        [TestCase(4, false)]
        public void NextPart_MustTouchAnotherPart(int column, bool expected)
        {
            var grid = new BuildGrid();
            grid.TryDrop(2, Wheel);
            Assert.That(grid.CanDrop(column), Is.EqualTo(expected));
            Assert.That(grid.TryDrop(column, Drill), Is.EqualTo(expected));
            Assert.That(grid.PartCount, Is.EqualTo(expected ? 2 : 1));
        }

        [Test]
        public void FullColumn_AcceptsNoMoreParts()
        {
            var grid = new BuildGrid();
            for (int i = 0; i < GameRules.BuildRows; i++)
            {
                Assert.That(grid.TryDrop(0, Wheel));
            }

            Assert.That(grid.TryDrop(0, Wheel), Is.False);
            Assert.That(grid.PartCount, Is.EqualTo(GameRules.BuildRows));
        }

        [Test]
        public void CreateStructure_CopiesThePartsAndKeepsTheGrid()
        {
            var grid = new BuildGrid();
            grid.TryDrop(2, Wheel);
            grid.TryDrop(2, Drill);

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
                    Assert.That(grid.TryDrop(x, Wheel));
                }
            }

            Assert.That(grid.PartCount, Is.EqualTo(56));
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Skyforge.Core;

namespace Skyforge.Tests
{
    public class StructureTests
    {
        private static readonly PartStats Stats = new PartStats(PartType.Wheel, 2f, 2f, 4f, 1f, 10f, 8f, 1f);

        /// <summary>
        /// Szerkezet rajzból: minden '#' egy alkatrész, az utolsó sor a legalsó (y = 0).
        /// </summary>
        private static Structure Build(params string[] rows) => new Structure(PartsOf(rows));

        private static List<StructurePart> PartsOf(params string[] rows)
        {
            var parts = new List<StructurePart>();
            for (int row = 0; row < rows.Length; row++)
            {
                for (int x = 0; x < rows[row].Length; x++)
                {
                    if (rows[row][x] == '#')
                    {
                        parts.Add(new StructurePart(new GridCell(x, rows.Length - 1 - row), Stats));
                    }
                }
            }

            return parts;
        }

        private static void RemoveAt(Structure structure, int x, int y) =>
            Assert.That(structure.Remove(structure.GetPart(new GridCell(x, y))));

        private static GridCell[] CellsOf(Structure structure) =>
            structure.Parts.Select(part => part.Cell).ToArray();

        [Test]
        public void Neighbours_AreOnlyInTheFourDirections()
        {
            Structure structure = Build(
                "###",
                "###",
                "###");

            StructurePart centre = structure.GetPart(new GridCell(1, 1));
            Assert.That(
                structure.GetNeighbours(centre).Select(part => part.Cell),
                Is.EquivalentTo(new[]
                {
                    new GridCell(1, 2), new GridCell(1, 0), new GridCell(0, 1), new GridCell(2, 1)
                }));

            StructurePart corner = structure.GetPart(new GridCell(0, 0));
            Assert.That(structure.GetNeighbours(corner).Count(), Is.EqualTo(2));
        }

        [Test]
        public void ConnectedStructure_IsOneComponent()
        {
            Structure structure = Build(
                "###",
                "#..",
                "###");

            Assert.That(structure.FindComponents().Count, Is.EqualTo(1));
        }

        [Test]
        public void DiagonalParts_AreSeparateComponents()
        {
            Structure structure = Build(
                ".#",
                "#.");

            Assert.That(structure.FindComponents().Count, Is.EqualTo(2));
        }

        [Test]
        public void RemovingALinkPart_SplitsTheStructure()
        {
            Structure structure = Build(
                "##.##",
                ".###.");
            StructurePart left = structure.GetPart(new GridCell(0, 1));

            RemoveAt(structure, 2, 0);
            List<Structure> components = structure.FindComponents();

            Assert.That(components.Count, Is.EqualTo(2));
            Assert.That(CellsOf(components[0]), Is.EqualTo(new[]
            {
                new GridCell(1, 0), new GridCell(0, 1), new GridCell(1, 1)
            }));
            Assert.That(CellsOf(components[1]), Is.EqualTo(new[]
            {
                new GridCell(3, 0), new GridCell(3, 1), new GridCell(4, 1)
            }));
            Assert.That(components[0].GetPart(new GridCell(0, 1)), Is.SameAs(left));
        }

        [Test]
        public void RemovingTheCentreOfACross_LeavesFourComponents()
        {
            Structure structure = Build(
                ".#.",
                "###",
                ".#.");

            RemoveAt(structure, 1, 1);
            Assert.That(structure.FindComponents().Count, Is.EqualTo(4));
        }

        [Test]
        public void RemovingOnePartOfARing_KeepsItConnected()
        {
            Structure structure = Build(
                "###",
                "#.#",
                "###");

            RemoveAt(structure, 1, 0);
            List<Structure> components = structure.FindComponents();
            Assert.That(components.Count, Is.EqualTo(1));
            Assert.That(components[0].Parts.Count, Is.EqualTo(7));
        }

        [Test]
        public void RemovingTheLastPart_LeavesNoComponents()
        {
            Structure structure = Build("#");
            RemoveAt(structure, 0, 0);
            Assert.That(structure.Parts, Is.Empty);
            Assert.That(structure.FindComponents(), Is.Empty);
        }

        [Test]
        public void Remove_IgnoresPartsThatAreNotInTheStructure()
        {
            Structure structure = Build("##");
            StructurePart part = structure.GetPart(new GridCell(0, 0));
            var stranger = new StructurePart(new GridCell(1, 0), Stats);

            Assert.That(structure.Remove(part), Is.True);
            Assert.That(structure.Remove(part), Is.False);
            Assert.That(structure.Remove(stranger), Is.False);
            Assert.That(structure.Parts.Count, Is.EqualTo(1));
        }

        [Test]
        public void PartOrder_DoesNotDependOnTheBuildOrder()
        {
            List<StructurePart> parts = PartsOf(
                "#.#",
                "###");
            var structure = new Structure(parts);
            parts.Reverse();
            var reversed = new Structure(parts);

            Assert.That(CellsOf(reversed), Is.EqualTo(CellsOf(structure)));
        }

        [Test]
        public void TwoPartsOnTheSameCell_AreRefused()
        {
            var cell = new GridCell(1, 1);
            Assert.Throws<ArgumentException>(() =>
                new Structure(new[] { new StructurePart(cell, Stats), new StructurePart(cell, Stats) }));
        }
    }
}

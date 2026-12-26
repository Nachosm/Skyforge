using System;
using System.Collections.Generic;

namespace Skyforge.Core
{
    /// <summary>
    /// A talajon álló szerkezet terhelése (a specifikáció P3 pillére). A legalsó sor
    /// támaszkodik a talajra. Minden alkatrész a saját súlyát és a rá jutó terhelést a
    /// talajhoz vezető legrövidebb kapcsolati utakon adja tovább, egyenlően elosztva.
    /// Így a fölső és az oldalt kilógó alkatrészek is a hozzájuk legközelebbi támaszt terhelik.
    /// </summary>
    public static class StructuralLoad
    {
        // Az elosztás kerekítési hibája ne törjön el egy pontosan a határig terhelt alkatrészt.
        private const float Tolerance = 0.0001f;

        /// <summary>Az alkatrészekre jutó terhelés (L), a saját súlyuk nélkül.</summary>
        public static Dictionary<StructurePart, float> Compute(Structure structure)
        {
            var distances = new Dictionary<StructurePart, int>();
            List<StructurePart> order = OrderByDistanceFromGround(structure, distances);

            // Előjeles összegek: a rakéta negatív súlya csökkenti az alatta lévők terhelését.
            var received = new Dictionary<StructurePart, float>();
            foreach (StructurePart part in order)
            {
                received[part] = 0f;
            }

            var supports = new List<StructurePart>();
            for (int i = order.Count - 1; i >= 0; i--)
            {
                StructurePart part = order[i];
                supports.Clear();
                foreach (StructurePart neighbour in structure.GetNeighbours(part))
                {
                    if (distances[neighbour] < distances[part])
                    {
                        supports.Add(neighbour);
                    }
                }

                foreach (StructurePart support in supports)
                {
                    received[support] += (received[part] + part.Stats.Weight) / supports.Count;
                }
            }

            var loads = new Dictionary<StructurePart, float>();
            foreach (StructurePart part in structure.Parts)
            {
                loads[part] = Math.Max(0f, received[part]);
            }

            return loads;
        }

        /// <summary>A teherbírásukon túl terhelt alkatrészek, a szerkezet sorrendjében.</summary>
        public static List<StructurePart> FindOverloaded(Structure structure)
        {
            Dictionary<StructurePart, float> loads = Compute(structure);
            var overloaded = new List<StructurePart>();
            foreach (StructurePart part in structure.Parts)
            {
                if (loads[part] > part.Stats.LoadCapacity + Tolerance)
                {
                    overloaded.Add(part);
                }
            }

            return overloaded;
        }

        private static List<StructurePart> OrderByDistanceFromGround(
            Structure structure, Dictionary<StructurePart, int> distances)
        {
            var order = new List<StructurePart>();
            foreach (StructurePart part in structure.Parts)
            {
                if (part.Cell.Y == structure.LowestRow)
                {
                    distances[part] = 0;
                    order.Add(part);
                }
            }

            for (int i = 0; i < order.Count; i++)
            {
                foreach (StructurePart neighbour in structure.GetNeighbours(order[i]))
                {
                    if (distances.TryAdd(neighbour, distances[order[i]] + 1))
                    {
                        order.Add(neighbour);
                    }
                }
            }

            return order;
        }
    }
}

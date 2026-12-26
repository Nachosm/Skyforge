using System;
using System.Collections.Generic;
using Skyforge.Core;

namespace Skyforge.Tests
{
    /// <summary>
    /// A specifikáció 3. fejezetének kezdőértékei. A tesztek ezekkel számolnak, így az
    /// assetek hangolása nem töri el őket.
    /// </summary>
    public static class TestParts
    {
        private static readonly Dictionary<char, PartStats> StatsByLetter = new Dictionary<char, PartStats>
        {
            ['w'] = new PartStats(PartType.Wheel, 2f, 2f, 4f, 1f, 10f, 8f, 1f),
            ['W'] = new PartStats(PartType.Wheel, 4f, 4f, 6f, 2f, 20f, 15f, 3f),
            ['r'] = new PartStats(PartType.Rocket, -4f, 4f, 7f, 3f, 5f, 6f, 3f),
            ['R'] = new PartStats(PartType.Rocket, -8f, 8f, 11f, 5f, 8f, 10f, 6f),
            ['d'] = new PartStats(PartType.Drill, 5f, 5f, 0f, 10f, 6f, 12f, 2f),
            ['D'] = new PartStats(PartType.Drill, 8f, 8f, 0f, 18f, 10f, 18f, 5f),
            ['S'] = new PartStats(PartType.Saucer, 3f, 3f, 5f, 2f, 12f, 14f, 7f)
        };

        /// <summary>
        /// Szerkezet rajzból. w/W: kis/nagy kerék, r/R: rakéta, d/D: fúró, S: csészealj,
        /// '.': üres mező. Az utolsó sor a legalsó (y = 0).
        /// </summary>
        public static Structure Build(params string[] rows)
        {
            var parts = new List<StructurePart>();
            for (int row = 0; row < rows.Length; row++)
            {
                for (int x = 0; x < rows[row].Length; x++)
                {
                    char letter = rows[row][x];
                    if (letter == '.')
                    {
                        continue;
                    }

                    if (!StatsByLetter.TryGetValue(letter, out PartStats stats))
                    {
                        throw new ArgumentException($"Ismeretlen alkatrészjel: '{letter}'.");
                    }

                    parts.Add(new StructurePart(new GridCell(x, rows.Length - 1 - row), stats));
                }
            }

            return new Structure(parts);
        }
    }
}

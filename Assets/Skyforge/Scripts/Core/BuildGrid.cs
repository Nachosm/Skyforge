using System.Collections.Generic;

namespace Skyforge.Core
{
    /// <summary>
    /// Az építőrács tartalma és a beépítés szabályai. Az alkatrész mindig az oszlop legalsó
    /// szabad mezőjébe esik. A beépített alkatrész nem vehető vissza, ezért eltávolító
    /// művelet szándékosan nincs.
    /// </summary>
    public class BuildGrid
    {
        private readonly PartStats?[,] parts = new PartStats?[GameRules.BuildColumns, GameRules.BuildRows];
        private readonly int[] columnHeights = new int[GameRules.BuildColumns];

        public int PartCount { get; private set; }

        public bool Contains(GridCell cell) =>
            cell.X >= 0 && cell.X < GameRules.BuildColumns &&
            cell.Y >= 0 && cell.Y < GameRules.BuildRows;

        public PartStats? GetPart(GridCell cell) => Contains(cell) ? parts[cell.X, cell.Y] : null;

        /// <summary>Ide esne az alkatrész. Tele oszlopnál a rács fölötti sorba mutat.</summary>
        public GridCell LandingCell(int column) => new GridCell(column, columnHeights[column]);

        /// <summary>Az első alkatrész bármelyik oszlopba eshet, a többinek meglévőhöz kell csatlakoznia.</summary>
        public bool CanDrop(int column)
        {
            GridCell cell = LandingCell(column);
            return Contains(cell) && (PartCount == 0 || HasNeighbour(cell));
        }

        public bool TryDrop(int column, PartStats part)
        {
            if (!CanDrop(column))
            {
                return false;
            }

            parts[column, columnHeights[column]] = part;
            columnHeights[column]++;
            PartCount++;
            return true;
        }

        /// <summary>A rács jelenlegi tartalma önálló szerkezetként; a rács nem változik.</summary>
        public Structure CreateStructure() => new Structure(CreateParts());

        /// <summary>A szerkezet, amely akkor jönne létre, ha az alkatrész most leesne az oszlopba.</summary>
        public Structure CreateStructureWith(int column, PartStats part)
        {
            List<StructurePart> structureParts = CreateParts();
            structureParts.Add(new StructurePart(LandingCell(column), part));
            return new Structure(structureParts);
        }

        private List<StructurePart> CreateParts()
        {
            var structureParts = new List<StructurePart>(PartCount + 1);
            for (int y = 0; y < GameRules.BuildRows; y++)
            {
                for (int x = 0; x < GameRules.BuildColumns; x++)
                {
                    if (parts[x, y] is PartStats stats)
                    {
                        structureParts.Add(new StructurePart(new GridCell(x, y), stats));
                    }
                }
            }

            return structureParts;
        }

        private bool HasNeighbour(GridCell cell)
        {
            foreach (GridCell direction in GridCell.Directions)
            {
                if (GetPart(cell + direction) != null)
                {
                    return true;
                }
            }

            return false;
        }
    }
}

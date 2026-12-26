using System.Collections.Generic;

namespace Skyforge.Core
{
    /// <summary>
    /// Az építőrács tartalma és a beépítés szabályai. A beépített alkatrész nem vehető
    /// vissza, ezért eltávolító művelet szándékosan nincs.
    /// </summary>
    public class BuildGrid
    {
        private readonly PartStats?[,] parts = new PartStats?[GameRules.BuildColumns, GameRules.BuildRows];

        public int PartCount { get; private set; }

        public bool Contains(GridCell cell) =>
            cell.X >= 0 && cell.X < GameRules.BuildColumns &&
            cell.Y >= 0 && cell.Y < GameRules.BuildRows;

        public PartStats? GetPart(GridCell cell) => Contains(cell) ? parts[cell.X, cell.Y] : null;

        /// <summary>Az első alkatrész bárhová kerülhet, a többinek meglévőhöz kell csatlakoznia.</summary>
        public bool CanPlace(GridCell cell) =>
            Contains(cell) &&
            GetPart(cell) == null &&
            (PartCount == 0 || HasNeighbour(cell));

        public bool TryPlace(GridCell cell, PartStats part)
        {
            if (!CanPlace(cell))
            {
                return false;
            }

            parts[cell.X, cell.Y] = part;
            PartCount++;
            return true;
        }

        /// <summary>A rács jelenlegi tartalma önálló szerkezetként; a rács nem változik.</summary>
        public Structure CreateStructure()
        {
            var structureParts = new List<StructurePart>(PartCount);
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

            return new Structure(structureParts);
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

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

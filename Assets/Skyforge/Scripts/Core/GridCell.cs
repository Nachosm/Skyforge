using System;

namespace Skyforge.Core
{
    public readonly struct GridCell : IEquatable<GridCell>
    {
        public static readonly GridCell Up = new GridCell(0, 1);
        public static readonly GridCell Down = new GridCell(0, -1);
        public static readonly GridCell Left = new GridCell(-1, 0);
        public static readonly GridCell Right = new GridCell(1, 0);

        /// <summary>A négy irány, amerre az alkatrészek kapcsolódhatnak.</summary>
        public static readonly GridCell[] Directions = { Up, Down, Left, Right };

        public readonly int X;
        public readonly int Y;

        public GridCell(int x, int y)
        {
            X = x;
            Y = y;
        }

        public static GridCell operator +(GridCell a, GridCell b) => new GridCell(a.X + b.X, a.Y + b.Y);

        public bool Equals(GridCell other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is GridCell other && Equals(other);
        public override int GetHashCode() => (X * 397) ^ Y;
        public override string ToString() => $"({X}, {Y})";
    }
}

using System;
using UnityEngine;

namespace Feature.Grid
{
    [Serializable]
    public struct GridCoord : IEquatable<GridCoord>
    {
        public int x;
        public int y;

        public GridCoord(int x, int y) { this.x = x; this.y = y; }

        public int ManhattanDistance(GridCoord other)
        {
            return Math.Abs(x - other.x) + Math.Abs(y - other.y);
        }

        public bool Equals(GridCoord other)
        {
            return x == other.x && y == other.y;
        }

        public override bool Equals(object obj)
        {
            return obj is GridCoord other && Equals(other);
        }

        public override int GetHashCode()
        {
            return (x * 397) ^ y;
        }

        public static bool operator == (GridCoord a, GridCoord b) => a.Equals(b);
        public static bool operator != (GridCoord a, GridCoord b) => !a.Equals(b);
    }
}

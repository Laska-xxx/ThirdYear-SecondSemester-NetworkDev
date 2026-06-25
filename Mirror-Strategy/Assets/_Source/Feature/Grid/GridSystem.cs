using System.Collections.Generic;
using UnityEngine;

namespace Feature.Grid
{
    public class GridSystem : MonoBehaviour
    {
        [SerializeField] private int width = 8;
        [SerializeField] private int height = 8;
        [SerializeField] private float cellSize = 1f;
        [SerializeField] private Vector3 origin = Vector3.zero;

        public int Width => width;
        public int Height => height;
        public float CellSize => cellSize;

        public bool IsInside(GridCoord coord)
        {
            return coord.x >= 0 && coord.x < width && coord.y >= 0 && coord.y < height;
        }

        public Vector3 CoordToWorld(GridCoord coord)
        {
            return origin + new Vector3((coord.x + 0.5f) * cellSize, (coord.y + 0.5f) * cellSize, 0f);
        }

        public GridCoord WorldToCoord(Vector3 world)
        {
            Vector3 local = world - origin;

            return new GridCoord(Mathf.FloorToInt(local.x / cellSize), Mathf.FloorToInt(local.y / cellSize));
        }

        private static readonly GridCoord[] _neighbourBuffer = new GridCoord[4];

        public GridCoord[] GetNeighbours(GridCoord coord)
        {
            _neighbourBuffer[0] = new GridCoord(coord.x + 1, coord.y);
            _neighbourBuffer[1] = new GridCoord(coord.x - 1, coord.y);
            _neighbourBuffer[2] = new GridCoord(coord.x, coord.y + 1);
            _neighbourBuffer[3] = new GridCoord(coord.x, coord.y - 1);

            return _neighbourBuffer;
        }


        public bool CanMoveTo(GridCoord from, GridCoord to, int moveRange, ICollection<GridCoord> occupied)
        {
            if (!IsInside(to))
                return false;

            if (occupied.Contains(to))
                return false;

            if (from == to)
                return false;

            int dist = ShortestPath(from, to, moveRange, occupied);
            return dist >= 0 && dist <= moveRange;
        }

        public List<GridCoord> GetReachableCells(GridCoord from, int moveRange, ICollection<GridCoord> occupied)
        {
            var visited = new Dictionary<GridCoord, int> { [from] = 0 };
            var queue = new Queue<GridCoord>();
            var result = new List<GridCoord>();
            queue.Enqueue(from);

            while (queue.Count > 0)
            {
                GridCoord current = queue.Dequeue();
                int dist = visited[current];

                if (dist >= moveRange) 
                    continue;

                foreach (var next in GetNeighbours(current))
                {
                    if (!IsInside(next))
                        continue;

                    if (occupied.Contains(next))
                        continue;

                    if (visited.ContainsKey(next))
                        continue;

                    visited[next] = dist + 1;
                    queue.Enqueue(next);
                    result.Add(next);
                }
            }

            return result;
        }

        private int ShortestPath(GridCoord from, GridCoord to, int maxRange, ICollection<GridCoord> occupied)
        {
            var visited = new Dictionary<GridCoord, int> { [from] = 0 };
            var queue = new Queue<GridCoord>();
            queue.Enqueue(from);

            while (queue.Count > 0)
            {
                GridCoord current = queue.Dequeue();
                int dist = visited[current];

                if (current == to)
                    return dist;

                if (dist >= maxRange)
                    continue;

                foreach (var next in GetNeighbours(current))
                {
                    if (!IsInside(next))
                        continue;

                    if (occupied.Contains(next))
                        continue;

                    if (visited.ContainsKey(next))
                        continue;

                    visited[next] = dist + 1;
                    queue.Enqueue(next);
                }
            }

            return -1;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 1f, 1f, 0.25f);

            for (int x = 0; x <= width; x++)
            {
                Gizmos.DrawLine(
                    origin + new Vector3(x * cellSize, 0, 0),
                    origin + new Vector3(x * cellSize, height * cellSize, 0));
            }
                
            for (int y = 0; y <= height; y++)
            {
                Gizmos.DrawLine(
                    origin + new Vector3(0, y * cellSize, 0),
                    origin + new Vector3(width * cellSize, y * cellSize, 0));
            } 
        }
    }
}

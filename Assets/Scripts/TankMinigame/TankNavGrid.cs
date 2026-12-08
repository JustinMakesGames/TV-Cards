using System.Collections.Generic;
using UnityEngine;

public class TankNavGrid : MonoBehaviour
{
    [SerializeField] private Vector2 arenaMin = new Vector2(-9.6f, -4.2f);
    [SerializeField] private Vector2 arenaMax = new Vector2(9.6f, 6.2f);
    [SerializeField] private float cellSize = 0.4f;
    [SerializeField] private float clearance = 0.75f;

    private bool[,] _blocked;
    private int _width;
    private int _height;
    private bool _built;

    private static readonly Vector2Int[] Neighbours =
    {
        new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1),
        new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
    };

    public Vector2 ArenaMin => arenaMin;
    public Vector2 ArenaMax => arenaMax;

    private void Start()
    {
        Build();
    }

    public void Build()
    {
        Physics2D.SyncTransforms();

        _width = Mathf.CeilToInt((arenaMax.x - arenaMin.x) / cellSize) + 1;
        _height = Mathf.CeilToInt((arenaMax.y - arenaMin.y) / cellSize) + 1;
        _blocked = new bool[_width, _height];

        for (int x = 0; x < _width; x++)
            for (int y = 0; y < _height; y++)
                _blocked[x, y] = IsObstacleAt(CellToWorld(new Vector2Int(x, y)), clearance);

        _built = true;
    }

    public static bool IsObstacle(Collider2D collider)
    {
        return collider != null && !collider.isTrigger && collider.attachedRigidbody == null;
    }

    private static bool IsObstacleAt(Vector2 point, float radius)
    {
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(point, radius))
            if (IsObstacle(hit)) return true;
        return false;
    }

    public bool IsWalkable(Vector2 point)
    {
        if (!_built) Build();
        Vector2Int cell = WorldToCell(point);
        return InBounds(cell) && !_blocked[cell.x, cell.y] && InsideArena(point);
    }

    public bool InsideArena(Vector2 point)
    {
        return point.x >= arenaMin.x && point.x <= arenaMax.x && point.y >= arenaMin.y && point.y <= arenaMax.y;
    }

    public Vector2 ClampToArena(Vector2 point)
    {
        return new Vector2(Mathf.Clamp(point.x, arenaMin.x, arenaMax.x), Mathf.Clamp(point.y, arenaMin.y, arenaMax.y));
    }

    public bool IsClearLine(Vector2 from, Vector2 to)
    {
        float distance = Vector2.Distance(from, to);
        int steps = Mathf.Max(1, Mathf.CeilToInt(distance / (cellSize * 0.5f)));
        for (int i = 0; i <= steps; i++)
            if (!IsWalkable(Vector2.Lerp(from, to, i / (float)steps))) return false;
        return true;
    }

    public Vector2 NearestWalkable(Vector2 point)
    {
        point = ClampToArena(point);
        if (IsWalkable(point)) return point;

        Vector2Int start = WorldToCell(point);
        for (int radius = 1; radius < Mathf.Max(_width, _height); radius++)
        {
            float best = float.MaxValue;
            Vector2 bestPoint = point;
            bool found = false;

            for (int x = -radius; x <= radius; x++)
            {
                for (int y = -radius; y <= radius; y++)
                {
                    if (Mathf.Abs(x) != radius && Mathf.Abs(y) != radius) continue;
                    Vector2Int cell = start + new Vector2Int(x, y);
                    if (!InBounds(cell) || _blocked[cell.x, cell.y]) continue;

                    Vector2 world = CellToWorld(cell);
                    float distance = (world - point).sqrMagnitude;
                    if (distance < best)
                    {
                        best = distance;
                        bestPoint = world;
                        found = true;
                    }
                }
            }

            if (found) return bestPoint;
        }

        return point;
    }

    public bool FindPath(Vector2 from, Vector2 to, List<Vector2> path)
    {
        if (!_built) Build();
        path.Clear();

        Vector2Int start = WorldToCell(NearestWalkable(from));
        Vector2Int goal = WorldToCell(NearestWalkable(to));

        if (start == goal)
        {
            path.Add(CellToWorld(goal));
            return true;
        }

        int count = _width * _height;
        float[] gScore = new float[count];
        int[] cameFrom = new int[count];
        bool[] closed = new bool[count];
        for (int i = 0; i < count; i++)
        {
            gScore[i] = float.MaxValue;
            cameFrom[i] = -1;
        }

        List<int> open = new List<int>();
        List<float> openScores = new List<float>();
        int startIndex = Index(start);
        int goalIndex = Index(goal);
        gScore[startIndex] = 0f;
        open.Add(startIndex);
        openScores.Add(Heuristic(start, goal));

        while (open.Count > 0)
        {
            int bestSlot = 0;
            for (int i = 1; i < openScores.Count; i++)
                if (openScores[i] < openScores[bestSlot]) bestSlot = i;

            int current = open[bestSlot];
            open.RemoveAt(bestSlot);
            openScores.RemoveAt(bestSlot);

            if (current == goalIndex) break;
            if (closed[current]) continue;
            closed[current] = true;

            Vector2Int cell = new Vector2Int(current % _width, current / _width);
            foreach (Vector2Int step in Neighbours)
            {
                Vector2Int next = cell + step;
                if (!InBounds(next) || _blocked[next.x, next.y]) continue;
                if (step.x != 0 && step.y != 0 && (_blocked[cell.x + step.x, cell.y] || _blocked[cell.x, cell.y + step.y])) continue;

                int nextIndex = Index(next);
                if (closed[nextIndex]) continue;

                float tentative = gScore[current] + (step.x != 0 && step.y != 0 ? 1.4142f : 1f);
                if (tentative >= gScore[nextIndex]) continue;

                gScore[nextIndex] = tentative;
                cameFrom[nextIndex] = current;
                open.Add(nextIndex);
                openScores.Add(tentative + Heuristic(next, goal));
            }
        }

        if (cameFrom[goalIndex] == -1) return false;

        List<Vector2> raw = new List<Vector2>();
        for (int index = goalIndex; index != -1; index = cameFrom[index])
            raw.Add(CellToWorld(new Vector2Int(index % _width, index / _width)));
        raw.Reverse();
        raw[0] = from;

        Smooth(raw, path);
        return true;
    }

    private void Smooth(List<Vector2> raw, List<Vector2> path)
    {
        int anchor = 0;
        while (anchor < raw.Count - 1)
        {
            int furthest = anchor + 1;
            for (int i = raw.Count - 1; i > anchor + 1; i--)
            {
                if (IsClearLine(raw[anchor], raw[i]))
                {
                    furthest = i;
                    break;
                }
            }

            path.Add(raw[furthest]);
            anchor = furthest;
        }
    }

    private static float Heuristic(Vector2Int a, Vector2Int b)
    {
        int dx = Mathf.Abs(a.x - b.x);
        int dy = Mathf.Abs(a.y - b.y);
        return Mathf.Max(dx, dy) + 0.4142f * Mathf.Min(dx, dy);
    }

    private int Index(Vector2Int cell) => cell.y * _width + cell.x;

    private bool InBounds(Vector2Int cell) => cell.x >= 0 && cell.y >= 0 && cell.x < _width && cell.y < _height;

    private Vector2Int WorldToCell(Vector2 point)
    {
        return new Vector2Int(
            Mathf.Clamp(Mathf.RoundToInt((point.x - arenaMin.x) / cellSize), 0, _width - 1),
            Mathf.Clamp(Mathf.RoundToInt((point.y - arenaMin.y) / cellSize), 0, _height - 1));
    }

    private Vector2 CellToWorld(Vector2Int cell)
    {
        return arenaMin + new Vector2(cell.x, cell.y) * cellSize;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector2 size = arenaMax - arenaMin;
        Gizmos.DrawWireCube(arenaMin + size * 0.5f, size);

        if (_blocked == null) return;
        Gizmos.color = new Color(1f, 0f, 0f, 0.35f);
        for (int x = 0; x < _width; x++)
            for (int y = 0; y < _height; y++)
                if (_blocked[x, y]) Gizmos.DrawCube(CellToWorld(new Vector2Int(x, y)), Vector3.one * cellSize * 0.9f);
    }
}

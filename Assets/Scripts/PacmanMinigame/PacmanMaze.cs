using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public enum PacmanDot
{
    None,
    Small,
    Power
}

public class PacmanMaze : MonoBehaviour
{
    public static readonly Vector2Int[] Directions = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

    [Header("Size")]
    [Tooltip("Snaps to 7, 11, 15, 19, 23... so the maze can be mirrored.")]
    [SerializeField] private int width = 23;
    [Tooltip("Snaps to 7, 11, 15, 19, 23... so the maze can be mirrored.")]
    [SerializeField] private int height = 15;
    [Tooltip("Chance that an extra wall is opened. Higher = more open map.")]
    [Range(0f, 1f)]
    [SerializeField] private float extraOpenings = 0.25f;

    [Header("Tilemaps")]
    [SerializeField] private Tilemap wallTilemap;
    [SerializeField] private Tilemap dotTilemap;
    [SerializeField] private Tilemap powerDotTilemap;

    [Header("Tiles")]
    [Tooltip("16 tiles. Index = up 1 + right 2 + down 4 + left 8.")]
    [SerializeField] private TileBase[] wallTiles = new TileBase[16];
    [SerializeField] private TileBase dotTile;
    [SerializeField] private TileBase powerDotTile;

    [Header("Power Dots")]
    [Tooltip("Power dots per quarter of the map, so 1 means 4 in total.")]
    [SerializeField] private int powerDotsPerQuarter = 1;
    [SerializeField] private int powerDotCornerDistance = 6;
    [SerializeField] private float powerDotBlinkSpeed = 6f;

    public int Width => width;
    public int Height => height;
    public int DotsLeft { get; private set; }

    private bool[,] _open;
    private PacmanDot[,] _dots;
    private readonly Queue<Vector2Int> _searchQueue = new Queue<Vector2Int>();

    private int QuarterNodesX => (width + 1) / 4;
    private int QuarterNodesY => (height + 1) / 4;

    private void Awake()
    {
        GenerateMaze();
    }

    private void OnValidate()
    {
        width = SnapSize(width);
        height = SnapSize(height);
    }

    private void Update()
    {
        float alpha = Mathf.Lerp(0.45f, 1f, (Mathf.Sin(Time.time * powerDotBlinkSpeed) + 1f) / 2f);
        powerDotTilemap.color = new Color(1f, 1f, 1f, alpha);
    }

    private static int SnapSize(int size)
    {
        return Mathf.Max(1, Mathf.RoundToInt((size - 3) / 4f)) * 4 + 3;
    }

    [ContextMenu("Generate New Maze")]
    public void GenerateMaze()
    {
        _open = new bool[width, height];

        CarvePaths();
        RemoveDeadEnds();
        OpenExtraWalls();
        DrawWalls();
        SpawnDots(new[] { GetCorner(0, 0), GetCorner(1, 0), GetCorner(0, 1), GetCorner(1, 1) });
    }

    private void CarvePaths()
    {
        bool[,] visited = new bool[QuarterNodesX, QuarterNodesY];
        Stack<Vector2Int> path = new Stack<Vector2Int>();
        Vector2Int start = new Vector2Int(Random.Range(0, QuarterNodesX), Random.Range(0, QuarterNodesY));

        visited[start.x, start.y] = true;
        OpenMirrored(NodeToCell(start));
        path.Push(start);

        while (path.Count > 0)
        {
            Vector2Int node = path.Peek();
            List<Vector2Int> options = new List<Vector2Int>();

            foreach (Vector2Int direction in Directions)
            {
                Vector2Int next = node + direction;
                if (IsQuarterNode(next) && !visited[next.x, next.y]) options.Add(direction);
            }

            if (options.Count == 0)
            {
                path.Pop();
                continue;
            }

            Vector2Int chosen = options[Random.Range(0, options.Count)];
            Vector2Int target = node + chosen;
            visited[target.x, target.y] = true;
            OpenMirrored(NodeToCell(node) + chosen);
            OpenMirrored(NodeToCell(target));
            path.Push(target);
        }
    }

    private void RemoveDeadEnds()
    {
        for (int x = 0; x < QuarterNodesX; x++)
        {
            for (int y = 0; y < QuarterNodesY; y++)
            {
                Vector2Int node = new Vector2Int(x, y);

                while (CountExits(NodeToCell(node)) < 2)
                {
                    List<Vector2Int> closed = GetClosedWalls(node);
                    if (closed.Count == 0) break;
                    OpenMirrored(closed[Random.Range(0, closed.Count)]);
                }
            }
        }
    }

    private void OpenExtraWalls()
    {
        for (int x = 0; x < QuarterNodesX; x++)
        {
            for (int y = 0; y < QuarterNodesY; y++)
            {
                foreach (Vector2Int wall in GetClosedWalls(new Vector2Int(x, y)))
                {
                    if (Random.value < extraOpenings && !LeavesLoosePillar(wall)) OpenMirrored(wall);
                }
            }
        }
    }

    private List<Vector2Int> GetClosedWalls(Vector2Int node)
    {
        List<Vector2Int> closed = new List<Vector2Int>();

        foreach (Vector2Int direction in Directions)
        {
            Vector2Int wall = NodeToCell(node) + direction;
            if (IsQuarterNode(node + direction) && !IsOpen(wall)) closed.Add(wall);
        }
        return closed;
    }

    private bool LeavesLoosePillar(Vector2Int wall)
    {
        Vector2Int side = wall.x % 2 == 0 ? Vector2Int.up : Vector2Int.right;
        return CountExits(wall + side) >= 3 || CountExits(wall - side) >= 3;
    }

    private int CountExits(Vector2Int cell)
    {
        int exits = 0;
        foreach (Vector2Int direction in Directions)
            if (IsOpen(cell + direction)) exits++;
        return exits;
    }

    private bool IsQuarterNode(Vector2Int node)
    {
        return node.x >= 0 && node.y >= 0 && node.x < QuarterNodesX && node.y < QuarterNodesY;
    }

    private static Vector2Int NodeToCell(Vector2Int node)
    {
        return node * 2 + Vector2Int.one;
    }

    private void OpenMirrored(Vector2Int cell)
    {
        foreach (Vector2Int mirrored in GetMirrored(cell)) _open[mirrored.x, mirrored.y] = true;
    }

    private Vector2Int[] GetMirrored(Vector2Int cell)
    {
        int mirrorX = width - 1 - cell.x;
        int mirrorY = height - 1 - cell.y;
        return new[] { cell, new Vector2Int(mirrorX, cell.y), new Vector2Int(cell.x, mirrorY), new Vector2Int(mirrorX, mirrorY) };
    }

    private void DrawWalls()
    {
        wallTilemap.ClearAllTiles();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                if (IsOpen(cell)) continue;

                int shape = 0;
                for (int i = 0; i < Directions.Length; i++)
                    if (IsWall(cell + Directions[i])) shape |= 1 << i;

                wallTilemap.SetTile((Vector3Int)cell, wallTiles[shape]);
            }
        }
    }

    public void SpawnDots(IEnumerable<Vector2Int> cellsToSkip)
    {
        HashSet<Vector2Int> skip = new HashSet<Vector2Int>(cellsToSkip);
        HashSet<Vector2Int> powerCells = PickPowerCells();

        _dots = new PacmanDot[width, height];
        DotsLeft = 0;
        dotTilemap.ClearAllTiles();
        powerDotTilemap.ClearAllTiles();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                if (!IsOpen(cell) || skip.Contains(cell)) continue;

                bool isPower = powerCells.Contains(cell);
                _dots[x, y] = isPower ? PacmanDot.Power : PacmanDot.Small;
                (isPower ? powerDotTilemap : dotTilemap).SetTile((Vector3Int)cell, isPower ? powerDotTile : dotTile);
                DotsLeft++;
            }
        }
    }

    private HashSet<Vector2Int> PickPowerCells()
    {
        List<Vector2Int> options = new List<Vector2Int>();

        for (int x = 1; x < width / 2; x++)
        {
            for (int y = 1; y < height / 2; y++)
            {
                if (_open[x, y] && x + y - 2 >= powerDotCornerDistance) options.Add(new Vector2Int(x, y));
            }
        }

        HashSet<Vector2Int> powerCells = new HashSet<Vector2Int>();
        for (int i = 0; i < powerDotsPerQuarter && options.Count > 0; i++)
        {
            int index = Random.Range(0, options.Count);
            powerCells.UnionWith(GetMirrored(options[index]));
            options.RemoveAt(index);
        }
        return powerCells;
    }

    public PacmanDot CollectDot(Vector2Int cell)
    {
        PacmanDot dot = GetDot(cell);
        if (dot == PacmanDot.None) return dot;

        _dots[cell.x, cell.y] = PacmanDot.None;
        (dot == PacmanDot.Power ? powerDotTilemap : dotTilemap).SetTile((Vector3Int)cell, null);
        DotsLeft--;
        return dot;
    }

    public PacmanDot GetDot(Vector2Int cell)
    {
        return IsInside(cell) ? _dots[cell.x, cell.y] : PacmanDot.None;
    }

    public bool IsInside(Vector2Int cell)
    {
        return cell.x >= 0 && cell.y >= 0 && cell.x < width && cell.y < height;
    }

    public bool IsOpen(Vector2Int cell)
    {
        return IsInside(cell) && _open[cell.x, cell.y];
    }

    private bool IsWall(Vector2Int cell)
    {
        return IsInside(cell) && !_open[cell.x, cell.y];
    }

    public Vector2Int GetCorner(int right, int top)
    {
        return new Vector2Int(right > 0 ? width - 2 : 1, top > 0 ? height - 2 : 1);
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        return wallTilemap.GetCellCenterWorld((Vector3Int)cell);
    }

    public void FillDistances(Vector2Int from, int[,] distances)
    {
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                distances[x, y] = int.MaxValue;

        _searchQueue.Clear();
        _searchQueue.Enqueue(from);
        distances[from.x, from.y] = 0;

        while (_searchQueue.Count > 0)
        {
            Vector2Int cell = _searchQueue.Dequeue();

            foreach (Vector2Int direction in Directions)
            {
                Vector2Int next = cell + direction;
                if (!IsOpen(next) || distances[next.x, next.y] != int.MaxValue) continue;

                distances[next.x, next.y] = distances[cell.x, cell.y] + 1;
                _searchQueue.Enqueue(next);
            }
        }
    }
}

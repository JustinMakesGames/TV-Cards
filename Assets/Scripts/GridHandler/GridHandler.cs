using System.Collections.Generic;
using UnityEngine;


public class GridTileClass
{
    public GameObject gridTile;

    public GridTileClass(GameObject gridTile)
    {
        this.gridTile = gridTile;
    }
}

public class GridHandler : MonoBehaviour
{
    public static GridHandler Instance;

    [SerializeField] private GameObject gridTile;
    [SerializeField] private Transform center;

    [SerializeField] private int gridSize;
    [SerializeField] private float spacing;
    [SerializeField] private Material lineMaterial;
    [SerializeField] private float lineWidth;
    [SerializeField] private Color lineColor = Color.black;
    [Tooltip("How far above the tiles the lines are drawn, so they don't disappear inside the tiles.")]
    [SerializeField] private float lineHeightOffset = 0.01f;

    private Transform _lineHolder;

    [Header("Shop tiles")]
    [Tooltip("Tile prefab with a ShopGridHandler. A few of these get placed randomly at the start of every turn.")]
    [SerializeField] private GameObject shopTile;
    [Min(0)]
    [SerializeField] private int shopTileAmount = 3;

    private GameObject[,] _gridTiles;

    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
        }

        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        center = transform;
        SpawnGrid();
        DrawGridLines();
    }

    

    private void SpawnGrid()
    {
        _gridTiles = new GameObject[gridSize, gridSize];
        float halfSize = gridSize / 2f;

        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                Vector3 position = center.position + new Vector3(
                    (x - halfSize + 0.5f) * spacing,
                    0,
                    (z - halfSize + 0.5f) * spacing
                );

                GameObject gridTileClone = Instantiate(gridTile, position, Quaternion.identity);
                _gridTiles[x, z] = gridTileClone;
            }
        }
    }

    private void DrawGridLines()
    {
        float halfSize = gridSize * spacing / 2f;
        float y = ReturnYAxis();

        _lineHolder = new GameObject("Grid Lines").transform;
        _lineHolder.SetParent(transform, false);

        for (int i = 0; i <= gridSize; i++)
        {
            float offset = -halfSize + i * spacing;

            CreateLine(
                new Vector3(center.position.x + offset, y, center.position.z - halfSize),
                new Vector3(center.position.x + offset, y, center.position.z + halfSize)
            );

            CreateLine(
                new Vector3(center.position.x - halfSize, y, center.position.z + offset),
                new Vector3(center.position.x + halfSize, y, center.position.z + offset)
            );
        }
    }

    private void CreateLine(Vector3 start, Vector3 end)
    {
        GameObject lineObject = new GameObject("Grid Line");
        lineObject.transform.SetParent(_lineHolder, true);
        // Lay the line flat on the board so it looks the same from every camera angle.
        lineObject.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        LineRenderer line = lineObject.AddComponent<LineRenderer>();

        line.positionCount = 2;
        line.SetPosition(0, start);
        line.SetPosition(1, end);

        line.alignment = LineAlignment.TransformZ;
        line.startWidth = lineWidth;
        line.endWidth = lineWidth;
        line.material = lineMaterial;
        line.startColor = lineColor;
        line.endColor = lineColor;
        line.useWorldSpace = true;
        line.numCapVertices = 2;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;
    }

    // World height of the top of the tiles, plus a small offset so the lines sit on top of them
    // instead of being hidden inside them.
    private float ReturnYAxis()
    {
        Collider collider = _gridTiles[0, 0].GetComponentInChildren<Collider>();
        float top = collider ? collider.bounds.max.y : center.position.y;

        return top + lineHeightOffset;
    }

    // Turns every tile back into a normal tile and then places shopTileAmount shop tiles
    // on random spots. Tiles that players stand on always stay normal tiles.
    public void RandomizeShopTiles()
    {
        if (_gridTiles == null) return;

        if (shopTile == null)
        {
            Debug.LogWarning("GridHandler has no shop tile prefab assigned, so no shop tiles were placed.");
            return;
        }

        HashSet<Vector2Int> playerPositions = GetPlayerPositions();
        List<Vector2Int> candidates = new List<Vector2Int>();

        for (int x = 0; x < _gridTiles.GetLength(0); x++)
        {
            for (int z = 0; z < _gridTiles.GetLength(1); z++)
            {
                Vector2Int position = new Vector2Int(x, z);
                if (playerPositions.Contains(position)) continue;
                if (_gridTiles[x, z].TryGetComponent(out GridTile tile) && tile.ReturnPlayer() != null) continue;

                candidates.Add(position);
            }
        }

        HashSet<Vector2Int> shopPositions = new HashSet<Vector2Int>();
        int amount = Mathf.Min(shopTileAmount, candidates.Count);
        for (int i = 0; i < amount; i++)
        {
            int randomIndex = Random.Range(0, candidates.Count);
            shopPositions.Add(candidates[randomIndex]);
            candidates.RemoveAt(randomIndex);
        }

        for (int x = 0; x < _gridTiles.GetLength(0); x++)
        {
            for (int z = 0; z < _gridTiles.GetLength(1); z++)
            {
                bool shouldBeShop = shopPositions.Contains(new Vector2Int(x, z));
                bool isShop = _gridTiles[x, z].GetComponent<ShopGridHandler>() != null;

                if (shouldBeShop != isShop)
                {
                    ReplaceTile(x, z, shouldBeShop ? shopTile : gridTile);
                }
            }
        }
    }

    private void ReplaceTile(int x, int z, GameObject prefab)
    {
        GameObject oldTile = _gridTiles[x, z];
        GameObject newTile = Instantiate(prefab, oldTile.transform.position, oldTile.transform.rotation);

        if (oldTile.TryGetComponent(out GridTile oldGridTile) && newTile.TryGetComponent(out GridTile newGridTile))
        {
            newGridTile.TakeOverFrom(oldGridTile);
        }

        _gridTiles[x, z] = newTile;
        Destroy(oldTile);
    }

    private HashSet<Vector2Int> GetPlayerPositions()
    {
        HashSet<Vector2Int> positions = new HashSet<Vector2Int>();
        if (GameManager.Instance == null || GameManager.Instance.ReturnPlayers() == null) return positions;

        foreach (Transform player in GameManager.Instance.ReturnPlayers())
        {
            if (player != null && player.TryGetComponent(out PlayerData playerData))
            {
                positions.Add(playerData.ReturnPlayerPosition());
            }
        }

        return positions;
    }

    public GameObject[,] ReturnGrid()
    {
        return _gridTiles;
    }
    public Vector3 ReturnPosition(Vector2Int grid)
    {

        Transform tile = _gridTiles[grid.x, grid.y].transform;
        Vector3 position = new Vector3(tile.position.x, tile.position.y + 0.2f, tile.position.z);
        return position;
    }

    public virtual void OnStay()
    {

    }
}

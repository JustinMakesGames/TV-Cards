using System.Collections.Generic;
using UnityEngine;

public class ObstacleRandomizer : MonoBehaviour
{
    [System.Serializable]
    private struct ObstaclePair
    {
        public Transform left;
        public Transform right;
    }

    [SerializeField] private ObstaclePair[] pairs;
    [SerializeField] private Vector2Int pairsToPlace = new Vector2Int(2, 3);

    [Header("Left half of the arena (mirrored to the right)")]
    [SerializeField] private Vector2 areaMin = new Vector2(-8.5f, -3.3f);
    [SerializeField] private Vector2 areaMax = new Vector2(-2f, 5.3f);

    [Header("Spacing")]
    [SerializeField] private Transform[] keepClear;
    [SerializeField] private float keepClearRadius = 3f;
    [SerializeField] private float minSpacing = 4f;
    [SerializeField] private int maxAttempts = 60;

    private void Awake()
    {
        Randomize();
    }

    private void Randomize()
    {
        foreach (ObstaclePair pair in pairs)
        {
            pair.left.gameObject.SetActive(false);
            pair.right.gameObject.SetActive(false);
        }

        List<int> order = new List<int>();
        for (int i = 0; i < pairs.Length; i++) order.Add(i);
        for (int i = order.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (order[i], order[j]) = (order[j], order[i]);
        }

        int amount = Random.Range(pairsToPlace.x, pairsToPlace.y + 1);
        List<Vector2> placed = new List<Vector2>();

        foreach (int index in order)
        {
            if (placed.Count / 2 >= amount) break;
            if (!TryFindSpot(placed, out Vector2 spot)) continue;

            Vector2 mirrored = Mirror(spot);
            Place(pairs[index].left, spot);
            Place(pairs[index].right, mirrored);
            placed.Add(spot);
            placed.Add(mirrored);
        }
    }

    private bool TryFindSpot(List<Vector2> placed, out Vector2 spot)
    {
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            spot = new Vector2(Random.Range(areaMin.x, areaMax.x), Random.Range(areaMin.y, areaMax.y));
            if (IsFree(spot, placed) && IsFree(Mirror(spot), placed)) return true;
        }

        spot = default;
        return false;
    }

    private bool IsFree(Vector2 point, List<Vector2> placed)
    {
        foreach (Transform clear in keepClear)
            if (clear != null && Vector2.Distance(point, clear.position) < keepClearRadius) return false;

        foreach (Vector2 other in placed)
            if (Vector2.Distance(point, other) < minSpacing) return false;

        return true;
    }

    private Vector2 Mirror(Vector2 point)
    {
        float centerX = transform.position.x;
        return new Vector2(centerX - (point.x - centerX), point.y);
    }

    private static void Place(Transform obstacle, Vector2 position)
    {
        obstacle.position = new Vector3(position.x, position.y, obstacle.position.z);
        obstacle.gameObject.SetActive(true);
    }
}

using System.Collections.Generic;
using UnityEngine;

public class PacmanCPU : MonoBehaviour
{
    [SerializeField] private PacmanPlayer player;
    [SerializeField] private PacmanMaze maze;

    [Header("Behaviour")]
    [Tooltip("Chance per step to walk in a random direction. Higher = easier CPU.")]
    [Range(0f, 1f)]
    [SerializeField] private float mistakeChance = 0.08f;
    [SerializeField] private int fleeDistance = 6;
    [SerializeField] private int chaseDistance = 14;
    [Tooltip("How many steps extra the CPU wants to walk to get a power dot.")]
    [SerializeField] private int powerDotInterest = 5;

    private int[,] _distances;
    private int[,] _threatDistances;

    public Vector2Int ChooseDirection(Vector2Int cell)
    {
        _distances ??= new int[maze.Width, maze.Height];
        _threatDistances ??= new int[maze.Width, maze.Height];

        if (Random.value < mistakeChance) return RandomDirection(cell);

        maze.FillDistances(cell, _distances);

        if (!player.IsPowered && TryFlee(cell, out Vector2Int fleeDirection)) return fleeDirection;
        if (player.IsPowered && TryFindVictim(out Vector2Int victimCell)) return FirstStepTo(cell, victimCell);
        if (TryFindDot(out Vector2Int dotCell)) return FirstStepTo(cell, dotCell);

        return RandomDirection(cell);
    }

    private bool TryFlee(Vector2Int cell, out Vector2Int direction)
    {
        direction = Vector2Int.zero;
        PacmanPlayer threat = null;
        int threatDistance = fleeDistance + 1;

        foreach (PacmanPlayer other in PacmanGameManager.Instance.Players)
        {
            if (other == player || !other.IsPowered) continue;

            int distance = DistanceTo(other.NearestCell);
            if (distance >= threatDistance) continue;

            threatDistance = distance;
            threat = other;
        }

        if (threat == null) return false;

        maze.FillDistances(threat.NearestCell, _threatDistances);
        int best = -1;

        foreach (Vector2Int option in PacmanMaze.Directions)
        {
            Vector2Int next = cell + option;
            if (!maze.IsOpen(next)) continue;

            int distance = _threatDistances[next.x, next.y];
            if (distance < best || (distance == best && option != player.Direction)) continue;

            best = distance;
            direction = option;
        }
        return best >= 0;
    }

    private bool TryFindVictim(out Vector2Int victimCell)
    {
        victimCell = Vector2Int.zero;
        int reach = Mathf.Min(chaseDistance, Mathf.FloorToInt(player.PowerTimeLeft * player.Speed));
        bool found = false;

        foreach (PacmanPlayer other in PacmanGameManager.Instance.Players)
        {
            if (other == player || !other.CanBeCaught) continue;

            int distance = DistanceTo(other.NearestCell);
            if (distance == 0 || distance > reach) continue;

            reach = distance;
            victimCell = other.NearestCell;
            found = true;
        }
        return found;
    }

    private bool TryFindDot(out Vector2Int dotCell)
    {
        dotCell = Vector2Int.zero;
        float best = float.MaxValue;

        for (int x = 0; x < maze.Width; x++)
        {
            for (int y = 0; y < maze.Height; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                PacmanDot dot = maze.GetDot(cell);
                if (dot == PacmanDot.None || _distances[x, y] == 0 || _distances[x, y] == int.MaxValue) continue;

                float cost = _distances[x, y] + Random.value * 0.5f;
                if (dot == PacmanDot.Power) cost -= powerDotInterest;
                if (cost >= best) continue;

                best = cost;
                dotCell = cell;
            }
        }
        return best < float.MaxValue;
    }

    private Vector2Int FirstStepTo(Vector2Int from, Vector2Int target)
    {
        Vector2Int cell = target;

        while (DistanceTo(cell) > 1)
        {
            foreach (Vector2Int direction in PacmanMaze.Directions)
            {
                Vector2Int previous = cell + direction;
                if (!maze.IsOpen(previous) || DistanceTo(previous) != DistanceTo(cell) - 1) continue;

                cell = previous;
                break;
            }
        }
        return cell - from;
    }

    private Vector2Int RandomDirection(Vector2Int cell)
    {
        List<Vector2Int> options = new List<Vector2Int>();

        foreach (Vector2Int direction in PacmanMaze.Directions)
            if (maze.IsOpen(cell + direction) && direction != -player.Direction) options.Add(direction);

        return options.Count > 0 ? options[Random.Range(0, options.Count)] : -player.Direction;
    }

    private int DistanceTo(Vector2Int cell)
    {
        return _distances[cell.x, cell.y];
    }
}

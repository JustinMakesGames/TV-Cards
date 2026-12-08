using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(TankPlayer))]
public class TankCPU : MonoBehaviour
{
    [SerializeField] private TankNavGrid navGrid;

    [Header("Targeting")]
    [SerializeField] private Vector2 retargetInterval = new Vector2(2f, 4f);
    [SerializeField] private float noSightPenalty = 4f;
    [SerializeField] private float targetRandomness = 3f;

    [Header("Aiming & Shooting")]
    [SerializeField] private float turretTurnSpeed = 300f;
    [SerializeField] private Vector2 aimErrorRange = new Vector2(4f, 12f);
    [SerializeField] private Vector2 leadRange = new Vector2(0.4f, 0.9f);
    [SerializeField] private float fireAngle = 10f;
    [SerializeField] private Vector2 shotHesitation = new Vector2(0.2f, 0.7f);
    [SerializeField] private float maxShootRange = 14f;
    [SerializeField] private float ballRadius = 0.15f;

    [Header("Movement")]
    [SerializeField] private Vector2 preferredRangeRange = new Vector2(3.5f, 6.5f);
    [SerializeField] private Vector2 thinkInterval = new Vector2(0.25f, 0.5f);
    [SerializeField] private float strafeDistance = 2.5f;
    [SerializeField] private float waypointReach = 0.3f;
    [SerializeField] private float stuckTime = 0.6f;

    [Header("Aggression Over Time")]
    [SerializeField] private float aggressionRampDuration = 30f;
    [SerializeField] private Vector2 firstShotDelay = new Vector2(2.5f, 4.5f);
    [SerializeField] private float calmAimErrorMultiplier = 3f;
    [SerializeField] private float calmExtraShotDelay = 2.5f;
    [SerializeField] private float calmExtraRange = 3f;

    [Header("Dodging")]
    [SerializeField] private Vector2 dodgeChanceRange = new Vector2(0.35f, 0.7f);
    [SerializeField] private float dodgeLookAhead = 3.5f;
    [SerializeField] private float dodgeDistance = 2f;

    private TankPlayer _tank;
    private TankPlayer _target;
    private readonly List<Vector2> _path = new List<Vector2>();
    private int _pathIndex;

    private float _preferredRange;
    private float _aimError;
    private float _lead;
    private float _dodgeChance;
    private float _currentAimOffset;
    private int _strafeSign;

    private float _nextRetarget;
    private float _nextThink;
    private float _nextShot;
    private float _dodgeUntil;
    private readonly HashSet<TankBall> _judgedBalls = new HashSet<TankBall>();

    private Vector2 _lastPosition;
    private float _stuckTimer;
    private float _fightStartTime = -1f;

    public float Aggression => _fightStartTime < 0f ? 0f : Mathf.SmoothStep(0f, 1f, (Time.time - _fightStartTime) / Mathf.Max(0.01f, aggressionRampDuration));
    private float PreferredRange => _preferredRange + Mathf.Lerp(calmExtraRange, 0f, Aggression);

    private void Awake()
    {
        _tank = GetComponent<TankPlayer>();
        if (navGrid == null) navGrid = FindFirstObjectByType<TankNavGrid>();

        _preferredRange = Random.Range(preferredRangeRange.x, preferredRangeRange.y);
        _aimError = Random.Range(aimErrorRange.x, aimErrorRange.y);
        _lead = Random.Range(leadRange.x, leadRange.y);
        _dodgeChance = Random.Range(dodgeChanceRange.x, dodgeChanceRange.y);
        _strafeSign = Random.value < 0.5f ? -1 : 1;
        RollAimOffset();
    }

    private void Update()
    {
        if (!_tank.IsCPU) return;

        if (!_tank.CanControl || _tank.IsEliminated)
        {
            _tank.SetMovement(Vector2.zero);
            return;
        }

        if (_fightStartTime < 0f)
        {
            _fightStartTime = Time.time;
            _nextShot = Time.time + Random.Range(firstShotDelay.x, firstShotDelay.y);
        }

        if (_target == null || !IsValidTarget(_target) || Time.time >= _nextRetarget) PickTarget();

        if (_target == null)
        {
            _tank.SetMovement(Vector2.zero);
            return;
        }

        Aim();
        TryShoot();

        if (Time.time >= _nextThink) Think();
        FollowPath();
    }

    private bool IsValidTarget(TankPlayer other)
    {
        return other != null && other != _tank && other.isActiveAndEnabled && !other.IsEliminated;
    }

    private void PickTarget()
    {
        _nextRetarget = Time.time + Random.Range(retargetInterval.x, retargetInterval.y);

        TankPlayer best = null;
        float bestScore = float.MaxValue;

        foreach (TankPlayer other in FindObjectsByType<TankPlayer>(FindObjectsSortMode.None))
        {
            if (!IsValidTarget(other)) continue;

            float score = Vector2.Distance(transform.position, other.transform.position);
            if (!HasLineOfSight(other)) score += noSightPenalty;
            if (other == _target) score -= 1.5f;
            score += Random.Range(0f, targetRandomness);

            if (score < bestScore)
            {
                bestScore = score;
                best = other;
            }
        }

        if (best != _target) _path.Clear();
        _target = best;
    }

    private Vector2 PredictedTargetPosition()
    {
        Vector2 targetPosition = _target.transform.position;
        float travelTime = Vector2.Distance(transform.position, targetPosition) / Mathf.Max(0.1f, _tank.BallSpeed);
        return targetPosition + _target.Velocity * travelTime * _lead;
    }

    private Vector2 DesiredAim()
    {
        Vector2 toTarget = PredictedTargetPosition() - (Vector2)transform.position;
        if (toTarget == Vector2.zero) return _tank.AimDirection;
        return Quaternion.Euler(0f, 0f, _currentAimOffset) * toTarget.normalized;
    }

    private void Aim()
    {
        Vector2 current = _tank.AimDirection;
        Vector2 desired = DesiredAim();
        float maxRadians = turretTurnSpeed * Mathf.Deg2Rad * Time.deltaTime;
        _tank.SetAim(Vector3.RotateTowards(current, desired, maxRadians, 0f));
    }

    private void TryShoot()
    {
        if (Time.time < _nextShot) return;

        float distance = Vector2.Distance(transform.position, _target.transform.position);
        if (distance > maxShootRange) return;
        if (Vector2.Angle(_tank.AimDirection, DesiredAim()) > fireAngle) return;
        if (!HasLineOfSight(_target)) return;

        _tank.Shoot();
        _nextShot = Time.time + Random.Range(shotHesitation.x, shotHesitation.y) + 0.5f + Mathf.Lerp(calmExtraShotDelay, 0f, Aggression);
        RollAimOffset();
    }

    private void RollAimOffset()
    {
        float error = _aimError * Mathf.Lerp(calmAimErrorMultiplier, 1f, Aggression);
        _currentAimOffset = Random.Range(-error, error);
    }

    private bool HasLineOfSight(TankPlayer other)
    {
        Vector2 from = transform.position;
        Vector2 to = other.transform.position;
        Vector2 direction = to - from;
        float distance = direction.magnitude;
        if (distance < 0.01f) return true;

        RaycastHit2D[] hits = Physics2D.CircleCastAll(from, ballRadius, direction / distance, distance);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider.isTrigger) continue;
            if (hit.rigidbody != null && (hit.rigidbody.gameObject == gameObject || hit.rigidbody.GetComponent<TankBall>() != null)) continue;
            return !TankNavGrid.IsObstacle(hit.collider);
        }

        return true;
    }

    private void Think()
    {
        _nextThink = Time.time + Random.Range(thinkInterval.x, thinkInterval.y);
        if (navGrid == null) return;
        if (Time.time < _dodgeUntil) return;

        if (TryDodge()) return;

        Vector2 position = transform.position;
        Vector2 targetPosition = _target.transform.position;
        Vector2 toTarget = targetPosition - position;
        float distance = toTarget.magnitude;
        Vector2 awayDirection = distance > 0.01f ? -toTarget / distance : Random.insideUnitCircle.normalized;

        Vector2 goal;
        if (!HasLineOfSight(_target) || distance > PreferredRange + 1.5f)
        {
            goal = FindFiringSpot(targetPosition);
        }
        else if (distance < PreferredRange - 1.5f)
        {
            goal = position + awayDirection * 2.5f + Random.insideUnitCircle * 0.75f;
        }
        else
        {
            if (Random.value < 0.15f) _strafeSign = -_strafeSign;
            Vector2 side = new Vector2(-awayDirection.y, awayDirection.x) * _strafeSign;
            goal = position + side * strafeDistance + Random.insideUnitCircle * 0.75f;
            if (!navGrid.IsWalkable(goal))
            {
                _strafeSign = -_strafeSign;
                goal = position - side * strafeDistance;
            }
        }

        SetDestination(goal);
    }

    private Vector2 FindFiringSpot(Vector2 targetPosition)
    {
        Vector2 best = targetPosition;
        float bestScore = float.MaxValue;
        Vector2 position = transform.position;

        for (int i = 0; i < 12; i++)
        {
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            Vector2 candidate = targetPosition + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * PreferredRange;
            if (!navGrid.IsWalkable(candidate)) continue;
            if (!ClearShotBetween(candidate, targetPosition)) continue;

            float score = Vector2.Distance(position, candidate);
            if (score < bestScore)
            {
                bestScore = score;
                best = candidate;
            }
        }

        return best;
    }

    private static bool ClearShotBetween(Vector2 from, Vector2 to)
    {
        Vector2 direction = to - from;
        float distance = direction.magnitude;
        if (distance < 0.01f) return true;

        foreach (RaycastHit2D hit in Physics2D.CircleCastAll(from, 0.2f, direction / distance, distance))
            if (TankNavGrid.IsObstacle(hit.collider)) return false;
        return true;
    }

    private bool TryDodge()
    {
        Vector2 position = transform.position;

        foreach (TankBall ball in FindObjectsByType<TankBall>(FindObjectsSortMode.None))
        {
            if (ball.Owner == _tank || !ball.TryGetComponent(out Rigidbody2D ballBody)) continue;

            Vector2 ballVelocity = ballBody.linearVelocity;
            Vector2 toMe = position - (Vector2)ball.transform.position;
            if (toMe.magnitude > dodgeLookAhead || Vector2.Dot(ballVelocity, toMe) <= 0f) continue;

            Vector2 ballDirection = ballVelocity.normalized;
            Vector2 closest = (Vector2)ball.transform.position + ballDirection * Vector2.Dot(toMe, ballDirection);
            if (Vector2.Distance(closest, position) > 0.9f) continue;

            if (!_judgedBalls.Add(ball)) continue;
            if (Random.value > _dodgeChance) continue;

            Vector2 side = new Vector2(-ballDirection.y, ballDirection.x);
            if (Vector2.Dot(side, position - closest) < 0f) side = -side;

            Vector2 goal = position + side * dodgeDistance;
            if (!navGrid.IsWalkable(goal)) goal = position - side * dodgeDistance;

            SetDestination(goal);
            _dodgeUntil = Time.time + 0.4f;
            return true;
        }

        _judgedBalls.RemoveWhere(ball => ball == null);
        return false;
    }

    private void SetDestination(Vector2 goal)
    {
        goal = navGrid.NearestWalkable(goal);
        if (!navGrid.FindPath(transform.position, goal, _path)) _path.Clear();
        _pathIndex = 0;
    }

    private void FollowPath()
    {
        Vector2 position = transform.position;

        while (_pathIndex < _path.Count && Vector2.Distance(position, _path[_pathIndex]) < waypointReach) _pathIndex++;

        if (_pathIndex >= _path.Count)
        {
            _tank.SetMovement(Vector2.zero);
            _stuckTimer = 0f;
            _lastPosition = position;
            return;
        }

        Vector2 toWaypoint = _path[_pathIndex] - position;
        float slowDown = _pathIndex == _path.Count - 1 ? Mathf.Clamp01(toWaypoint.magnitude / 0.6f) : 1f;
        _tank.SetMovement(toWaypoint.normalized * Mathf.Max(0.35f, slowDown));

        if (Vector2.Distance(position, _lastPosition) < 0.02f)
        {
            _stuckTimer += Time.deltaTime;
            if (_stuckTimer >= stuckTime)
            {
                _stuckTimer = 0f;
                SetDestination(position + Random.insideUnitCircle.normalized * 2.5f);
            }
        }
        else
        {
            _stuckTimer = 0f;
        }

        _lastPosition = position;
    }
}

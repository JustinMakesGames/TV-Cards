using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerOrCPUChecker))]
public class PacmanPlayer : MonoBehaviour
{
    [SerializeField] private PacmanMaze maze;
    [SerializeField] private PacmanScoreUI scoreUI;
    [SerializeField] private PacmanCPU cpu;

    [Header("Spawn Corner")]
    [SerializeField] private bool spawnRight;
    [SerializeField] private bool spawnTop;

    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float poweredSpeed = 5.75f;
    [SerializeField] private float inputDeadzone = 0.4f;
    [Tooltip("How diagonal the stick must be before both directions count as held. 1 = exactly diagonal.")]
    [Range(0f, 1f)]
    [SerializeField] private float diagonalThreshold = 0.6f;

    [Header("Points")]
    [SerializeField] private int pointsPerDot = 1;
    [SerializeField] private int pointsPerPowerDot = 1;

    [Header("Power Up")]
    [SerializeField] private float powerDuration = 6f;
    [SerializeField] private float powerWarningTime = 1.5f;
    [SerializeField] private float poweredScale = 1.2f;
    [SerializeField] private SpriteRenderer aura;

    [Header("Respawn")]
    [SerializeField] private float respawnTime = 3f;
    [SerializeField] private float spawnProtection = 1.5f;

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private Sprite[] eatFrames;
    [SerializeField] private Sprite[] deathFrames;
    [SerializeField] private float eatFrameTime = 0.05f;
    [SerializeField] private float deathFrameTime = 0.09f;

    [Header("Popup")]
    [SerializeField] private TMP_Text popupText;
    [SerializeField] private float popupDuration = 1f;
    [SerializeField] private float popupRise = 0.8f;
    [SerializeField] private Color gainColor = new Color(0.45f, 1f, 0.45f);
    [SerializeField] private Color loseColor = new Color(1f, 0.4f, 0.4f);

    private PlayerOrCPUChecker _checker;
    private Vector2Int _cell;
    private Vector2Int _direction;
    private Vector2Int _wantedDirection;
    private Vector2Int _heldDirection;
    private Vector2Int _secondHeldDirection;
    private float _progress;
    private float _powerUntil;
    private float _protectedUntil;
    private float _eatTimer;
    private Coroutine _popupRoutine;
    private Vector3 _popupPosition;

    public int Score { get; private set; }
    public bool IsDead { get; private set; }
    public bool IsCPU => _checker.PlayerOrCPU() == PlayerOrCPU.CPU;
    public bool IsPowered => !IsDead && Time.time < _powerUntil;
    public bool IsProtected => Time.time < _protectedUntil;
    public bool CanBeCaught => !IsDead && !IsPowered && !IsProtected;
    public float PowerTimeLeft => IsPowered ? _powerUntil - Time.time : 0f;
    public float Speed => IsPowered ? poweredSpeed : speed;
    public Vector2Int Direction => _direction;
    public Vector2Int NearestCell => _progress >= 0.5f ? _cell + _direction : _cell;

    private static bool IsPlaying => PacmanGameManager.Instance != null && PacmanGameManager.Instance.IsPlaying;

    private void Awake()
    {
        _checker = GetComponent<PlayerOrCPUChecker>();

        if (MinigameSession.TryGetMainGamePlayer(name, out Transform mainPlayer) &&
            mainPlayer.TryGetComponent(out PlayerOrCPUChecker mainChecker))
        {
            _checker.SetPlayer(mainChecker.PlayerOrCPU());
        }

        if (IsCPU && TryGetComponent(out PlayerInput playerInput)) playerInput.enabled = false;

        _popupPosition = popupText.transform.localPosition;
        popupText.gameObject.SetActive(false);
        aura.enabled = false;
    }

    private void Start()
    {
        MoveToSpawn();
        scoreUI.SetScore(Score);
        scoreUI.SetPower(0f);
    }

    private void Update()
    {
        if (IsPlaying && !IsDead)
        {
            Move(Speed * Time.deltaTime);
            Collect();
        }

        UpdateVisuals();
    }

    public void MoveCharacter(InputAction.CallbackContext context)
    {
        if (IsCPU) return;

        SetHeldDirections(context.canceled ? Vector2.zero : context.ReadValue<Vector2>());
        if (_heldDirection != Vector2Int.zero) _wantedDirection = _heldDirection;
    }

    private void SetHeldDirections(Vector2 input)
    {
        float x = Mathf.Abs(input.x);
        float y = Mathf.Abs(input.y);
        Vector2Int horizontal = x >= inputDeadzone && x >= y * diagonalThreshold ? new Vector2Int(input.x > 0f ? 1 : -1, 0) : Vector2Int.zero;
        Vector2Int vertical = y >= inputDeadzone && y >= x * diagonalThreshold ? new Vector2Int(0, input.y > 0f ? 1 : -1) : Vector2Int.zero;

        if (horizontal == Vector2Int.zero || vertical == Vector2Int.zero)
        {
            _heldDirection = horizontal + vertical;
            _secondHeldDirection = Vector2Int.zero;
            return;
        }

        bool unchanged = (_heldDirection == horizontal && _secondHeldDirection == vertical) ||
                         (_heldDirection == vertical && _secondHeldDirection == horizontal);
        if (unchanged) return;

        bool verticalIsNewest = _heldDirection == horizontal || (_heldDirection != vertical && _direction.x != 0);
        _heldDirection = verticalIsNewest ? vertical : horizontal;
        _secondHeldDirection = verticalIsNewest ? horizontal : vertical;
    }

    private void Move(float distance)
    {
        if (_progress > 0f && _wantedDirection == -_direction)
        {
            _cell += _direction;
            _direction = -_direction;
            _progress = 1f - _progress;
        }

        while (distance > 0f)
        {
            if (_progress <= 0f)
            {
                ChooseDirection();
                if (_direction == Vector2Int.zero) break;
            }

            float step = Mathf.Min(distance, 1f - _progress);
            _progress += step;
            distance -= step;

            if (_progress >= 0.9999f)
            {
                _cell += _direction;
                _progress = 0f;
            }
        }

        transform.position = Vector3.Lerp(maze.CellToWorld(_cell), maze.CellToWorld(_cell + _direction), _progress);
    }

    private void ChooseDirection()
    {
        if (IsCPU) _wantedDirection = cpu.ChooseDirection(_cell);
        else if (_heldDirection != Vector2Int.zero) _wantedDirection = _heldDirection;

        if (CanGo(_wantedDirection))
            _direction = _wantedDirection;
        else if (CanGo(_secondHeldDirection))
            _direction = _secondHeldDirection;
        else if (!maze.IsOpen(_cell + _direction))
            _direction = Vector2Int.zero;
    }

    private bool CanGo(Vector2Int direction)
    {
        return direction != Vector2Int.zero && maze.IsOpen(_cell + direction);
    }

    private void Collect()
    {
        switch (maze.CollectDot(NearestCell))
        {
            case PacmanDot.Small:
                AddScore(pointsPerDot);
                break;
            case PacmanDot.Power:
                AddScore(pointsPerPowerDot);
                _powerUntil = Time.time + powerDuration;
                break;
        }
    }

    private void AddScore(int amount)
    {
        Score = Mathf.Max(0, Score + amount);
        scoreUI.SetScore(Score);
    }

    public void StealFrom(PacmanPlayer victim, int amount)
    {
        int stolen = Mathf.Min(amount, victim.Score);

        victim.AddScore(-stolen);
        AddScore(stolen);

        if (stolen > 0)
        {
            ShowPopup($"+{stolen}", gainColor, 1f);
            victim.ShowPopup($"-{stolen}", loseColor, -1f);
        }

        victim.Die();
    }

    private void Die()
    {
        IsDead = true;
        _powerUntil = 0f;
        StartCoroutine(DieAndRespawn());
    }

    private IEnumerator DieAndRespawn()
    {
        float respawnAt = Time.time + respawnTime;

        body.flipX = false;
        body.enabled = true;
        body.transform.localRotation = Quaternion.identity;

        foreach (Sprite frame in deathFrames)
        {
            body.sprite = frame;
            yield return new WaitForSeconds(deathFrameTime);
        }

        body.enabled = false;

        while (Time.time < respawnAt)
        {
            scoreUI.SetRespawn(Mathf.CeilToInt(respawnAt - Time.time));
            yield return null;
        }

        scoreUI.SetRespawn(0);
        MoveToSpawn();
        IsDead = false;
        _protectedUntil = Time.time + spawnProtection;
    }

    private void MoveToSpawn()
    {
        _cell = maze.GetCorner(spawnRight ? 1 : 0, spawnTop ? 1 : 0);
        _direction = Vector2Int.zero;
        _wantedDirection = Vector2Int.zero;
        _progress = 0f;
        transform.position = maze.CellToWorld(_cell);

        body.enabled = true;
        body.sprite = eatFrames[0];
        body.flipX = spawnRight;
        body.transform.localRotation = Quaternion.identity;
    }

    private void UpdateVisuals()
    {
        bool powered = IsPowered;
        bool warning = powered && PowerTimeLeft < powerWarningTime;

        aura.enabled = powered && (!warning || Mathf.Repeat(Time.time, 0.2f) < 0.1f);
        if (powered) aura.transform.localRotation = Quaternion.Euler(0f, 0f, Time.time * 120f);
        scoreUI.SetPower(PowerTimeLeft / powerDuration);

        float targetScale = powered ? poweredScale : 1f;
        body.transform.localScale = Vector3.one * Mathf.MoveTowards(body.transform.localScale.x, targetScale, Time.deltaTime * 2f);

        if (IsDead) return;

        body.enabled = !IsProtected || Mathf.Repeat(Time.time, 0.2f) < 0.12f;

        if (_direction == Vector2Int.zero || !IsPlaying) return;

        body.flipX = _direction.x < 0;
        body.transform.localRotation = Quaternion.Euler(0f, 0f, _direction.y * 90f);

        _eatTimer += Time.deltaTime;
        int step = Mathf.FloorToInt(_eatTimer / eatFrameTime);
        body.sprite = eatFrames[Mathf.RoundToInt(Mathf.PingPong(step, eatFrames.Length - 1))];
    }

    private void ShowPopup(string text, Color color, float side)
    {
        if (_popupRoutine != null) StopCoroutine(_popupRoutine);
        _popupRoutine = StartCoroutine(PopupRoutine(text, color, side));
    }

    private IEnumerator PopupRoutine(string text, Color color, float side)
    {
        popupText.text = text;
        popupText.gameObject.SetActive(true);

        for (float time = 0f; time < popupDuration; time += Time.deltaTime)
        {
            float progress = time / popupDuration;
            popupText.transform.localPosition = (_popupPosition + Vector3.up * (popupRise * progress)) * side;
            popupText.color = new Color(color.r, color.g, color.b, 1f - progress * progress);
            yield return null;
        }

        popupText.gameObject.SetActive(false);
    }
}

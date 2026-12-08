using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerOrCPUChecker))]
[RequireComponent(typeof(Rigidbody2D))]
public class TankPlayer : MonoBehaviour
{
    [Tooltip("Name of the main game player this tank belongs to, e.g. RedPlayer.")]
    [SerializeField] private string mainPlayerName = "RedPlayer";

    private PlayerOrCPUChecker _checker;

    public PlayerData MainPlayer { get; private set; }
    public string PlayerName => mainPlayerName;
    public PlayerOrCPU PlayerOrCPU => _checker.PlayerOrCPU();
    public bool IsCPU => PlayerOrCPU == PlayerOrCPU.CPU;

    //Player controls

    [SerializeField] private float tankSpeed = 3f;
    [SerializeField] private Transform body;
    [SerializeField] private float bodyTurnSpeed = 720f;
    private Vector2 _movement;
    private InputAction _moveAction;
    private Rigidbody2D _rb;

    private bool _isMoving;

    [Header("Aiming & Shooting")]
    [SerializeField] private Transform gun;
    [SerializeField] private TankBall ballPrefab;
    [SerializeField] private float muzzleDistance = 0.65f;
    [SerializeField] private float ballSpeed = 8f;
    [SerializeField] private float shootCooldown = 0.5f;
    [SerializeField] private float stickDeadzone = 0.3f;

    [Header("Health")]
    [SerializeField] private int maxHearts = 3;
    [SerializeField] private TankHeartsUI heartsUI;

    public int Hearts { get; private set; }
    public bool IsEliminated => Hearts <= 0;

    [Header("Invincibility")]
    [SerializeField] private float invincibilityDuration = 2f;
    [SerializeField] private float flickerInterval = 0.1f;
    [SerializeField] private SpriteRenderer[] flickerRenderers;

    private float _invincibleUntil;

    public bool IsInvincible => Time.time < _invincibleUntil;
    public Vector2 AimDirection => _aimDirection;
    public float BallSpeed => ballSpeed;
    public Vector2 Velocity => _rb != null ? _rb.linearVelocity : Vector2.zero;

    private PlayerInput _playerInput;
    private Vector2 _aimDirection = Vector2.up;
    private float _nextShotTime;

    private void Awake()
    {
        _checker = GetComponent<PlayerOrCPUChecker>();
        Hearts = maxHearts;
        _rb = GetComponent<Rigidbody2D>();
        _rb.freezeRotation = true;
        _playerInput = GetComponent<PlayerInput>();
        if (gun == null) gun = transform.Find("Gun") ?? transform.Find("Base/Gun");
        if (body == null) body = transform.Find("Base");
        _aimDirection = transform.up;

        if (MinigameSession.TryGetMainGamePlayer(mainPlayerName, out Transform mainPlayer))
        {
            MainPlayer = mainPlayer.GetComponent<PlayerData>();
            if (mainPlayer.TryGetComponent(out PlayerOrCPUChecker mainChecker))
                _checker.SetPlayer(mainChecker.PlayerOrCPU());
        }
        else if (MinigameSession.IsRunning)
        {
            Debug.LogWarning($"{name}: no main game player called '{mainPlayerName}' was found.", this);
        }

        Debug.Log($"{name} belongs to {mainPlayerName} ({PlayerOrCPU}{(MainPlayer ? "" : ", test mode")}).", this);
    }

    private void Reset()
    {
        mainPlayerName = name;
    }

    private void Start()
    {
        if (IsCPU && _playerInput != null) _playerInput.enabled = false;
    }

    public bool CanControl => TankGameManager.Instance == null || TankGameManager.Instance.IsPlaying;

    private void Update()
    {
        if (!CanControl) return;
        if (!IsCPU && UsesMouse()) AimAtMouse();
    }

    private void LateUpdate()
    {
        RotateBody();

        if (gun == null) return;
        float angle = Mathf.Atan2(_aimDirection.y, _aimDirection.x) * Mathf.Rad2Deg - 90f;
        gun.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void MoveCharacter(InputAction.CallbackContext context)
    {
        if (IsCPU) return;

        _moveAction = context.action;

        if (context.canceled)
        {
            _moveAction = null;
            _movement = Vector2.zero;
            _isMoving = false;
        }
    }

    public void SetMovement(Vector2 movement)
    {
        _movement = movement;
        _isMoving = movement != Vector2.zero;
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        if (!CanControl)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        if (_moveAction != null)
        {
            _movement = _moveAction.ReadValue<Vector2>();
            _isMoving = _movement != Vector2.zero;
        }

        _rb.angularVelocity = 0f;
        _rb.linearVelocity = _isMoving ? Vector2.ClampMagnitude(_movement, 1f) * tankSpeed : Vector2.zero;
    }

    private void RotateBody()
    {
        if (body == null || !_isMoving) return;

        float targetAngle = Mathf.Atan2(_movement.y, _movement.x) * Mathf.Rad2Deg - 90f;
        Quaternion target = Quaternion.Euler(0f, 0f, targetAngle);
        body.rotation = Quaternion.RotateTowards(body.rotation, target, bodyTurnSpeed * Time.deltaTime);
    }

    public void TakeHit()
    {
        if (IsEliminated || !CanControl || IsInvincible) return;

        Hearts--;
        if (heartsUI != null) heartsUI.SetHearts(Hearts);

        if (Hearts > 0)
        {
            _invincibleUntil = Time.time + invincibilityDuration;
            StartCoroutine(Flicker());
            return;
        }

        if (TankGameManager.Instance != null) TankGameManager.Instance.EliminatePlayer(transform);
        gameObject.SetActive(false);
    }

    private IEnumerator Flicker()
    {
        bool visible = true;

        while (IsInvincible)
        {
            visible = !visible;
            SetRenderersVisible(visible);
            yield return new WaitForSeconds(flickerInterval);
        }

        SetRenderersVisible(true);
    }

    private void SetRenderersVisible(bool visible)
    {
        foreach (SpriteRenderer spriteRenderer in flickerRenderers)
            spriteRenderer.enabled = visible;
    }

    public void AimCharacter(InputAction.CallbackContext context)
    {
        if (IsCPU || !CanControl || !context.performed || context.control.device is Pointer) return;

        Vector2 stick = context.ReadValue<Vector2>();
        if (stick.sqrMagnitude >= stickDeadzone * stickDeadzone) _aimDirection = stick.normalized;
    }

    public void ShootCharacter(InputAction.CallbackContext context)
    {
        if (IsCPU || !context.performed) return;
        Shoot();
    }

    public void SetAim(Vector2 direction)
    {
        if (direction != Vector2.zero) _aimDirection = direction.normalized;
    }

    public void Shoot()
    {
        if (!CanControl || ballPrefab == null || gun == null || Time.time < _nextShotTime) return;

        _nextShotTime = Time.time + shootCooldown;
        Vector2 direction = gun.up;
        Vector3 spawnPosition = gun.position + (Vector3)(direction * muzzleDistance);
        TankBall ball = Instantiate(ballPrefab, spawnPosition, gun.rotation);
        ball.Launch(this, direction * ballSpeed);
    }

    private bool UsesMouse()
    {
        if (Mouse.current == null) return false;
        return _playerInput == null || !_playerInput.devices.Any(device => device is Gamepad);
    }

    private void AimAtMouse()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane plane = new Plane(Vector3.forward, new Vector3(0f, 0f, transform.position.z));
        if (!plane.Raycast(ray, out float distance)) return;

        Vector2 toMouse = (Vector2)(ray.GetPoint(distance) - transform.position);
        if (toMouse.sqrMagnitude > 0.01f) _aimDirection = toMouse.normalized;
    }
}

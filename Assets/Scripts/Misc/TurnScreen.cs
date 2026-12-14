using UnityEngine;
using UnityEngine.UI;

public class TurnScreen : MonoBehaviour
{
    public static TurnScreen Instance;

    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject screen;
    [SerializeField] private Image border;
    [SerializeField] private Transform stageCamera;
    [SerializeField] private float cameraDistance = 6.5f;
    [SerializeField] private float cameraHeight = 0.7f;
    [SerializeField] private float lookHeight = 0.3f;
    [SerializeField] private float orbitAngle = 8f;
    [SerializeField] private float orbitPeriod = 12f;

    private Transform _player;
    private Vector3 _direction;
    private float _time;

    private void Awake()
    {
        Instance = this;
        Hide();
    }

    public void Show(Transform player)
    {
        _player = player;
        _time = 0;
        _direction = stageCamera.position - player.position;
        _direction.y = 0;
        _direction.Normalize();
        PlaceCamera();

        if (player.TryGetComponent(out PlayerData playerData)) border.color = playerData.playerColor;

        playerCamera.enabled = true;
        screen.SetActive(true);
    }

    private void LateUpdate()
    {
        if (!playerCamera.enabled || !_player) return;

        _time += Time.deltaTime;
        PlaceCamera();
    }

    private void PlaceCamera()
    {
        float angle = Mathf.Sin(_time / orbitPeriod * Mathf.PI * 2f) * orbitAngle;
        Vector3 direction = Quaternion.AngleAxis(angle, Vector3.up) * _direction;

        playerCamera.transform.position = _player.position + direction * cameraDistance + Vector3.up * cameraHeight;
        playerCamera.transform.LookAt(_player.position + Vector3.up * lookHeight);
    }

    public void Hide()
    {
        playerCamera.enabled = false;
        screen.SetActive(false);
    }
}

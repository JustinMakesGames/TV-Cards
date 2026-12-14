using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StageShot
{
    public CameraKind kind;
    public Transform camera;
    public float orbitDistance = 12f;
    public float orbitAngle = 8f;

    [NonSerialized] public Vector3 position;
    [NonSerialized] public Quaternion rotation;
}

public class StageCameraDirector : MonoBehaviour
{
    public static StageCameraDirector Instance;

    [SerializeField] private CameraEvent cameraEvent;
    [SerializeField] private CameraKind firstShot = CameraKind.PlayerCamera;
    [SerializeField] private List<StageShot> shots = new List<StageShot>();
    [SerializeField] private Vector2 shotDuration = new Vector2(6f, 9f);
    [SerializeField] private float orbitPeriod = 16f;
    [SerializeField] private float heightSway = 0.25f;

    private readonly List<StageShot> _queue = new List<StageShot>();
    private CameraKind _currentKind;
    private Coroutine _roaming;
    private float _time;
    private bool _onStage;

    private void Awake()
    {
        Instance = this;

        foreach (StageShot shot in shots)
        {
            shot.position = shot.camera.position;
            shot.rotation = shot.camera.rotation;
        }
    }

    private void OnEnable()
    {
        cameraEvent.AddResponse(OnCameraChanged);
    }

    private void OnDisable()
    {
        cameraEvent.RemoveResponse(OnCameraChanged);
        _roaming = null;
    }

    private void Start()
    {
        Roam();
    }

    private void Update()
    {
        if (!_onStage) return;

        _time += Time.deltaTime;
        float phase = _time / orbitPeriod * Mathf.PI * 2f;

        foreach (StageShot shot in shots)
        {
            Vector3 pivot = shot.position + shot.rotation * Vector3.forward * shot.orbitDistance;
            Quaternion orbit = Quaternion.AngleAxis(Mathf.Sin(phase) * shot.orbitAngle, Vector3.up);
            Vector3 position = pivot + orbit * (shot.position - pivot) + Vector3.up * (Mathf.Sin(phase * 0.5f) * heightSway);
            shot.camera.SetPositionAndRotation(position, Quaternion.LookRotation(pivot - position));
        }
    }

    public void Roam()
    {
        StopRoaming();
        _roaming = StartCoroutine(ChangeShots());
    }

    public void Focus(CameraKind kind)
    {
        StopRoaming();
        cameraEvent.Invoke(kind);
    }

    public void FocusPlayer(Transform player)
    {
        if (Enum.TryParse(player.name, out Players character)) Focus(CameraKind.RedCamera + (int)character);
    }

    private IEnumerator ChangeShots()
    {
        cameraEvent.Invoke(firstShot);

        while (true)
        {
            yield return new WaitForSeconds(UnityEngine.Random.Range(shotDuration.x, shotDuration.y));
            cameraEvent.Invoke(NextShot().kind);
        }
    }

    private StageShot NextShot()
    {
        if (_queue.Count == 0) _queue.AddRange(shots);

        List<StageShot> options = _queue.FindAll(shot => shot.kind != _currentKind);
        if (options.Count == 0) options = shots.FindAll(shot => shot.kind != _currentKind);

        StageShot next = options[UnityEngine.Random.Range(0, options.Count)];
        _queue.Remove(next);
        return next;
    }

    private void OnCameraChanged(CameraKind kind)
    {
        _currentKind = kind;
        _onStage = shots.Exists(shot => shot.kind == kind);
        if (_onStage) return;

        StopRoaming();
        if (kind == CameraKind.GridCamera) ResetShots();
    }

    private void StopRoaming()
    {
        if (_roaming != null) StopCoroutine(_roaming);
        _roaming = null;
    }

    private void ResetShots()
    {
        foreach (StageShot shot in shots) shot.camera.SetPositionAndRotation(shot.position, shot.rotation);
    }
}

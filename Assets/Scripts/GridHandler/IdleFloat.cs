using UnityEngine;

public class IdleFloat : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 45f;
    [SerializeField] private float bobHeight = 0.08f;
    [SerializeField] private float bobSpeed = 1.5f;
    [SerializeField] private bool randomStart = true;

    private float _phase;
    private Vector3 _lastOffset;

    private void Start()
    {
        if (!randomStart) return;

        _phase = Random.Range(0f, Mathf.PI * 2f);
        transform.Rotate(Vector3.up, Random.Range(0f, 360f), Space.World);
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

        Vector3 offset = Vector3.up * (Mathf.Sin(Time.time * bobSpeed + _phase) * bobHeight);
        transform.position += offset - _lastOffset;
        _lastOffset = offset;
    }
}

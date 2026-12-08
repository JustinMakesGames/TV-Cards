using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class TankBall : MonoBehaviour
{
    [SerializeField] private float lifetime = 3f;

    private Rigidbody2D _rb;

    public TankPlayer Owner { get; private set; }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(TankPlayer owner, Vector2 velocity)
    {
        Owner = owner;
        _rb.linearVelocity = velocity;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;
        if (Owner != null && other.attachedRigidbody != null && other.attachedRigidbody.gameObject == Owner.gameObject) return;

        if (other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent(out TankPlayer tank)) tank.TakeHit();

        Destroy(gameObject);
    }
}

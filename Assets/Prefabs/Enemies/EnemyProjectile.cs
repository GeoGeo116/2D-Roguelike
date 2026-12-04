using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyProjectile : MonoBehaviour
{
    public float speed = 6f;
    [Min(1)] public int minimumDamage = 8;
    [Min(1)] public int maximumDamage = 15;
    public float lifetime = 4f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector2 direction)
    {
        if (direction.sqrMagnitude <= Mathf.Epsilon)
        {
            Debug.LogError("Enemy projectile cannot launch with a zero direction.", this);
            Destroy(gameObject);
            return;
        }

        rb.linearVelocity = direction.normalized * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;
        if (other.GetComponentInParent<EnemyHealth>() != null) return;

        PlayerManager player = other.GetComponentInParent<PlayerManager>();
        if (player != null)
            player.TakeDamage(EnemyHealth.RollAttackDamage(minimumDamage, maximumDamage));

        Destroy(gameObject);
    }
}
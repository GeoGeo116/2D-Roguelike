using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyProjectile : MonoBehaviour
{
    public float speed = 6f;
    public int damage = 1;
    public float lifetime = 2.5f;
    public float maxDistance = 20f;

    private Vector2 direction;
    private Vector2 startPos;
    private bool launched;

    void Awake()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
    }

    void Start()
    {
        startPos = transform.position;
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector2 dir)
    {
        direction = dir.normalized;
        launched = true;
    }

    void Update()
    {
        if (!launched) return;

        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        if (((Vector2)transform.position - startPos).sqrMagnitude > maxDistance * maxDistance)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Projectile touched " + other.name, other);
        
        if (other.isTrigger) return;
        if (other.GetComponentInParent<EnemyHealth>() != null) return;

        bool hitPlayer = other.CompareTag("Player") || other.transform.root.CompareTag("Player");

        if (hitPlayer)
            other.SendMessageUpwards("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);

        Destroy(gameObject);
    }
}
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyProjectile : MonoBehaviour
{
    public float speed = 6f;
<<<<<<< HEAD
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
=======
    [Min(1)] public int minimumDamage = 8;
    [Min(1)] public int maximumDamage = 15;
    public float lifetime = 4f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
>>>>>>> origin/main
        rb.gravityScale = 0f;
    }

    void Start()
    {
        startPos = transform.position;
        Destroy(gameObject, lifetime);
    }

<<<<<<< HEAD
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

=======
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

>>>>>>> origin/main
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;
        if (other.GetComponentInParent<EnemyHealth>() != null) return;

<<<<<<< HEAD
        bool hitPlayer = other.CompareTag("Player") || other.transform.root.CompareTag("Player");

        if (hitPlayer)
            other.SendMessageUpwards("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
=======
        PlayerManager player = other.GetComponentInParent<PlayerManager>();
        if (player != null)
            player.TakeDamage(EnemyHealth.RollAttackDamage(minimumDamage, maximumDamage));
>>>>>>> origin/main

        Destroy(gameObject);
    }
}
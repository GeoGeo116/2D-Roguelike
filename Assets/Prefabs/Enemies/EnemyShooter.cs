using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyShooter : MonoBehaviour
{
    public EnemyProjectile projectilePrefab;
    public float speed = 1.5f;
    public float detectRange = 8f;
    public float preferredDistance = 4f;
    public float distanceBuffer = 1.5f;
    public float fireCooldown = 3f;
    public float spawnForwardOffset = 0.8f;
    public float spreadAngle = 8f;
    public AudioClip shootClip;
    [Range(0f, 1f)] public float volume = 0.7f;

    private Rigidbody2D rb;
    private Transform player;
    private float nextFire;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        else Debug.LogWarning("Shooter: no object tagged Player found", gameObject);

        if (projectilePrefab == null)
            Debug.LogWarning("Shooter: Projectile Prefab slot is empty", gameObject);

        nextFire = Time.time + 1f;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector2 toPlayer = player.position - transform.position;
        float distance = toPlayer.magnitude;
        Vector2 dir = toPlayer.normalized;

        if (distance > detectRange)
            rb.linearVelocity = Vector2.zero;
        else if (distance > preferredDistance + distanceBuffer)
            rb.linearVelocity = dir * speed;
        else if (distance < preferredDistance - distanceBuffer)
            rb.linearVelocity = -dir * speed;
        else
            rb.linearVelocity = Vector2.zero;
    }

    void Update()
    {
        if (player == null || projectilePrefab == null) return;

        Vector2 toPlayer = player.position - transform.position;

        if (toPlayer.magnitude <= detectRange && Time.time >= nextFire)
        {
            Shoot(toPlayer);
            nextFire = Time.time + fireCooldown;
        }
    }

    void Shoot(Vector2 direction)
    {
        Debug.Log(name + " firing", gameObject);
        
        Vector2 dir = direction.normalized;
        dir = Quaternion.Euler(0f, 0f, Random.Range(-spreadAngle, spreadAngle)) * dir;

        Vector3 origin = transform.position + (Vector3)(dir * spawnForwardOffset);
        EnemyProjectile proj = Instantiate(projectilePrefab, origin, Quaternion.identity);
        proj.Launch(dir);

        if (shootClip != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(shootClip, Camera.main.transform.position, volume);
            
    }
}
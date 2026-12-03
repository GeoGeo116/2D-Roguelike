using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyShooter : MonoBehaviour
{
    public EnemyProjectile projectilePrefab;
    public float speed = 1.5f;
    public float detectRange = 12f;
    public float preferredDistance = 4f;
    public float distanceBuffer = 1.5f;
    public float fireCooldown = 2f;
    public float spawnForwardOffset = 1f;
    public float wallCheckDistance = 1.2f;
    public AudioClip shootClip;
    [Range(0f, 1f)] public float volume = 0.7f;

    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private Transform player;
    private float nextFire;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p == null)
        {
            Debug.LogError("EnemyShooter could not find a GameObject tagged Player.", this);
            return;
        }

        player = p.transform;
        IgnorePlayerCollisions(p);
        nextFire = Time.time + 1f;

        if (projectilePrefab == null)
            Debug.LogError("EnemyShooter has no projectile prefab assigned.", this);
    }

    void IgnorePlayerCollisions(GameObject playerObject)
    {
        Collider2D[] enemyColliders = GetComponentsInChildren<Collider2D>();
        Collider2D[] playerColliders = playerObject.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D enemyCollider in enemyColliders)
        {
            foreach (Collider2D playerCollider in playerColliders)
                Physics2D.IgnoreCollision(enemyCollider, playerCollider, true);
        }
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector2 toPlayer = (Vector2)player.position - rb.position;
        float distance = toPlayer.magnitude;
        Vector2 dir = toPlayer.normalized;

        if (distance > detectRange)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else if (distance > preferredDistance + distanceBuffer)
        {
            rb.linearVelocity = dir * speed;           // too far, move closer
        }
        else if (distance < preferredDistance - distanceBuffer)
        {
            bool wallBehind = IsWallBehind(-dir);

            rb.linearVelocity = wallBehind ? Vector2.zero : -dir * speed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;          // good range, hold
        }
    }

    void Update()
    {
        if (player == null || projectilePrefab == null) return;

        Vector2 toPlayer = (Vector2)player.position - rb.position;

        if (toPlayer.magnitude <= detectRange && Time.time >= nextFire)
        {
            Shoot(toPlayer);
            nextFire = Time.time + fireCooldown;
        }
    }

    bool IsWallBehind(Vector2 retreatDirection)
    {
        float extent = 0f;
        if (bodyCollider != null)
        {
            Vector3 bounds = bodyCollider.bounds.extents;
            extent = Mathf.Abs(retreatDirection.x) * bounds.x +
                     Mathf.Abs(retreatDirection.y) * bounds.y;
        }

        Vector2 origin = rb.position + retreatDirection * (extent + 0.01f);
        RaycastHit2D hit = Physics2D.Raycast(origin, retreatDirection, wallCheckDistance);

        if (hit.collider == null || hit.collider.isTrigger)
            return false;

        return hit.collider.GetComponentInParent<EnemyHealth>() == null &&
               hit.collider.GetComponentInParent<PlayerManager>() == null;
    }

    void Shoot(Vector2 direction)
    {
        Vector2 dir = direction.normalized;
        Vector2 origin = rb.position + dir * spawnForwardOffset;

        EnemyProjectile proj = Instantiate(projectilePrefab, origin, Quaternion.identity, transform.parent);
        proj.Launch(dir);

        if (shootClip != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(shootClip, Camera.main.transform.position, volume);
    }
}
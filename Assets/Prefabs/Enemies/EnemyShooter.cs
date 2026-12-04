using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyShooter : MonoBehaviour
{
    public EnemyProjectile projectilePrefab;
    public float speed = 1.5f;
    public float detectRange = 8f;
    public float preferredDistance = 4f;
    public float distanceBuffer = 1.5f;
<<<<<<< HEAD
    public float fireCooldown = 3f;
    public float spawnForwardOffset = 0.8f;
    public float spreadAngle = 8f;
=======
    public float fireCooldown = 2f;
    public int attackAnimationIndex = 2;
    public float separationRadius = 2.2f;
    public float separationStrength = 2f;
    public float spawnForwardOffset = 1f;
    public float wallCheckDistance = 1.2f;
>>>>>>> origin/main
    public AudioClip shootClip;
    [Range(0f, 1f)] public float volume = 0.7f;

    private Rigidbody2D rb;
<<<<<<< HEAD
=======
    private Collider2D bodyCollider;
>>>>>>> origin/main
    private Transform player;
    private EnemyHealth enemyHealth;
    private float nextFire;
    private float attackAnimationEndTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
<<<<<<< HEAD
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
=======
        bodyCollider = GetComponent<Collider2D>();
        enemyHealth = GetComponent<EnemyHealth>();
>>>>>>> origin/main
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
<<<<<<< HEAD
        if (p != null) player = p.transform;
        else Debug.LogWarning("Shooter: no object tagged Player found");

        if (projectilePrefab == null)
            Debug.LogWarning("Shooter: Projectile Prefab slot is empty");

=======
        if (p == null)
        {
            Debug.LogError("EnemyShooter could not find a GameObject tagged Player.", this);
            return;
        }

        player = p.transform;
        IgnorePlayerCollisions(p);
>>>>>>> origin/main
        nextFire = Time.time + 1f;

        if (enemyHealth == null)
            Debug.LogError("EnemyShooter requires an EnemyHealth component.", this);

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

<<<<<<< HEAD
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
=======
        Vector2 toPlayer = (Vector2)player.position - rb.position;
        float distance = toPlayer.magnitude;
        Vector2 dir = toPlayer.normalized;
        Vector2 desiredVelocity;

        if (distance > detectRange)
        {
            desiredVelocity = Vector2.zero;
        }
        else if (distance > preferredDistance + distanceBuffer)
        {
            desiredVelocity = dir * speed;
        }
        else if (distance < preferredDistance - distanceBuffer)
        {
            bool wallBehind = IsWallBehind(-dir);

            desiredVelocity = wallBehind ? Vector2.zero : -dir * speed;
        }
        else
        {
            desiredVelocity = Vector2.zero;
        }

        Vector2 separation = EnemySeparation.Calculate(enemyHealth, rb.position, separationRadius);
        if (separation.sqrMagnitude > 0.001f)
        {
            if (distance <= detectRange && desiredVelocity.sqrMagnitude > 0.001f)
            {
                Vector2 direction = desiredVelocity.normalized + separation * separationStrength;
                desiredVelocity = direction.sqrMagnitude > 0.001f
                    ? direction.normalized * speed
                    : Vector2.zero;
            }
            else
            {
                desiredVelocity = Vector2.ClampMagnitude(separation * speed * separationStrength, speed * 0.5f);
            }
        }

        rb.linearVelocity = desiredVelocity;

        if (enemyHealth != null)
            enemyHealth.FaceDirection(toPlayer.x);

        if (enemyHealth != null && Time.time >= attackAnimationEndTime)
            enemyHealth.SetMoving(rb.linearVelocity.sqrMagnitude > 0.001f);
>>>>>>> origin/main
    }

    void Update()
    {
        if (player == null || projectilePrefab == null) return;

<<<<<<< HEAD
        Vector2 toPlayer = player.position - transform.position;
=======
        Vector2 toPlayer = (Vector2)player.position - rb.position;
        if (enemyHealth != null)
            enemyHealth.FaceDirection(toPlayer.x);
>>>>>>> origin/main

        if (toPlayer.magnitude <= detectRange && Time.time >= nextFire)
        {
            Shoot(toPlayer);
            nextFire = Time.time + fireCooldown;
        }
    }

<<<<<<< HEAD
    void Shoot(Vector2 direction)
    {
        Vector2 dir = direction.normalized;
        dir = Quaternion.Euler(0f, 0f, Random.Range(-spreadAngle, spreadAngle)) * dir;

        Vector3 origin = transform.position + (Vector3)(dir * spawnForwardOffset);
        EnemyProjectile proj = Instantiate(projectilePrefab, origin, Quaternion.identity);
        proj.Launch(dir);

        Debug.Log("Shooter fired one projectile");
=======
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

        if (enemyHealth != null)
        {
            float animationDuration = enemyHealth.PlayAnimation(PlayerState.ATTACK, attackAnimationIndex);
            attackAnimationEndTime = Time.time + animationDuration;
        }

        EnemyProjectile proj = Instantiate(projectilePrefab, origin, Quaternion.identity, transform.parent);
        proj.Launch(dir);
>>>>>>> origin/main

        if (shootClip != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(shootClip, Camera.main.transform.position, volume);
    }
}
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyChaser : MonoBehaviour
{
    public float speed = 2f;
    public float detectRange = 8f;
    public float stopDistance = 0.8f;
    [Min(1)] public int minimumAttackDamage = 8;
    [Min(1)] public int maximumAttackDamage = 15;
    public float attackCooldown = 1.5f;
    public int attackAnimationIndex;
    public float separationRadius = 2.2f;
    public float separationStrength = 2f;

    private Rigidbody2D rb;
    private Transform player;
    private PlayerManager playerManager;
    private EnemyHealth enemyHealth;
    private float nextAttackTime;
    private float attackAnimationEndTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
<<<<<<< HEAD
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
=======
        enemyHealth = GetComponent<EnemyHealth>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.simulated = true;
        rb.gravityScale = 0f;
        rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
>>>>>>> origin/main
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p == null)
        {
            Debug.LogError("EnemyChaser could not find a GameObject tagged Player.", this);
            return;
        }

        player = p.transform;
        playerManager = p.GetComponent<PlayerManager>();
        if (playerManager == null)
            Debug.LogError("EnemyChaser could not find a PlayerManager on the tagged Player.", this);

        if (enemyHealth == null)
            Debug.LogError("EnemyChaser requires an EnemyHealth component.", this);

        IgnorePlayerCollisions(p);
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
=======
        Vector2 toPlayer = (Vector2)player.position - rb.position;
>>>>>>> origin/main
        float distance = toPlayer.magnitude;
        Vector2 separation = EnemySeparation.Calculate(enemyHealth, rb.position, separationRadius);

        if (distance > detectRange)
        {
<<<<<<< HEAD
            rb.linearVelocity = Vector2.zero;
            return;
=======
            rb.linearVelocity = Vector2.ClampMagnitude(separation * speed * separationStrength, speed * 0.5f);
        }
        else if (distance <= stopDistance)
        {
            rb.linearVelocity = Vector2.ClampMagnitude(separation * speed * separationStrength, speed * 0.5f);
        }
        else
        {
            Vector2 direction = toPlayer.normalized + separation * separationStrength;
            rb.linearVelocity = direction.sqrMagnitude > 0.001f
                ? direction.normalized * speed
                : Vector2.zero;
>>>>>>> origin/main
        }

        if (enemyHealth != null)
            enemyHealth.FaceDirection(toPlayer.x);

        if (enemyHealth != null && Time.time >= attackAnimationEndTime)
            enemyHealth.SetMoving(rb.linearVelocity.sqrMagnitude > 0.001f);
    }

    void Update()
    {
        if (player == null || playerManager == null || enemyHealth == null)
            return;

        float distance = Vector2.Distance(rb.position, player.position);
        if (distance > stopDistance || Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;
        float animationDuration = enemyHealth.PlayAnimation(PlayerState.ATTACK, attackAnimationIndex);
        attackAnimationEndTime = Time.time + animationDuration;
        playerManager.TakeDamage(
            EnemyHealth.RollAttackDamage(minimumAttackDamage, maximumAttackDamage));
    }
}
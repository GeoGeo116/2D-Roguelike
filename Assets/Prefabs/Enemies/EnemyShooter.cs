using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyShooter : MonoBehaviour
{
    public EnemyProjectile projectilePrefab;
    public float speed = 1.5f;
    public float detectRange = 12f;
    public float preferredDistance = 4f;
    public float distanceBuffer = 1.5f;
    public float fireCooldown = 2f;
    public float spawnHeight = 0.5f;
    public float spawnForwardOffset = 1f;
    public float wallCheckDistance = 1.2f;
    public AudioClip shootClip;
    [Range(0f, 1f)] public float volume = 0.7f;

    private Rigidbody rb;
    private Transform player;
    private float nextFire;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        nextFire = Time.time + 1f;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;
        Vector3 dir = toPlayer.normalized;

        if (distance > detectRange)
        {
            rb.linearVelocity = Vector3.zero;
        }
        else if (distance > preferredDistance + distanceBuffer)
        {
            rb.linearVelocity = dir * speed;           // too far, move closer
        }
        else if (distance < preferredDistance - distanceBuffer)
        {
            // too close, back away, but not into a wall
            bool wallBehind = Physics.Raycast(transform.position, -dir,
                wallCheckDistance, ~0, QueryTriggerInteraction.Ignore);

            rb.linearVelocity = wallBehind ? Vector3.zero : -dir * speed;
        }
        else
        {
            rb.linearVelocity = Vector3.zero;          // good range, hold
        }
    }

    void Update()
    {
        if (player == null || projectilePrefab == null) return;

        Vector3 flat = player.position - transform.position;
        flat.y = 0f;

        if (flat.magnitude <= detectRange && Time.time >= nextFire)
        {
            Shoot(flat);
            nextFire = Time.time + fireCooldown;
        }
    }

    void Shoot(Vector3 direction)
    {
        Vector3 dir = direction.normalized;

        Vector3 origin = transform.position + dir * spawnForwardOffset;
        origin.y = player.position.y + spawnHeight;

        EnemyProjectile proj = Instantiate(projectilePrefab, origin, Quaternion.identity);
        proj.Launch(dir);
        

        if (shootClip != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(shootClip, Camera.main.transform.position, volume);

        Debug.Log("Aiming at " + player.name + " at " + player.position + ", shooter at " + transform.position);
    }

}
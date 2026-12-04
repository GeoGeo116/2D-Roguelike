using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyCharger : MonoBehaviour
{
    public float detectRange = 7f;
    public float windupTime = 0.7f;
    public float dashSpeed = 9f;
    public float dashDuration = 0.5f;
    public float recoverTime = 1.0f;
    public int contactDamage = 1;
    public float hitRadius = 0.9f;
    public Color warningColor = new Color(1f, 0.6f, 0.1f);
    public AudioClip windupClip;
    public AudioClip dashClip;
    [Range(0f, 1f)] public float volume = 0.7f;

    private enum State { Idle, Windup, Dash, Recover }

    private State state = State.Idle;
    private float stateEnd;
    private Vector2 dashDir;
    private bool hasHitPlayer;

    private Rigidbody2D rb;
    private Transform player;
    private SpriteRenderer[] renderers;
    private Color[] originalColors;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        renderers = GetComponentsInChildren<SpriteRenderer>();
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            originalColors[i] = renderers[i].color;
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        else Debug.LogWarning("Charger: no object tagged Player found", gameObject);
    }

    void Update()
    {
        if (player == null) return;

        switch (state)
        {
            case State.Idle:
                rb.linearVelocity = Vector2.zero;
                if (Vector2.Distance(player.position, transform.position) <= detectRange)
                    StartWindup();
                break;

            case State.Windup:
                rb.linearVelocity = Vector2.zero;
                if (Time.time >= stateEnd) StartDash();
                break;

            case State.Dash:
                rb.linearVelocity = dashDir * dashSpeed;

                if (!hasHitPlayer && Vector2.Distance(player.position, transform.position) <= hitRadius)
                {
                    hasHitPlayer = true;
                    Debug.Log("Charger hit player for " + contactDamage);
                    player.SendMessageUpwards("TakeDamage", contactDamage, SendMessageOptions.DontRequireReceiver);
                }

                if (Time.time >= stateEnd) StartRecover();
                break;

            case State.Recover:
                rb.linearVelocity = Vector2.zero;
                if (Time.time >= stateEnd) state = State.Idle;
                break;
        }
    }

    void StartWindup()
    {
        state = State.Windup;
        stateEnd = Time.time + windupTime;

        // lock the target now, so you can dodge by moving
        dashDir = ((Vector2)player.position - (Vector2)transform.position).normalized;

        SetTint(true);
        PlaySound(windupClip);
    }

    void StartDash()
    {
        state = State.Dash;
        stateEnd = Time.time + dashDuration;
        hasHitPlayer = false;

        SetTint(false);
        PlaySound(dashClip);
    }

    void StartRecover()
    {
        state = State.Recover;
        stateEnd = Time.time + recoverTime;
        rb.linearVelocity = Vector2.zero;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (state != State.Dash) return;

        bool hitPlayer = collision.collider.CompareTag("Player")
                      || collision.collider.transform.root.CompareTag("Player");

        if (hitPlayer && !hasHitPlayer)
        {
            hasHitPlayer = true;
            Debug.Log("Charger hit player for " + contactDamage);
            collision.collider.SendMessageUpwards("TakeDamage", contactDamage,
                SendMessageOptions.DontRequireReceiver);
        }

        // stop on anything solid (wall or player) and recover
        StartRecover();
    }

    void SetTint(bool warning)
    {
        for (int i = 0; i < renderers.Length; i++)
            if (renderers[i] != null)
                renderers[i].color = warning ? warningColor : originalColors[i];
    }

    void PlaySound(AudioClip clip)
    {
        if (clip == null || Camera.main == null) return;
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
    }

    void OnDisable()
    {
        SetTint(false);
    }
}
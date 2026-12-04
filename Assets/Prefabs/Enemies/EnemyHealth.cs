using UnityEngine;
using System.Collections;
using System;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public AudioClip hurtClip;
    public AudioClip deathClip;
    [Range(0f, 1f)] public float volume = 0.7f;

    private int currentHealth;
    private SpriteRenderer sr;
    private Color originalColor;
    private SPUM_Prefabs spum;
    private Animator animator;
    private Transform visual;
    private float visualScaleX;
    private bool isDead;
    private PlayerManager damagePopupHost;

    public event Action<EnemyHealth> Died;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;

    void Awake()
    {
        currentHealth = maxHealth;
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;

        spum = GetComponentInChildren<SPUM_Prefabs>();

        animator = spum._anim;
        visual = spum.transform;
        visualScaleX = Mathf.Abs(visual.localScale.x);

        if (spum.OverrideController == null)
            spum.OverrideControllerInit();

        PlayAnimation(PlayerState.IDLE);
        PlayAnimation(PlayerState.MOVE);
        animator.SetBool("1_Move", false);
    }

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
            damagePopupHost = playerObject.GetComponent<PlayerManager>();
    }

    public void TakeDamage(int amount)
    {
        if (isDead || amount <= 0) return;

        int damageTaken = Mathf.Min(amount, currentHealth);
        currentHealth = Mathf.Max(0, currentHealth - amount);
        Debug.Log(name + " took " + amount + " damage, health now " + currentHealth);

        if (damagePopupHost != null)
            damagePopupHost.ShowDamagePopup(transform.position, damageTaken, false);
        else
            Debug.LogError(name + " could not find a PlayerManager to display damage numbers.", this);

        if (currentHealth <= 0)
        {
            isDead = true;
            Died?.Invoke(this); //Tells listners that it died
            StopAllCoroutines();
            StartCoroutine(Die());
        }
        else
        {
            PlaySound(hurtClip);
            if (sr != null) StartCoroutine(Flash());
        }
    }

    public static int RollAttackDamage(int minimumDamage, int maximumDamage)
    {
        int minimum = Mathf.Max(1, Mathf.Min(minimumDamage, maximumDamage));
        int maximum = Mathf.Max(minimum, Mathf.Max(minimumDamage, maximumDamage));
        return UnityEngine.Random.Range(minimum, maximum + 1);
    }

    public void SetMoving(bool isMoving)
    {
        if (!isDead && animator != null)
            animator.SetBool("1_Move", isMoving);
    }

    public void FaceDirection(float horizontalDirection)
    {
        if (visual == null || Mathf.Abs(horizontalDirection) <= 0.001f)
            return;

        Vector3 scale = visual.localScale;
        scale.x = visualScaleX * -Mathf.Sign(horizontalDirection);
        visual.localScale = scale;
    }

    public float PlayAnimation(PlayerState state, int index = 0)
    {
        if (spum == null || animator == null)
            return 0f;

        if (!spum.StateAnimationPairs.TryGetValue(state.ToString(), out var clips) ||
            clips == null || index < 0 || index >= clips.Count || clips[index] == null)
        {
            Debug.LogError(name + " has no " + state + " animation at index " + index + ".", this);
            return 0f;
        }

        spum.PlayAnimation(state, index);
        return clips[index].length;
    }

    IEnumerator Flash()
    {
        sr.color = Color.white;
        yield return new WaitForSeconds(0.08f);
        sr.color = originalColor;
    }

    IEnumerator Die()
    {
        QuestEvents.RaiseEnemyKilled();
        PlaySound(deathClip);

        EnemyChaser chaser = GetComponent<EnemyChaser>();
        if (chaser != null) chaser.enabled = false;

        EnemyShooter shooter = GetComponent<EnemyShooter>();
        if (shooter != null) shooter.enabled = false;

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null) body.linearVelocity = Vector2.zero;

        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach (Collider2D enemyCollider in colliders)
            enemyCollider.enabled = false;

        float animationDuration = PlayAnimation(PlayerState.DEATH);
        if (animationDuration > 0f)
            yield return new WaitForSeconds(animationDuration);

        Destroy(gameObject);
    }

    void PlaySound(AudioClip clip)
    {
        if (clip == null || Camera.main == null) return;
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
    }
}

public static class EnemySeparation
{
    public static Vector2 Calculate(EnemyHealth owner, Vector2 position, float radius)
    {
        if (owner == null || radius <= 0f)
            return Vector2.zero;

        Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(position, radius);
        Vector2 separation = Vector2.zero;

        foreach (Collider2D nearbyCollider in nearbyColliders)
        {
            EnemyHealth other = nearbyCollider.GetComponentInParent<EnemyHealth>();
            if (other == null || other == owner)
                continue;

            Vector2 offset = position - (Vector2)other.transform.position;
            float distance = offset.magnitude;
            Vector2 direction = distance <= 0.001f
                ? GetCoincidentDirection(owner, other)
                : offset / distance;
            float influence = 1f - Mathf.Clamp01(distance / radius);

            separation += direction * influence;
        }

        return separation;
    }

    private static Vector2 GetCoincidentDirection(EnemyHealth owner, EnemyHealth other)
    {
        int ownerId = owner.GetInstanceID();
        int otherId = other.GetInstanceID();
        int lowerId = Mathf.Min(ownerId, otherId);
        int upperId = Mathf.Max(ownerId, otherId);
        long hash = (long)lowerId * 73856093L ^ (long)upperId * 19349663L;
        float angle = (hash & 0x7fffffffffffffffL) % 360 * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

        return ownerId < otherId ? direction : -direction;
    }
}
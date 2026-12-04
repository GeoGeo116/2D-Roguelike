using UnityEngine;

public class PlayerSwordHit : MonoBehaviour
{
    public float range = 1.5f;
    public float cooldown = 0.4f;

    private float nextTime;
    private PlayerManager playerManager;

    void Awake()
    {
        playerManager = GetComponentInParent<PlayerManager>();
        if (playerManager == null)
            Debug.LogError("PlayerSwordHit requires a PlayerManager on the player.", this);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= nextTime)
        {
            nextTime = Time.time + cooldown;

<<<<<<< HEAD
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
            foreach (Collider2D h in hits)
            {
                EnemyHealth enemy = h.GetComponentInParent<EnemyHealth>();
                if (enemy != null) enemy.TakeDamage(damage);
            }
=======
    void Hit()
    {
        if (playerManager == null)
            return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();
            if (enemy != null) enemy.TakeDamage(playerManager.attackDamage);
>>>>>>> origin/main
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
using UnityEngine;

public class PlayerSwordHit : MonoBehaviour
{
    public int damage = 1;
    public float range = 1.5f;
    public float cooldown = 0.4f;

    private float nextTime;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= nextTime)
        {
            nextTime = Time.time + cooldown;
            Hit();
        }
    }

    void Hit()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, range);
        foreach (Collider h in hits)
        {
            EnemyHealth enemy = h.GetComponentInParent<EnemyHealth>();
            if (enemy != null) enemy.TakeDamage(damage);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
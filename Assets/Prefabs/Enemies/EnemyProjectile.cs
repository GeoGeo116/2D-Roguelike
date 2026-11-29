using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyProjectile : MonoBehaviour
{
    public float speed = 6f;
    public int damage = 1;
    public float lifetime = 4f;

    private Vector3 direction;
    private bool launched;

    void Awake()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;  
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector3 dir)
    {
        dir.y = 0f;
        direction = dir.normalized;
        launched = true;
    }

    void Update()
    {
        if (launched)
            transform.position += direction * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;
        if (other.GetComponentInParent<EnemyHealth>() != null) return;

        if (other.CompareTag("Player") || other.GetComponentInParent<EnemyProjectile>() != null == false && other.transform.root.CompareTag("Player"))
        {
            Debug.Log("Projectile hit player for " + damage);
            other.SendMessageUpwards("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
        }

        Destroy(gameObject);
    }
}
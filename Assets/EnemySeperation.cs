using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemySeparation : MonoBehaviour
{
    public float minDistance = 0.8f;     
    [Range(0.1f, 1f)] public float pushFraction = 0.6f;

    private Rigidbody2D rb;
    private Transform player;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector2 away = rb.position - (Vector2)player.position;
        float distance = away.magnitude;

        if (distance >= minDistance) return;

    
        Vector2 dir = distance > 0.001f ? away / distance : Vector2.right;
        float overlap = minDistance - distance;

        rb.position += dir * overlap * pushFraction;
    }
}
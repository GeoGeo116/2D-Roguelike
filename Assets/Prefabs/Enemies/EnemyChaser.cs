using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyChaser : MonoBehaviour
{
    public float speed = 2f;
    public float detectRange = 8f;
    public float stopDistance = 0.8f;

    private Rigidbody rb;
    private Transform player;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        if (distance > detectRange || distance < stopDistance)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        rb.linearVelocity = toPlayer.normalized * speed;
    }
}
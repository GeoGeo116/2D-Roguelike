using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    private SPUM_Prefabs spum;
    private Rigidbody2D rb;
    private Transform visual;
    private bool wasMoving;
    private bool started;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spum = GetComponentInChildren<SPUM_Prefabs>();

        if (spum != null)
        {
            visual = spum.transform;
            spum.OverrideControllerInit();
        }
    }

    void Update()
    {
        if (spum == null) return;

        Vector2 v = rb.linearVelocity;
        bool moving = v.sqrMagnitude > 0.01f;

        if (!started || moving != wasMoving)
        {
            spum.PlayAnimation(moving ? PlayerState.MOVE : PlayerState.IDLE, 0);
            wasMoving = moving;
            started = true;
        }

        if (Mathf.Abs(v.x) > 0.05f)
        {
            Vector3 s = visual.localScale;
            s.x = Mathf.Abs(s.x) * (v.x > 0f ? -1f : 1f);
            visual.localScale = s;
        }
    }
}
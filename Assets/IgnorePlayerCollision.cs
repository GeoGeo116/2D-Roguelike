using UnityEngine;

public class IgnorePlayerCollision : MonoBehaviour
{
    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p == null)
        {
            Debug.LogWarning("IgnorePlayerCollision: no object tagged Player found", gameObject);
            return;
        }

        Collider2D[] mine = GetComponentsInChildren<Collider2D>();
        Collider2D[] theirs = p.transform.root.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D a in mine)
            foreach (Collider2D b in theirs)
                Physics2D.IgnoreCollision(a, b, true);
    }
}
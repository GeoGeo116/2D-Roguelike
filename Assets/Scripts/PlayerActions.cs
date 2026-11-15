using UnityEngine;
//Used to handle attacks, anumation changes (not movement) etc.
public class PlayerActions : MonoBehaviour
{
    private Animator animator;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            attack();
        }
    }

    private void attack()
    {
        //Just update animation for now
        animator.SetBool("2_Attack", true);
    }
}

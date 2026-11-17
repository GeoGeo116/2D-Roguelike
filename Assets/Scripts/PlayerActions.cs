using UnityEngine;
//Used to handle attacks, anumation changes (not movement) etc.
public class PlayerActions : MonoBehaviour
{
    private Animator animator;
    private SPUM_Prefabs spum;
    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        spum = GetComponentInChildren<SPUM_Prefabs>();

        spum.OverrideControllerInit();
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
        spum.PlayAnimation(PlayerState.ATTACK, 0);
    }
}

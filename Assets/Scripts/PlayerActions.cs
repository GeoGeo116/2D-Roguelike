using UnityEngine;
//Used to handle attacks, anumation changes (not movement) etc.
public class PlayerActions : MonoBehaviour
{
    private Animator animator;
    private SPUM_Prefabs spum;
    private SwordSounds swordSounds;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        spum = GetComponentInChildren<SPUM_Prefabs>();

        // find the sword sound script on this object, a child, or the parent
        swordSounds = GetComponentInChildren<SwordSounds>();
        if (swordSounds == null)
            swordSounds = GetComponentInParent<SwordSounds>();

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

        if (swordSounds != null)
            swordSounds.PlaySwing();
    }
}
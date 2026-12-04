using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerMovement : MonoBehaviour
{
    private Animator animator; //reference to the sprites animator
    private bool isFacingRight; //To check for animation flipping
    [SerializeField] private Transform visual; //Just the sprite (Uniroot)
    private PlayerManager playerManager; //to cache player manager for speed

    private SPUM_Prefabs spum;
    private SwordSounds swordSounds;
    
    void Start()
    {
        isFacingRight = true;
        animator = GetComponentInChildren<Animator>();
        spum = GetComponentInChildren<SPUM_Prefabs>();

        spum.OverrideControllerInit();
    }

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        playerManager = GetComponent<PlayerManager>();

        // find the sword sound script on this object, a child, or the parent
        swordSounds = GetComponentInChildren<SwordSounds>();
    }

    void Update()
    {
        if (Time.timeScale <= 0f || !Input.GetMouseButtonDown(0))
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        attack();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float speed = playerManager.speed * Time.fixedDeltaTime;
        //For animation
        bool isMoving = Input.GetKey(KeyCode.W) ||
                        Input.GetKey(KeyCode.A) || 
                        Input.GetKey(KeyCode.S) ||
                        Input.GetKey(KeyCode.D);
        animator.SetBool("1_Move", isMoving);
        //Move character
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(-speed, 0, 0);
            if(!isFacingRight) flip();
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(speed, 0, 0);
            if(isFacingRight) flip();
        }

        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(0, speed, 0);
        }

        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(0, -speed, 0);
        }
    }

    //Flip the animation left or right
    public void flip()
    {
        if (visual == null)
        {
            Debug.LogError("Player not assigned visuals");
            return;
        }
        isFacingRight = !isFacingRight;
        Vector3 scale =  visual.localScale; //ONLY FLIP VISUALLY
        scale.x = Mathf.Abs(scale.x) * (isFacingRight ? 1f:-1f);
        visual.localScale = scale;
    }

    private void attack()
    {
        //Just update animation for now
        spum.PlayAnimation(PlayerState.ATTACK, 0);
        if (swordSounds != null) swordSounds.PlaySwing();
    }

    public void changeState()
    {
        
    }
}
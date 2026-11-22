using UnityEngine;

public class PlayerMovementController : MonoBehaviour
{

    public float speed = 2.5f;
    private Animator animator; //reference to the sprites animator
    private bool isFacingRight; //To check for animation flipping
    [SerializeField] private Transform visual; //Just the sprite (Uniroot)
    
    void Start()
    {
        isFacingRight = true;
    }

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //For animation
        bool isMoving = Input.GetKey(KeyCode.W) ||
                        Input.GetKey(KeyCode.A) || 
                        Input.GetKey(KeyCode.S) ||
                        Input.GetKey(KeyCode.D);
        animator.SetBool("1_Move", isMoving);
        //Move character
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(-speed * Time.deltaTime, 0, 0);
            if(!isFacingRight) flip();
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(speed * Time.deltaTime, 0, 0);
            if(isFacingRight) flip();
        }

        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(0, 0, -speed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(0, 0, speed * Time.deltaTime);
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

    public void changeState()
    {
        
    }
}
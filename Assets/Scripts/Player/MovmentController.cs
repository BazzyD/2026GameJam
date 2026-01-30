using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput))]
public class MovmentController : MonoBehaviour
{

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;

    private Rigidbody2D rb;
    private Animator animator;
    
    private float moveInput;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Physics Cleanup
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        
        // If this is a platformer, keep gravity at 1 or higher. 
        // If it's a top-down view, set it to 0.
        rb.gravityScale = 1f; 
    }
    private void Start()
    {
        SubscribeToModeEvents();
    }
    private void SubscribeToModeEvents()
    {
        GameManager.OnStateChanged += StateChanged;
        GameManager.OnBadHit += GetHit;
    }
    private void StateChanged(ChaosState chaosState)
    {
        if (animator != null)
        {
            animator.SetBool("IsChaos", chaosState == ChaosState.Chaos);
        }
    }
    private void GetHit(int score)
    {
        if (animator != null)
        {
            animator.SetTrigger("Hurt");
            if(score < 0)
            {
                animator.SetBool("IsDead", true);
                
            }
        }
    }
    public void Die()
    {
       UIManager.Instance.ShowGameOver();
    }
    // Called automatically by PlayerInput "Send Messages"
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<float>();
    }

    private void Update()
    {
        if (GameManager.Instance.State != GameState.Playing)
            return;
        HandleAnimations();
        HandleDirection();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.State != GameState.Playing)
            return;
        // Direct Velocity Injection (Instant start/stop)
        // We keep the current Y velocity to allow gravity/falling to work
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void HandleAnimations()
    {
        if (animator == null) return;
        
        bool isMoving = Mathf.Abs(moveInput) > 0.01f;
        animator.SetBool("IsMoving", isMoving);
        animator.SetBool("IsChaos", GameManager.Instance.CurrentChaosState == ChaosState.Chaos);
        
        
    }

    private void HandleDirection()
    {
        if (moveInput == 0)
        {
            return;
        }

        spriteRenderer.flipX = moveInput > 0;
    }
}
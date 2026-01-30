using UnityEngine;
using System.Collections;

public enum EnemyState
{
    Idle,
    NormalWalking,
    NormalThrowing,
    ChaosWalking,
    ChaosThrowing
}

[RequireComponent(typeof(Rigidbody2D))]
public class LegacyEnemyMovmentController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 4f; // AI usually moves slower than players
    [SerializeField] private float wanderTime = 2f; // How long to walk in one direction

    [Header("Detection")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float wallDetectionDistance = 5.5f;



    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    
    private float direction;
    private float stateTimer;
    private bool _isChaos = false;

    // We can use your Enum to control logic later
    public EnemyState currentState = EnemyState.NormalWalking;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.gravityScale = 1f; 
        
        // Start by moving right
        direction = 1;
        stateTimer = wanderTime;
    }
    private void Start()
    {
        SubscribeToModeEvents();
    }
    private void SubscribeToModeEvents()
    {
        GameManager.OnStateChanged += StateChanged;
    }
    private void StateChanged(bool isChaos)
    {
        _isChaos = isChaos;
        if (animator != null)
        {
            animator.SetBool("IsChaos", _isChaos);
        }
    }
    private void Update()
    {
        if(GameManager.Instance.State != GameState.Playing)
            return;
        HandleAI();
        HandleAnimations();
        HandleDirection();
    }
    private void FixedUpdate()
    {
        if(GameManager.Instance.State != GameState.Playing)
            return;
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    private void HandleAI()
    {
        if (currentState == EnemyState.NormalWalking || currentState == EnemyState.ChaosWalking)
        {
            // 1. Timer-based random direction change
            stateTimer -= Time.deltaTime;
            if (stateTimer <= 0)
            {
                ChangeDirection("Timer Passed");
            }

            // 2. Obstacle/Ledge detection
            if (IsHittingWall())
            {
                ChangeDirection("hit wall");
            }
        }
        else if (currentState == EnemyState.Idle)
        {
            direction = 0;
        }
        
}



    private void ChangeDirection(string reason)
    {
        direction = (direction == 0) ? 1 : direction * -1;
        Debug.Log($"Enemy turned because: {reason}");

        stateTimer = Random.Range(wanderTime * 0.5f, wanderTime * 1.5f); // Randomize next flip
    }

    private bool IsHittingWall()
    {
        // Shoot a ray forward to see if we are walking into a wall
        Vector2 rayOrigin = transform.position + new Vector3(direction * 0.2f, 0, 0);

        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.right * direction,wallDetectionDistance , groundLayer);
        
        return hit.collider != null && hit.transform != transform;
    }

    private void HandleAnimations()
    {
        if (animator == null) return;
        bool isMoving = Mathf.Abs(direction) > 0.01f;
        animator.SetBool("IsMoving", isMoving);
    }

    private void HandleDirection()
    {
        if (direction == 0.0f)
        {
            return;
        }

        spriteRenderer.flipX = direction > 0;
    }

    private void OnDrawGizmos()
    {
        // Visualize the wall sensor
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, Vector2.right * direction * wallDetectionDistance);
    }
}
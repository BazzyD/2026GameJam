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
public class EnemyMovmentController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 4f; // AI usually moves slower than players
    [SerializeField] private float wanderTime = 2f; // How long to walk in one direction

    [Header("Detection")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float wallDetectionDistance = 0.6f;
    [SerializeField] private float floorDetectionDistance = 1.0f;
    [SerializeField] private float rayOffset = 0.5f;
    
    [Header("Combat Settings")]
    [SerializeField] private float timeBetweenThrows = 3f; // How often to throw
    private float throwTimer;
    private bool isActionLocked; // Prevents AI from trying to throw while already throwing
    
    [Header("Throwing Settings")]
    [SerializeField] private GameObject goodProjectilePrefab;
    [SerializeField] private GameObject badProjectilePrefab;
    [SerializeField] private Transform throwPoint;



    private Rigidbody2D rb;
    private Animator animator;
    
    private float direction;
    private int facingDirection = 1;
    private float stateTimer;

    // We can use your Enum to control logic later
    public EnemyState currentState = EnemyState.NormalWalking;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.gravityScale = 1f; 
        
        direction = 1;
        stateTimer = wanderTime;
    }

    private void Update()
    {
        HandleAI();
        HandleAnimations();
        HandleDirection();
    }

    private void HandleAI()
    {

        
        if (currentState != EnemyState.Idle)
        {
            stateTimer -= Time.deltaTime;
            if (stateTimer <= 0) ChangeDirection("Timer Passed");

            if (IsHittingWall()) ChangeDirection("hit wall");
            else if (IsAtLedge()) ChangeDirection("at ledge");
        }
        
        // 2. Throwing Transition Logic
        if (!isActionLocked && (currentState == EnemyState.NormalWalking || currentState == EnemyState.ChaosWalking))
        {
            throwTimer += Time.deltaTime;
            if (throwTimer >= timeBetweenThrows)
            {
                // bool isChaos = GameManager.Instance.IsChaosMode;
                bool isChaos = false;

                // switch state
                //currentState = isChaos ? EnemyState.ChaosThrowing : EnemyState.NormalThrowing;

                StartCoroutine(ThrowRoutine(isChaos));
                
                // Reset timer
                throwTimer = 0;
            }
        }
    }

    private void ChangeDirection(string reason)
    {
        direction = (direction == 0) ? facingDirection : direction * -1;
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

    private bool IsAtLedge()
    {
        // Shoot a ray down in front of the enemy to see if there is still floor
        Vector2 rayOrigin = transform.position + new Vector3(direction * rayOffset, 0, 0);
        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.down, floorDetectionDistance, groundLayer);
        
        return hit.collider == null; // No floor = ledge
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    private void HandleAnimations()
    {
        if (animator == null) return;
        bool isMoving = Mathf.Abs(direction) > 0.01f;
        animator.SetBool("IsMoving", isMoving);
    }

    private void HandleDirection()
    {
        if (direction > 0) facingDirection = 1;
        else if (direction < 0) facingDirection = -1;

        transform.localScale = new Vector3(facingDirection, 1f, 1f);
    }

    private IEnumerator ThrowRoutine(bool isChaos)
    {
        isActionLocked = true; // Prevents overlapping throws

        animator.SetTrigger("Throw");

        yield return new WaitForSeconds(0.4f); // Wind-up

        // Decide which prefab to use based on GameManager
        GameObject prefabToSpawn = isChaos ? badProjectilePrefab : goodProjectilePrefab;
        
        GameObject projObj = Instantiate(prefabToSpawn, throwPoint.position, Quaternion.identity);
        
        // Both scripts inherit from ProjectileBase, so we can treat them as the same type here
        ProjectileBase projScript = projObj.GetComponent<ProjectileBase>();
        projScript.Initialize(facingDirection);

        yield return new WaitForSeconds(0.4f); // Recovery
        currentState = isChaos ? EnemyState.ChaosWalking : EnemyState.NormalWalking;
        isActionLocked = false;
    }

    private void OnDrawGizmos()
    {
        // Visualize the wall sensor
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, Vector2.right * direction * wallDetectionDistance);

        // Visualize the ledge sensor
        Gizmos.color = Color.blue;
        Vector2 ledgeOrigin = transform.position + new Vector3(direction * rayOffset, 0, 0);
        Gizmos.DrawRay(ledgeOrigin, Vector2.down * floorDetectionDistance);
    }
}
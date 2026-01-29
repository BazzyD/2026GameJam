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

/// <summary>
/// [CHANGED] Added: explicit mode enum that LevelRunner sets (Normal vs Chaos).
/// This replaces any need to infer "isChaos" from GameManager or a bool.
/// </summary>
public enum LibrarianMode
{
    Normal = 0,
    Chaos = 1
}

/// <summary>
/// [CHANGED] Added: ThrowSettings struct lives on the librarian side (your preference).
/// [CHANGED] Removed: isEvil flag (we already know mode via LibrarianMode).
/// LevelRunner just pushes numbers; librarian decides which prefab to use based on mode.
/// </summary>
public struct ThrowSettings
{
    public float intervalSeconds;     // time between throws (scaled time)
    public float speed;               // projectile speed (optional: if projectile supports it)
    public float chaosBurstChance;    // 0..1 (ignored in Normal)
    public int chaosBurstCount;       // >=1 (ignored in Normal)
}

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovementController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float wanderTime = 2f;

    [Header("Detection")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float wallDetectionDistance = 0.6f;
    [SerializeField] private float floorDetectionDistance = 1.0f;
    [SerializeField] private float rayOffset = 0.5f;

    // =========================
    // Combat / Throwing
    // =========================

    [Header("Throwing Prefabs / Point")]
    [SerializeField] private GameObject goodProjectilePrefab;
    [SerializeField] private GameObject badProjectilePrefab;
    [SerializeField] private Transform throwPoint;

    [Header("Throw Animation Timing")]
    [SerializeField] private float windupSeconds = 0.4f;
    [SerializeField] private float recoverySeconds = 0.4f;

    [Header("Fallback (used only if LevelRunner never calls ApplyThrowSettings yet)")]
    [SerializeField] private float defaultIntervalSeconds = 3f;

    private Rigidbody2D rb;
    private Animator animator;

    private float direction;
    private int facingDirection = 1;
    private float stateTimer;

    public EnemyState currentState = EnemyState.NormalWalking;

    // [CHANGED] Removed original: timeBetweenThrows + throwTimer throwing logic in Update.
    // Now LevelRunner drives throwing by calling StartThrowing/StopThrowing.

    // [CHANGED] Added: mode & settings are stored here and pushed from LevelRunner.
    private LibrarianMode _mode = LibrarianMode.Normal;
    private ThrowSettings _settings;

    // [CHANGED] Added: coroutine-driven throw loop (instead of Update timer).
    private Coroutine _throwLoopCo;

    // [CHANGED] Removed per your request: _throwingEnabled bool.
    // ThrowLoop simply runs while the coroutine exists.
    // StartThrowing() starts it, StopThrowing() stops it.

    // [CHANGED] Renamed/repurposed: still prevents overlapping throw actions.
    private bool _isActionLocked;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.gravityScale = 1f;

        direction = 1;
        stateTimer = wanderTime;

        // [CHANGED] Added: initialize default settings so it works even before LevelRunner pushes real values.
        _settings = new ThrowSettings
        {
            intervalSeconds = Mathf.Max(0.05f, defaultIntervalSeconds),
            speed = 0f,
            chaosBurstChance = 0f,
            chaosBurstCount = 1
        };
    }

    private void Update()
    {
        HandleAI();
        HandleAnimations();
        HandleDirection();

        // [CHANGED] Removed: original throwTimer/timeBetweenThrows logic from Update.
        // Throwing is now controlled by StartThrowing/StopThrowing (called by LevelRunner).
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

        // [CHANGED] Removed: old "throwing transition logic" here.
    }

    private void ChangeDirection(string reason)
    {
        direction = (direction == 0) ? facingDirection : direction * -1;

        // [CHANGED] Kept: randomize next flip timer.
        stateTimer = Random.Range(wanderTime * 0.5f, wanderTime * 1.5f);
    }

    private bool IsHittingWall()
    {
        Vector2 rayOrigin = transform.position + new Vector3(direction * 0.2f, 0, 0);
        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.right * direction, wallDetectionDistance, groundLayer);
        return hit.collider != null && hit.transform != transform;
    }

    private bool IsAtLedge()
    {
        Vector2 rayOrigin = transform.position + new Vector3(direction * rayOffset, 0, 0);
        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.down, floorDetectionDistance, groundLayer);
        return hit.collider == null;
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

    // =========================================================
    // [CHANGED] New public API for LevelRunner integration
    // =========================================================

    /// <summary>
    /// [CHANGED] Added: LevelRunner calls this when switching modes.
    /// We store mode and optionally set state for animations.
    /// </summary>
    public void SetMode(LibrarianMode mode)
    {
        _mode = mode;

        // [CHANGED] Updated because we removed _throwingEnabled:
        // If the throw coroutine exists, we consider ourselves "throwing"; otherwise "walking".
        bool isThrowing = (_throwLoopCo != null);

        if (_mode == LibrarianMode.Chaos)
            currentState = isThrowing ? EnemyState.ChaosThrowing : EnemyState.ChaosWalking;
        else
            currentState = isThrowing ? EnemyState.NormalThrowing : EnemyState.NormalWalking;
    }

    /// <summary>
    /// [CHANGED] Added: LevelRunner pushes current difficulty values here.
    /// </summary>
    public void ApplyThrowSettings(ThrowSettings settings)
    {
        // [CHANGED] Added: safety clamps
        settings.intervalSeconds = Mathf.Max(0.05f, settings.intervalSeconds);
        settings.chaosBurstChance = Mathf.Clamp01(settings.chaosBurstChance);
        settings.chaosBurstCount = Mathf.Clamp(settings.chaosBurstCount, 1, 10);
        print("here");

        _settings = settings;
    }

    /// <summary>
    /// [CHANGED] Added: LevelRunner calls this at the start of a segment.
    /// Starts a coroutine that repeatedly throws until StopThrowing() is called.
    /// </summary>
    public void StartThrowing()
    {
        // [CHANGED] Removed _throwingEnabled; now we just ensure a loop coroutine exists.
        if (_throwLoopCo == null)
            _throwLoopCo = StartCoroutine(ThrowLoop());

        // [CHANGED] Keep state consistent
        currentState = (_mode == LibrarianMode.Chaos) ? EnemyState.ChaosThrowing : EnemyState.NormalThrowing;
    }

    /// <summary>
    /// [CHANGED] Added: LevelRunner calls this when segment ends / level stops / pause.
    /// Stops throwing immediately.
    /// </summary>
    public void StopThrowing()
    {
        // [CHANGED] Removed _throwingEnabled; stopping the coroutine is the "off" switch.
        if (_throwLoopCo != null)
        {
            StopCoroutine(_throwLoopCo);
            _throwLoopCo = null;
        }

        // [CHANGED] Added: return to walking state
        currentState = (_mode == LibrarianMode.Chaos) ? EnemyState.ChaosWalking : EnemyState.NormalWalking;

        _isActionLocked = false;
    }

    // =========================================================
    // [CHANGED] Throwing implementation (coroutine-based)
    // =========================================================

    /// <summary>
    /// [CHANGED] Added: replaces old Update timer.
    /// Uses WaitForSeconds (scaled), so Time.timeScale = 0 pauses automatically.
    /// [CHANGED] Updated because we removed _throwingEnabled:
    /// - loop runs forever until StopThrowing() stops the coroutine
    /// </summary>
    private IEnumerator ThrowLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(_settings.intervalSeconds);

            // If StopThrowing was called during the wait, this coroutine would have been stopped already.
            // This line is still useful to avoid overlapping throw actions.
            if (_isActionLocked) continue;

            yield return ThrowRoutine();
        }
        // (unreachable unless you add a break condition)
    }

    /// <summary>
    /// [CHANGED] Modified: no longer takes "isChaos" param.
    /// Mode is stored in _mode and determines good/bad prefab + burst behavior.
    /// </summary>
    private IEnumerator ThrowRoutine()
    {
        _isActionLocked = true;

        if (animator != null)
            animator.SetTrigger("Throw");

        yield return new WaitForSeconds(windupSeconds);

        bool isChaos = (_mode == LibrarianMode.Chaos);

        // [CHANGED] Added: chaos burst logic
        int count = 1;
        if (isChaos && _settings.chaosBurstCount > 1 && Random.value < _settings.chaosBurstChance)
            count = _settings.chaosBurstCount;

        for (int i = 0; i < count; i++)
        {
            SpawnProjectile(isChaos);

            // [CHANGED] Added: tiny spacing so bursts read as a burst (optional)
            if (count > 1)
                yield return new WaitForSeconds(0.06f);
        }

        yield return new WaitForSeconds(recoverySeconds);

        _isActionLocked = false;

        // [CHANGED] Updated because we removed _throwingEnabled:
        // If the throw coroutine exists, we stay in a throwing state; otherwise walking.
        bool isThrowing = (_throwLoopCo != null);
        if (isThrowing)
            currentState = isChaos ? EnemyState.ChaosThrowing : EnemyState.NormalThrowing;
        else
            currentState = isChaos ? EnemyState.ChaosWalking : EnemyState.NormalWalking;
    }

    /// <summary>
    /// [CHANGED] Modified: chooses prefab based on isChaos (mode) instead of external bool or GameManager.
    /// Still uses your ProjectileBase.Initialize(facingDirection) so it works with your existing projectiles.
    /// Speed is NOT forced here yet (you can add it later when ProjectileBase supports it).
    /// </summary>
    private void SpawnProjectile(bool isChaos)
    {
        if (throwPoint == null) return;

        GameObject prefabToSpawn = isChaos ? badProjectilePrefab : goodProjectilePrefab;
        if (prefabToSpawn == null) return;

        GameObject projObj = Instantiate(prefabToSpawn, throwPoint.position, Quaternion.identity);

        ProjectileBase projScript = projObj.GetComponent<ProjectileBase>();
        if (projScript != null)
            projScript.Initialize(facingDirection);

        // [CHANGED] Note: when you update ProjectileBase to accept speed/settings,
        // this is the place to pass _settings.speed.
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, Vector2.right * direction * wallDetectionDistance);

        Gizmos.color = Color.blue;
        Vector2 ledgeOrigin = transform.position + new Vector3(direction * rayOffset, 0, 0);
        Gizmos.DrawRay(ledgeOrigin, Vector2.down * floorDetectionDistance);
    }
}

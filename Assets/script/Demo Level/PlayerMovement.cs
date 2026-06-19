using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMove : MonoBehaviour
{
    // --- STATE MACHINE ---
    public enum PlayerState { Driving, OnFoot, Dead }

    [Header("Player State")]
    public PlayerState currentState = PlayerState.Driving;

    [Header("Movement Settings (Bike)")]
    [SerializeField] private float speed = 10f;                 // backing field for BikeSpeed
    [SerializeField] private float backwardSpeedMultiplier = 0.5f;
    [SerializeField] private float jumpForce = 12f;

    [Header("Movement Settings (On Foot)")]
    [SerializeField] private float walkingSpeed = 5f;           // backing field for WalkingSpeed
    [SerializeField] private float walkingJumpForce = 8f;

    [Header("Base Setup")]
    [SerializeField] private float gravityScale = 4f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    [Header("Jump Settings")]
    [SerializeField] private int maxJumps = 1;
    private int jumpsRemaining;

    // --- INVINCIBILITY / SHIELD ---
    public bool isInvincible { get; private set; } = false;
    [Header("Shield Feedback")]
    [SerializeField] private float shieldDuration = 3f;

    [Header("Custom Dismount / Return Settings")]
    [SerializeField] private string bikeResetTrigger = "GetOnBike";

    [Header("Crash Handling")]
    [SerializeField] private float postCrashStunTime = 0.25f; // brief lockout so the transition reads
    private float stunTimer = 0f;

    [Header("Displacement Settings")]
    [Tooltip("How far down on the Y axis the player moves when crashing forward.")]
    [SerializeField] private float forwardCrashYOffset = -0.2f;

    [Header("Physics Materials (Optional)")]
    [SerializeField] private PhysicsMaterial2D airMaterial; // assign only if you really need mid-air friction

    private Rigidbody2D body;
    public CoinManager cm;

    // --- Public properties for safe external access (e.g., SpeedBoost) ---
    public float BikeSpeed
    {
        get { return speed; }
        set { speed = Mathf.Max(0f, value); }
    }

    public float WalkingSpeed
    {
        get { return walkingSpeed; }
        set { walkingSpeed = Mathf.Max(0f, value); }
    }

    // --- Animator parameter hashes (must match Animator parameter names) ---
    private static readonly int Param_IsOnFoot = Animator.StringToHash("isOnFoot");
    private static readonly int Param_IsMoving = Animator.StringToHash("isMoving");       // bike locomotion
    private static readonly int Param_IsReversing = Animator.StringToHash("isReversing");     // note spelling from your controller
    private static readonly int Param_IsRunning = Animator.StringToHash("isRunning");      // on-foot locomotion
    private static readonly int Param_IsJumpingBike = Animator.StringToHash("isJumping");      // bike jump flag
    private static readonly int Param_IsJumpingFoot = Animator.StringToHash("isJumpingOnFoot");// on-foot jump flag
    private static readonly int Param_IsBoosting = Animator.StringToHash("isBoosting");     // optional
    private static readonly int Param_GetOnBike = Animator.StringToHash("GetOnBike");      // trigger
    private static readonly int Param_Death = Animator.StringToHash("Death");              // trigger

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = gravityScale;
        body.freezeRotation = true;

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (animator == null)
            animator = GetComponent<Animator>();

        jumpsRemaining = maxJumps;
    }

    private void OnEnable()
    {
        if (body == null) body = GetComponent<Rigidbody2D>();

        if (body != null)
        {
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.simulated = true;
        }

        jumpsRemaining = maxJumps;

        if (animator != null)
        {
            animator.SetBool(Param_IsJumpingBike, false);
            animator.SetBool(Param_IsJumpingFoot, false);
            animator.SetBool(Param_IsMoving, false);
            animator.SetBool(Param_IsReversing, false);
            animator.SetBool(Param_IsRunning, false);
            animator.SetBool(Param_IsBoosting, false);
        }
    }

    private void Update()
    {
        if (currentState == PlayerState.Dead) return;

        // Countdown gate: freeze horizontal movement during pre-game countdown
        if (GameManagerScript.instance != null && GameManagerScript.instance.IsCountdownActive)
        {
            if (body != null)
                body.linearVelocity = new Vector2(0f, body.linearVelocity.y);

            if (animator != null)
            {
                animator.SetBool(Param_IsMoving, false);
                animator.SetBool(Param_IsReversing, false);
                animator.SetBool(Param_IsRunning, false);
            }
            return;
        }

        // Brief stun after crash/dismount
        if (stunTimer > 0f)
        {
            stunTimer -= Time.deltaTime;
            if (body != null)
                body.linearVelocity = new Vector2(0f, body.linearVelocity.y);

            if (animator != null)
            {
                animator.SetBool(Param_IsMoving, false);
                animator.SetBool(Param_IsReversing, false);
                animator.SetBool(Param_IsRunning, false);
            }
            return;
        }

        // Input
        float horizontalInput = Input.GetAxis("Horizontal");
        bool jumpPressed = Input.GetKeyDown(KeyCode.W);

        // State-specific movement
        if (currentState == PlayerState.Driving)
        {
            HandleDriving(horizontalInput, jumpPressed);
        }
        else if (currentState == PlayerState.OnFoot)
        {
            HandleOnFoot(horizontalInput, jumpPressed);
        }

        // Optional mid-air material
        if (airMaterial != null)
            body.sharedMaterial = airMaterial;
    }

    private void HandleDriving(float horizontalInput, bool jumpPressed)
    {
        float moveSpeed = horizontalInput < 0 ? speed * backwardSpeedMultiplier : speed;
        body.linearVelocity = new Vector2(horizontalInput * moveSpeed, body.linearVelocity.y);

        if (animator != null)
        {
            animator.SetBool(Param_IsOnFoot, false);
            animator.SetBool(Param_IsMoving, horizontalInput > 0.01f);
            animator.SetBool(Param_IsReversing, horizontalInput < -0.01f);
            animator.SetBool(Param_IsRunning, false);
        }

        if (jumpPressed && jumpsRemaining > 0)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
            jumpsRemaining--;
            if (animator != null)
            {
                animator.SetBool(Param_IsJumpingBike, true);
                animator.SetBool(Param_IsJumpingFoot, false);
            }
        }
    }

    private void HandleOnFoot(float horizontalInput, bool jumpPressed)
    {
        body.linearVelocity = new Vector2(horizontalInput * walkingSpeed, body.linearVelocity.y);

        // Facing
        if (spriteRenderer != null)
        {
            if (horizontalInput > 0.01f) spriteRenderer.flipX = false;
            else if (horizontalInput < -0.01f) spriteRenderer.flipX = true;
        }

        if (animator != null)
        {
            animator.SetBool(Param_IsOnFoot, true);
            animator.SetBool(Param_IsRunning, Mathf.Abs(horizontalInput) > 0.01f);
            animator.SetBool(Param_IsMoving, false);
            animator.SetBool(Param_IsReversing, false);
        }

        if (jumpPressed && jumpsRemaining > 0)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, walkingJumpForce);
            jumpsRemaining--;
            if (animator != null)
            {
                animator.SetBool(Param_IsJumpingFoot, true);
                animator.SetBool(Param_IsJumpingBike, false);
            }
        }
    }

    // Called by pothole/crash logic
    public void FallOffBike()
    {
        if (currentState == PlayerState.Dead) return;

        currentState = PlayerState.OnFoot;
        jumpsRemaining = maxJumps;
        stunTimer = postCrashStunTime;

        if (animator != null)
        {
            animator.SetBool(Param_IsOnFoot, true);
            animator.SetBool(Param_IsMoving, false);
            animator.SetBool(Param_IsReversing, false);
            animator.SetBool(Param_IsJumpingBike, false);
        }
    }

    // Called when re-mounting bike
    public void ReturnToBike()
    {
        if (currentState == PlayerState.Dead) return;

        currentState = PlayerState.Driving;
        enabled = true;
        jumpsRemaining = maxJumps;

        CameraMovement camScript = Camera.main.GetComponent<CameraMovement>();
        if (camScript != null)
        {
            camScript.SetCrashOffset(0f);
        }

        if (animator == null) animator = GetComponent<Animator>() ?? GetComponentInChildren<Animator>();

        if (animator != null)
        {
            animator.SetBool(Param_IsOnFoot, false);
            animator.SetBool(Param_IsRunning, false);
            animator.SetBool(Param_IsJumpingFoot, false);
            animator.SetTrigger(Param_GetOnBike);
        }
    }

    // KILLS THE PLAYER AND ENGAGES ANIMATION
    public void Die(GameObject deathScreenUI)
    {
        if (currentState == PlayerState.Dead) return;
        currentState = PlayerState.Dead;

        // Freeze mechanics and anchor physical position
        if (body != null)
        {
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.simulated = false; // Turn off physics updates so they freeze instantly
        }

        // Apply the standalone crash offset to the main transform
        Vector3 crashedPosition = transform.position;
        crashedPosition.y += forwardCrashYOffset;
        transform.position = crashedPosition;

        // Trigger your layout death clip parameter
        if (animator != null)
        {
            animator.SetTrigger(Param_Death);
        }

        // Wait 2 seconds for the death sprite tracking to look awesome before overlaying UI canvas
        StartCoroutine(ShowDeathScreenDelay(deathScreenUI, 2f));
    }

    private IEnumerator ShowDeathScreenDelay(GameObject uiMenu, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (uiMenu != null)
        {
            uiMenu.SetActive(true);
        }
    }

    public void TriggerRespawnShield()
    {
        StartCoroutine(ShieldRoutine(shieldDuration));
    }

    private IEnumerator ShieldRoutine(float duration)
    {
        isInvincible = true;

        int playerLayer = gameObject.layer;
        int taxiLayer = LayerMask.NameToLayer("Taxi");

        if (taxiLayer != -1)
            Physics2D.IgnoreLayerCollision(playerLayer, taxiLayer, true);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (spriteRenderer != null)
            {
                Color c = spriteRenderer.color;
                c.a = (Mathf.Approximately(c.a, 1f)) ? 0.3f : 1f;
                spriteRenderer.color = c;
            }

            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = 1f;
            spriteRenderer.color = c;
        }

        if (taxiLayer != -1)
            Physics2D.IgnoreLayerCollision(playerLayer, taxiLayer, false);

        isInvincible = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (currentState == PlayerState.Dead) return;
        if (isInvincible && collision.gameObject.CompareTag("Taxi")) return;

        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsRemaining = maxJumps;
            if (animator != null)
            {
                animator.SetBool(Param_IsJumpingBike, false);
                animator.SetBool(Param_IsJumpingFoot, false);
            }
        }

        if (airMaterial != null)
            body.sharedMaterial = null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (currentState == PlayerState.Dead) return;
        if (isInvincible && other.gameObject.CompareTag("Taxi")) return;

        if (other.gameObject.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            if (cm != null) cm.coinCount++;
        }
    }
}
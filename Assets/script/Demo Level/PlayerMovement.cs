using UnityEngine;
using System.Collections;

public class PlayerMove : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 10f;
    [SerializeField] private float backwardSpeedMultiplier = 0.5f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float gravityScale = 4f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    [Header("Jump Settings")]
    [SerializeField] private int maxJumps = 1;
    private int jumpsRemaining;

    // --- SHIELD SYSTEM VARIABLES ---
    public bool isInvincible { get; private set; } = false;
    [Header("Shield Feedback")]
    [SerializeField] private float shieldDuration = 3f;

    private Rigidbody2D body;
    public CoinManager cm;
    private PhysicsMaterial2D airMaterial;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = gravityScale;
        body.freezeRotation = true;
        jumpsRemaining = maxJumps;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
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
            animator.SetBool("isJumping", false);
            // Reset movement states on enable
            animator.SetBool("isMoving", false);
            animator.SetBool("isReversing", false);
        }
    }

    private void Update()
    {
        if (GameManagerScript.instance != null && GameManagerScript.instance.IsCountdownActive)
        {
            if (body != null)
            {
                body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
            }
            // Clear movement states during countdown
            if (animator != null)
            {
                animator.SetBool("isMoving", false);
                animator.SetBool("isReversing", false);
            }
            return;
        }

        float horizontalInput = Input.GetAxis("Horizontal");
        float moveSpeed = speed;

        if (horizontalInput < 0)
        {
            moveSpeed *= backwardSpeedMultiplier;
        }

        body.linearVelocity = new Vector2(horizontalInput * moveSpeed, body.linearVelocity.y);

        // --- FIXED: UPDATING THE ANIMATOR PARAMETERS ---
        if (animator != null)
        {
            // 1. Check if moving forward (D key or Right Arrow)
            animator.SetBool("isMoving", horizontalInput > 0.01f);

            // 2. Check if reversing backward (A key or Left Arrow)
            animator.SetBool("isReversing", horizontalInput < -0.01f);
        }

        if (Input.GetKeyDown(KeyCode.W) && jumpsRemaining > 0)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
            jumpsRemaining--;

            if (animator != null) animator.SetBool("isJumping", true);
        }

        body.sharedMaterial = airMaterial;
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
        {
            Physics2D.IgnoreLayerCollision(playerLayer, taxiLayer, true);
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (spriteRenderer != null)
            {
                Color c = spriteRenderer.color;
                c.a = (c.a == 1f) ? 0.3f : 1f;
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
        {
            Physics2D.IgnoreLayerCollision(playerLayer, taxiLayer, false);
        }

        isInvincible = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isInvincible && collision.gameObject.CompareTag("Taxi"))
        {
            return;
        }

        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsRemaining = maxJumps;

            if (animator != null) animator.SetBool("isJumping", false);
        }
        body.sharedMaterial = null;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isInvincible && other.gameObject.CompareTag("Taxi"))
        {
            return;
        }

        if (other.gameObject.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            if (cm != null)
            {
                cm.coinCount++;
            }
        }
    }
}
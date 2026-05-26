using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [Header("Movement Settings")]
    // FIXED: Changed to public so PlayerSpeedBoost can modify it!
    public float speed = 10f;
    [SerializeField] private float backwardSpeedMultiplier = 0.5f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float gravityScale = 4f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    [Header("Jump Settings")]
    [SerializeField] private int maxJumps = 1;
    private int jumpsRemaining;

    private Rigidbody2D body;
    public CoinManager cm;
    private PhysicsMaterial2D airMaterial;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = gravityScale;
        body.freezeRotation = true;
        jumpsRemaining = maxJumps;
    }

    private void Update()
    {
        // FIXED: If the script component is disabled by StartLaunch, 
        // Update() won't execute, preventing gravity and velocity bugs during the intro!
        float horizontalInput = Input.GetAxis("Horizontal");
        float moveSpeed = speed;

        // Optional: Apply the backward multiplier if moving backward (left)
        if (horizontalInput < 0)
        {
            moveSpeed *= backwardSpeedMultiplier;
        }

        body.linearVelocity = new Vector2(horizontalInput * moveSpeed, body.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.W) && jumpsRemaining > 0)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
            jumpsRemaining--;

            if (animator != null) animator.SetBool("isJumping", true);
        }

        body.sharedMaterial = airMaterial;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsRemaining = maxJumps;

            if (animator != null) animator.SetBool("isJumping", false);
        }
        body.sharedMaterial = null;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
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
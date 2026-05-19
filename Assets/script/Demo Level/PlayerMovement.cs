using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float backwardSpeedMultiplier = 0.5f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float gravityScale = 4f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    [Header("Jump Settings")]
    [SerializeField] private int maxJumps = 1;
    private int jumpsRemaining;

    [Header("Boost Settings")]
    [SerializeField] private float boostMultiplier = 1.5f;
    [SerializeField] private KeyCode boostKey = KeyCode.LeftShift;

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

        float horizontalInput = Input.GetAxis("Horizontal");
        float moveSpeed = speed;

        
        if (horizontalInput > 0 && Input.GetKey(boostKey))
        {
            // State: Boosting Forward
            moveSpeed *= boostMultiplier;
            animator.SetBool("isBoosting", true);
            animator.SetBool("isReversing", false);
        }
        else if (horizontalInput < 0)
        {
            
            moveSpeed *= backwardSpeedMultiplier;
            animator.SetBool("isReversing", true);
            animator.SetBool("isBoosting", false);
        }
        else
        {
            
            animator.SetBool("isBoosting", false);
            animator.SetBool("isReversing", false);
        }

        if (horizontalInput != 0)
        {
            animator.SetBool("isMoving", true);

        }
        else
        {
            animator.SetBool("isMoving", false);
        }

        body.linearVelocity = new Vector2(horizontalInput * moveSpeed, body.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.W) && jumpsRemaining > 0)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
            jumpsRemaining--;

            animator.SetBool("isJumping", true);
        }
        body.sharedMaterial = airMaterial;
        

    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsRemaining = maxJumps;

            animator.SetBool("isJumping", false);
        }
        body.sharedMaterial = null;
    }

     void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Coin"))
            {
            Destroy(other.gameObject);
            cm.coinCount++;
        }
    }
}
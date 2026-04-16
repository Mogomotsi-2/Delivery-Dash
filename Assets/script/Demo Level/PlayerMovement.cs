using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float backwardSpeedMultiplier = 0.5f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float gravityScale = 4f;

    [Header("Jump Settings")]
    [SerializeField] private int maxJumps = 2;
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
        float horizontalInput = Input.GetAxis("Horizontal");

        // Determines the current move speed
        float moveSpeed = speed;

        
        if (horizontalInput < 0)
        {
            moveSpeed *= backwardSpeedMultiplier;
        }

        body.linearVelocity = new Vector2(horizontalInput * moveSpeed, body.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.W) && jumpsRemaining > 0)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
            jumpsRemaining--;
        }
        body.sharedMaterial = airMaterial;
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsRemaining = maxJumps;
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
using UnityEngine;

public class TaxiObstacle : MonoBehaviour
{
    [Header("Target UI Settings")]
    [Tooltip("Drag your Canvas Death Screen GameObject panel into this slot via the Inspector!")]
    [SerializeField] private GameObject deathScreenUI;

    [Header("Collision Filtering")]
    [SerializeField] private string playerTag = "Player";

    [Header("Bounce Settings")]
    [Tooltip("How high the player gets shot up when landing on the roof.")]
    [SerializeField] private float roofBounceForce = 12f;

    [Tooltip("How high above the taxi's center the player must be to trigger a bounce. Lower values make bouncing easier.")]
    [SerializeField] private float bounceHeightThreshold = 0.2f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(playerTag))
        {
            PlayerMove playerScript = collision.gameObject.GetComponent<PlayerMove>();

            if (playerScript != null)
            {
                // If the player is invincible (has a global blinking respawn shield), ignore the hit completely
                if (playerScript.isInvincible) return;

                // --- NEW: Check if the player has an active manual inventory item shield ---
                PlayerShield shield = collision.gameObject.GetComponent<PlayerShield>();
                if (shield != null && shield.isShieldActive)
                {
                    // Shield is active! Destroy/Bounce the taxi instead of dying
                    Destroy(gameObject);
                    return;
                }

                // --- FOOLPROOF HEIGHT CHECK ---
                float playerHeight = collision.transform.position.y;
                float taxiHeight = transform.position.y;

                if (playerHeight > taxiHeight + bounceHeightThreshold)
                {
                    Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
                    if (playerRb != null)
                    {
                        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, roofBounceForce);

                        Animator playerAnim = collision.gameObject.GetComponent<Animator>();
                        if (playerAnim != null)
                        {
                            playerAnim.SetBool("isJumping", true);
                        }
                    }
                    Debug.Log("Taxi: Player landed safely on top! BOUNCE!");
                    return;
                }

                // --- DEFAULT SIDE CRASH LOGIC ---
                Vector2 hitNormal = collision.contacts[0].normal;
                if (hitNormal.x > 0.5f)
                {
                    Debug.Log("Taxi: Player struck the LEFT side panel! Initiating death sequence...");
                    playerScript.Die(deathScreenUI);
                }
            }
        }
    }
}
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
                // Ignore if invincible
                if (playerScript.isInvincible) return;

                // --- SHIELD LOGIC ---
                PlayerShield shield = collision.gameObject.GetComponent<PlayerShield>();
                if (shield != null && shield.isShieldActive)
                {
                    float playerHeight = collision.transform.position.y;
                    float taxiHeight = transform.position.y;

                    // Roof bounce → keep shield and taxi intact
                    if (playerHeight > taxiHeight + bounceHeightThreshold)
                    {
                        Debug.Log("TaxiObstacle: Shield active but roof bounce detected. Keeping shield and taxi intact.");
                        // Bounce logic continues below
                    }
                    else
                    {
                        // Side collision → shield breaks, taxi destroyed
                        Debug.Log("TaxiObstacle: Shield absorbed side impact! Removing shield and taxi.");

                        // FIX: Give player a tiny temporary invincibility window so next frames don't re-kill them while this object destroys!
                        playerScript.TriggerRespawnShield();

                        shield.DeactivateShieldEarly();
                        Destroy(gameObject);
                        return; // stop here, do NOT disable player or call Die()
                    }
                }

                // --- FOOLPROOF HEIGHT CHECK ---
                float playerHeightCheck = collision.transform.position.y;
                float taxiHeightCheck = transform.position.y;

                if (playerHeightCheck > taxiHeightCheck + bounceHeightThreshold)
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
                    Debug.Log("TaxiObstacle: Player landed safely on top! BOUNCE!");
                    return;
                }

                // --- DEFAULT SIDE CRASH LOGIC (only if shield was not active) ---
                Vector2 hitNormal = collision.contacts[0].normal;
                if (hitNormal.x > 0.5f)
                {
                    Debug.Log("TaxiObstacle: Player struck the LEFT side panel! Initiating death sequence...");
                    playerScript.Die(deathScreenUI); // Death animation only plays if shield was NOT active
                }
            }
        }
    }
}
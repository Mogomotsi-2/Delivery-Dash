using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public PlayerMove movement;

    [Header("Bounce Safety Settings")]
    [Tooltip("Must match the threshold in your Taxi script so they sync up perfectly.")]
    [SerializeField] private float bounceHeightThreshold = 0.2f;

    void OnCollisionEnter2D(Collision2D collisionInfo)
    {
        if (collisionInfo.collider.CompareTag("Taxi"))
        {
            // Check if the player has an active shield right now
            PlayerShield shield = GetComponent<PlayerShield>();
            if (shield != null && shield.isShieldActive)
            {
                return;
            }

            // --- NEW: INTERCEPT ROOF BOUNCE PREVENTING INSTANT DEATH ---
            float playerHeight = transform.position.y;
            float taxiHeight = collisionInfo.transform.position.y;

            // If the player is high enough to bounce, do nothing here! 
            // Let TaxiObstacle/TaxiColision handle the upward launch safely.
            if (playerHeight > taxiHeight + bounceHeightThreshold)
            {
                Debug.Log("PlayerCollision: Player is on top of the roof. Allowing taxi script to handle bounce!");
                return;
            }

            // --- DEFAULT SIDE CRASH LOGIC ---
            // If they weren't high enough to bounce, then they crashed into the side
            if (movement != null)
            {
                movement.enabled = false;
            }

            // Find the collision handler to trigger game over
            TaxiColision taxiScript = collisionInfo.gameObject.GetComponent<TaxiColision>();

            if (taxiScript != null)
            {
                taxiScript.TriggerGameOver();
            }
            else
            {
                TaxiColision backupScript = Object.FindFirstObjectByType<TaxiColision>();
                if (backupScript != null)
                {
                    backupScript.TriggerGameOver();
                }
            }
        }
    }
}
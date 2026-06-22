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
            // 1. Don't process collisions if the player is already dead
            if (movement != null && movement.currentState == PlayerMove.PlayerState.Dead) return;

            // 2. Also respect the invincibility flag on PlayerMove (set during respawn shield)
            if (movement != null && movement.isInvincible)
            {
                return;
            }

            // 3. --- CRITICAL SHIELD INTERCEPT ---
            // Check if the player has an active manual inventory shield item right now
            PlayerShield shield = GetComponent<PlayerShield>();
            if (shield != null && shield.isShieldActive)
            {
                Debug.Log("PlayerCollision: Shield is active! Safely bypassing all death logic.");
                return; // EXIT EARLY! Do not turn off movement, do not call game over!
            }

            // 4. --- INTERCEPT ROOF BOUNCE PREVENTING INSTANT DEATH ---
            float playerHeight = transform.position.y;
            float taxiHeight = collisionInfo.transform.position.y;

            if (playerHeight > taxiHeight + bounceHeightThreshold)
            {
                Debug.Log("PlayerCollision: Player is on top of the roof. Allowing taxi script to handle bounce!");
                return; // EXIT EARLY! Let the taxi script handle the bounce safely.
            }

            // 5. --- DEFAULT SIDE CRASH LOGIC ---
            // This code ONLY runs if the player had no shield, wasn't invincible, and didn't hit the roof!
            Debug.Log("PlayerCollision: Fatal side crash detected! Disabling controls...");

            if (movement != null)
            {
                movement.enabled = false;
            }

            // Find the collision handler to trigger game over sequence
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
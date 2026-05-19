using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public PlayerMove movement;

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
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    // Reference to your movement script to disable it on death
    public PlayerMove movement;

    // We use OnCollisionEnter2D for 2D platformers
    void OnCollisionEnter2D(Collision2D collisionInfo)
    {
        // Check if the object we hit has the tag "Taxi"
        if (collisionInfo.collider.CompareTag("Taxi"))
        {
            // 1. Stop the player from moving
            if (movement != null)
            {
                movement.enabled = false;
            }

            // 2. Find the GameManager on the Taxi we just hit and trigger Game Over
            GameManager gameManager = collisionInfo.gameObject.GetComponent<GameManager>();

            if (gameManager != null)
            {
                gameManager.TriggerGameOver();
            }
            else
            {
                // If the script isn't on the Taxi itself, try finding it in the scene
                Object.FindFirstObjectByType<GameManager>().TriggerGameOver();
            }
        }
    }
}
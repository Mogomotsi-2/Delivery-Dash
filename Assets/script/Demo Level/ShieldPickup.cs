using UnityEngine;

public class ShieldPickup : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            PlayerShield playerShield = other.GetComponent<PlayerShield>();

            if (playerShield != null)
            {
                // Try to add the shield to the player's stacked inventory
                bool pickedUpSuccessfully = playerShield.TryAddShieldToInventory();

                // Only destroy the pickup if the player actually had room to store it!
                if (pickedUpSuccessfully)
                {
                    // Optional: Play a pickup sound effect here if you have one!
                    Destroy(gameObject);
                }
                else
                {
                    Debug.Log("ShieldPickup: Player inventory full. Leaving item on the ground.");
                }
            }
        }
    }
}
using UnityEngine;

public class SpeedBoost : MonoBehaviour
{
    private bool isCollected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;
        if (!other.CompareTag("Player")) return;

        // Try to locate the boost inventory manager on the player
        PlayerBoostInventory boostInventory = other.GetComponent<PlayerBoostInventory>();
        if (boostInventory == null) return;

        // Ask the inventory to add a boost charge. It returns true if successful.
        if (boostInventory.TryAddBoost())
        {
            isCollected = true;
            Destroy(gameObject); // Completely clean up and remove the pickup object
        }
    }
}
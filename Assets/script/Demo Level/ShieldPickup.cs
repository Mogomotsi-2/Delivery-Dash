using UnityEngine;

public class ShieldPickup : MonoBehaviour
{
    [SerializeField] private float duration = 5f;
    [SerializeField] private string playerTag = "Player";

    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            
            PlayerShield playerShield = other.GetComponent<PlayerShield>();

            if (playerShield != null)
            {
                
                playerShield.ActivateShield(duration);
            }

            
            Destroy(gameObject);
        }
    }
}
using UnityEngine;

public class Coin : MonoBehaviour
{
    private bool hasBeenCollected = false; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Player") && !hasBeenCollected)
        {
            hasBeenCollected = true;

           
            CoinManager manager = FindFirstObjectByType<CoinManager>();
            if (manager != null)
            {
                manager.AddCoin();
            }

            
            Destroy(gameObject);
        }
    }
}
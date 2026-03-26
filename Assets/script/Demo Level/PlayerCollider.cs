using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
   
    public PlayerMove movement;

  
    void OnCollisionEnter2D(Collision2D collisionInfo)
    {
        
        if (collisionInfo.collider.CompareTag("Taxi"))
        {
           
            if (movement != null)
            {
                movement.enabled = false;
            }

            
            GameManager gameManager = collisionInfo.gameObject.GetComponent<GameManager>();

            if (gameManager != null)
            {
                gameManager.TriggerGameOver();
            }
            else
            {
                
                Object.FindFirstObjectByType<GameManager>().TriggerGameOver();
            }
        }
    }
}
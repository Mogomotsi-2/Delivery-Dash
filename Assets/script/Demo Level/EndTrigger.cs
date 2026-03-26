using UnityEngine;
using UnityEngine.SceneManagement;

public class EndTrigger : MonoBehaviour
{
    [Header("References")]
    public GameManagerScript gameManager;

    
    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Player"))
        {   
            if (gameManager != null)
            {
                gameManager.completeLevel();
            }
        }
    }
    public void LoadMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
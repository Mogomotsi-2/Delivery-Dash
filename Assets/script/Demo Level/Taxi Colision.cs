using UnityEngine;
using UnityEngine.SceneManagement;

public class TaxiColision : MonoBehaviour
{
    [Header("Collision Settings")]
    public string playerTag = "Player";

    [Header("Audio Settings")]
    private AudioManager audioManager;
    [SerializeField] private AudioClip collisionSound;

    private bool isCollided;

    void Awake()
    {
        // Find the Audio Manager in the scene
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            audioManager = audioObj.GetComponent<AudioManager>();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(playerTag))
        {
            // Check if the player has an active shield
            PlayerShield shield = collision.gameObject.GetComponent<PlayerShield>();

            if (shield != null && shield.isShieldActive)
            {
                // Shield is up! Bounce/destroy the taxi instead of crashing
                HandleShieldBounce();
            }
            else
            {
                // No shield active, proceed to Game Over
                TriggerGameOver();
            }
        }
    }

    private void HandleShieldBounce()
    {
        

        
        Destroy(gameObject);
    }

    public void TriggerGameOver()
    {
        if (!isCollided)
        {
            isCollided = true;

            // Play the crash sound effect
            if (audioManager != null && collisionSound != null)
            {
                audioManager.PlaySFX(collisionSound);
            }

            
            if (GameManagerScript.instance != null)
            {
                GameManagerScript.instance.gameOver();
            }
            else
            {
                Debug.LogWarning("TaxiColision: No GameManagerScript instance found in scene!");
            }

            // Configure cursor settings for the UI menu interaction
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    //  Clean up scene navigation (Handled by GameManagerScript now, but kept for safety) 
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
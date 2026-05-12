using UnityEngine;
using UnityEngine.SceneManagement;

public class TaxiColision : MonoBehaviour
{
    [Header("UI Settings")]
    public GameObject GameoverPanel;
    public string panelTag = "GameOverPanel";

    [Header("Collision Settings")]
    public string playerTag = "Player";

    [Header("Audio Settings")]
    private AudioManager audioManager;
    [SerializeField] private AudioClip collisionSound; 

    private bool isCollided;

    public GameManagerScript gameManager;

    void Awake()
    {
        
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            audioManager = audioObj.GetComponent<AudioManager>();
        }

        if (GameoverPanel == null)
            GameoverPanel = GameObject.FindGameObjectWithTag(panelTag);

        if (GameoverPanel != null)
            GameoverPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(playerTag))
        {
            TriggerGameOver();
        }
    }

    public void TriggerGameOver()
    {
        if (!isCollided && GameoverPanel != null)
        {
            isCollided = true;

           
            if (audioManager != null && collisionSound != null)
            {
                audioManager.PlaySFX(collisionSound);
            }

            GameoverPanel.SetActive(true);

            
            Time.timeScale = 0f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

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
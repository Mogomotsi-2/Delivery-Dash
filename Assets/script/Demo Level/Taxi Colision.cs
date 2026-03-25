using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI Settings")]
    public GameObject gameOverPanel;
    public string panelTag = "GameOverPanel";

    [Header("Collision Settings")]
    public string playerTag = "Player";

    private bool isCollided;

    public GameManagerScript gameManager;
    void Awake()
    {
        // Automatically find the panel by tag if you haven't dragged it in
        if (gameOverPanel == null)
            gameOverPanel = GameObject.FindGameObjectWithTag(panelTag);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        Time.timeScale = 1f; // Ensure game is unpaused at start
    }

    // This is the "Bridge" between the Taxi and the Game Over screen
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(playerTag))
        {
            Debug.Log("Player hit the Taxi!");
            TriggerGameOver();
        }
    }

    public void TriggerGameOver()
    {
        if (gameOverPanel != isCollided)
        {
            isCollided = true;
            gameManager.gameOver();
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f; // Stops all movement/physics

            // Show mouse so player can click buttons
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
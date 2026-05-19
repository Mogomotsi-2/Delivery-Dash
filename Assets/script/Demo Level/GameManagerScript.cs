using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    
    public static GameManagerScript instance;

    [Header("UI Reference")]
    public GameObject gameUI;
    public GameObject completeLevelUI;

    void Awake()
    {
       
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject); // Deletes accidental duplicates
            return;
        }

        // Clean up UI states at start
        if (completeLevelUI != null)
        {
            completeLevelUI.SetActive(false);
        }
        if (gameUI != null)
        {
            gameUI.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    
    void Start()
    {

    }

   
    void Update()
    {

    }

    public void gameOver()
    {
        if (gameUI != null)
        {
            gameUI.SetActive(true);
            Time.timeScale = 0f; 
        }
    }

    // For The Game Over UI
    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void mainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void quit()
    {
        Debug.Log("Game Quit");
        Application.Quit();
    }

    // For The Main Menu UI
    public void playGame()
    {
        SceneManager.LoadScene("Instructions");
    }

    public void DemoPlay()
    {
        SceneManager.LoadScene("Demo Level");
    }

    public void completeLevel()
    {
        if (completeLevelUI != null)
        {
            completeLevelUI.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
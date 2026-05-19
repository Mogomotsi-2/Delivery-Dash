using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
   

    public GameObject gameUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    public void gameOver()
    {
        gameUI.SetActive(true);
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

    // For The Level Complete UI
    [Header("UI Reference")]
    public GameObject completeLevelUI;

    void Awake()
    {
      
        if (completeLevelUI != null)
        {
            completeLevelUI.SetActive(false);
        }

        Time.timeScale = 1f;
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

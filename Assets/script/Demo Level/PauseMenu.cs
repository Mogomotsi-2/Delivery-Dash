using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static bool GameIsPaused = false;

    public GameObject pauseMenuUI;

    void Update()
    {
        // 1. BLOCK PAUSE MENUS IF GAME OVER OR WIN CONDITIONS ARE MET
        if (GameManagerScript.instance != null)
        {
            // If your GameManager tracks level completion or game over states directly:
            // (e.g., checking if a specific panel like gameOverPanel is active instead of the regular gameplay HUD)

            // Check if your Game Manager script has an explicit level completed state running
            // or if the underlying countdown/gameplay loop has ended negatively.

            // Assuming your GameManager uses a method or variable for your Win/Lose screen panels:
            // Let's check if the countdown is frozen or if the level timer has been killed by the finish line
            Timer levelTimer = Object.FindFirstObjectByType<Timer>();

            // If the finish line trigger has completely turned off the level timer logic, lock out pausing!
            if (levelTimer != null && !levelTimer.enabled)
            {
                return; // Exits Update early so you can't pause during the auto-drive cinematic finish
            }
        }

        // 2. STANDARD ESCAPE INPUT LISTENER
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameIsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        GameIsPaused = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;
    }

    public void LoadMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void PTACBD()
    {
        SceneManager.LoadScene("Level 2 PTA CBD");
    }

    public void JHBCBD()
    {
        SceneManager.LoadScene("Level 1 JHB CBD");
    }

    public void WARN1()
    {
        SceneManager.LoadScene("Warning Level 1");
    }

    public void WARN3()
    {
        SceneManager.LoadScene("Warning Level 3");
    }

    public void WARN4()
    {
        SceneManager.LoadScene("Warning Level 4");
    }

    public void DBNCBD()
    {
        SceneManager.LoadScene("Level 3 DBN CBD");
    }

    public void CPTCBD()
    {
        SceneManager.LoadScene("Level 4 CPT CBD");
    }

    public void THANKYOU()
    {
        SceneManager.LoadScene("Thanks for playing");
    }

    public void QuitGame()
    {
        Debug.Log("Game Quit");
        Application.Quit();
    }
}
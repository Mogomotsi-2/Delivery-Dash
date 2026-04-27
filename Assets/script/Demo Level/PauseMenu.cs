using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
   public static bool GameIsPaused = false;

    public GameObject pauseMenuUI;

    // Update is called once per frame
    void Update()
    {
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
        SceneManager.LoadScene("PTA CBD");
    }

    public void JHBCBD()
    {
        SceneManager.LoadScene("JHB CBD");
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
        SceneManager.LoadScene("DBN CBD");
    }

    public void CPTCBD()
    {
        SceneManager.LoadScene("CPT CBD");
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

using UnityEngine;


    using UnityEngine;

public class GameOverScript : MonoBehaviour
{
    public GameObject gameOverText;

    public void GameOver()
    {
        gameOverText.SetActive(true);
        Time.timeScale = 0f; // pauses the game
    }
}


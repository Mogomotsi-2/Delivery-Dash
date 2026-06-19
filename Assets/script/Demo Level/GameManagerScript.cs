using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class GameManagerScript : MonoBehaviour
{
    public static GameManagerScript instance;

    [Header("UI Reference")]
    public GameObject gameUI;
    public GameObject completeLevelUI;

    [Header("Countdown UI Display")]
    [SerializeField] private TextMeshProUGUI countdownText;

    [Header("Spawner Reference")]
    [SerializeField] private MonoBehaviour taxiSpawnerScript;

    public bool IsCountdownActive { get; private set; } = false;

    private Vector3 lastCheckpointPosition;
    private float savedTimeRemaining;
    private bool hasCheckpoint = false;
    private GameObject playerInstance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        if (completeLevelUI != null) completeLevelUI.SetActive(false);
        if (gameUI != null) gameUI.SetActive(false);

        if (countdownText != null) countdownText.gameObject.SetActive(false);

        Time.timeScale = 1f;
        FindPlayerInstance();
    }

    // Self-healing check to find the player if the reference ever drops
    private void FindPlayerInstance()
    {
        if (playerInstance == null)
        {
            playerInstance = GameObject.FindGameObjectWithTag("Player");

            // If tag is missing, look up by component script type directly
            if (playerInstance == null)
            {
                PlayerMove pm = Object.FindFirstObjectByType<PlayerMove>();
                if (pm != null) playerInstance = pm.gameObject;
            }
        }
    }

    public void UpdateCheckpoint(Vector3 newPosition, float timeAtCheckpoint)
    {
        lastCheckpointPosition = newPosition;
        savedTimeRemaining = timeAtCheckpoint;
        hasCheckpoint = true;
    }

    public void gameOver()
    {
        if (gameUI != null)
        {
            gameUI.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void restart()
    {
        FindPlayerInstance();
        if (hasCheckpoint && playerInstance != null)
        {
            StartCoroutine(RespawnSequence());
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private IEnumerator RespawnSequence()
    {
        IsCountdownActive = true;

        if (gameUI != null) gameUI.SetActive(false);

        ToggleTaxiSpawning(false);
        ClearActiveTaxis();

        // Ensure player target isn't null before modifying positions
        FindPlayerInstance();

        float currentZ = playerInstance != null ? playerInstance.transform.position.z : 0f;
        Vector3 targetRespawnPosition = new Vector3(lastCheckpointPosition.x, lastCheckpointPosition.y, currentZ);

        if (playerInstance != null)
        {
            playerInstance.transform.position = targetRespawnPosition;
        }

        Timer levelTimer = Object.FindFirstObjectByType<Timer>();
        if (levelTimer != null)
        {
            levelTimer.timeRemaining = savedTimeRemaining;
        }

        // Cache player physics components
        Rigidbody2D rb = playerInstance != null ? playerInstance.GetComponent<Rigidbody2D>() : null;
        PlayerMove moveScript = playerInstance != null ? playerInstance.GetComponent<PlayerMove>() : null;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        // Turn OFF driving input handling safely during countdown frames
        if (moveScript != null) moveScript.enabled = false;

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(true);
        }

        // Countdown sequence loops
        if (countdownText != null) countdownText.text = "GET READY...\n3";
        ClearActiveTaxis();
        yield return new WaitForSeconds(1f);

        if (countdownText != null) countdownText.text = "2";
        ClearActiveTaxis();
        yield return new WaitForSeconds(1f);

        if (countdownText != null) countdownText.text = "1";
        ClearActiveTaxis();
        yield return new WaitForSeconds(1f);

        if (countdownText != null) countdownText.text = "GO!";

        // CRITICAL RECOVERY: Turn off internal global block flag BEFORE turning movement on
        IsCountdownActive = false;

        // Force reactivate player movement input mechanics
        if (moveScript != null)
        {
            moveScript.enabled = true;
            moveScript.TriggerRespawnShield(); // Wake up shield parameters safely
            Debug.Log("GameManager: Successfully enabled PlayerMove script!");
        }
        else
        {
            Debug.LogError("GameManager: Could not find PlayerMove component on the player object!");
        }

        ToggleTaxiSpawning(true);

        yield return new WaitForSeconds(0.5f);
        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(false);
        }
    }

    private void ClearActiveTaxis()
    {
        GameObject[] activeTaxis = GameObject.FindGameObjectsWithTag("Taxi");

        foreach (GameObject taxi in activeTaxis)
        {
            if (taxi.name.Contains("(Clone)"))
            {
                Destroy(taxi);
            }
            else if (taxi.name != "Taxi01_0" && taxi.transform.parent != null)
            {
                Destroy(taxi);
            }
        }
    }

    private void ToggleTaxiSpawning(bool shouldSpawn)
    {
        if (taxiSpawnerScript != null)
        {
            taxiSpawnerScript.enabled = shouldSpawn;

            if (shouldSpawn)
            {
                taxiSpawnerScript.Invoke("Start", 0f);
            }
        }
    }

    public void mainMenu() { SceneManager.LoadScene("MainMenu"); }
    public void quit() { Debug.Log("Game Quit"); Application.Quit(); }
    public void playGame() { SceneManager.LoadScene("Instructions"); }
    public void DemoPlay() { SceneManager.LoadScene("Level 0 Demo Level"); }

    public void completeLevel()
    {
        if (completeLevelUI != null)
        {
            completeLevelUI.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
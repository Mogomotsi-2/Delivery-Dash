using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManagerScript : MonoBehaviour
{
    public static GameManagerScript instance;

    [Header("UI Reference")]
    public GameObject gameUI;
    public GameObject completeLevelUI;

    [Header("Spawner Reference")]
    [SerializeField] private MonoBehaviour taxiSpawnerScript;

    // --- NEW: COUNTDOWN STATE TRACKER ---
    public bool IsCountdownActive { get; private set; } = false;

    // --- CHECKPOINT SYSTEM VARIABLES ---
    private Vector3 lastCheckpointPosition;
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

        if (completeLevelUI != null) completeLevelUI.SetActive(false);
        if (gameUI != null) gameUI.SetActive(false);

        Time.timeScale = 1f;
        playerInstance = GameObject.FindGameObjectWithTag("Player");
    }

    void Start()
    {
    }

    void Update()
    {
    }

    public void UpdateCheckpoint(Vector3 newPosition)
    {
        lastCheckpointPosition = newPosition;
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
        // 1. Turn on the countdown block so taxis freeze instantly
        IsCountdownActive = true;

        if (gameUI != null) gameUI.SetActive(false);

        // 2. Clear out old clones
        ClearActiveTaxis();

        // 3. Pause the taxi spawner script
        ToggleTaxiSpawning(false);

        // 4. Teleport the player car and clear its physical forces
        playerInstance.transform.position = lastCheckpointPosition;
        Rigidbody2D rb = playerInstance.GetComponent<Rigidbody2D>();
        PlayerMove moveScript = playerInstance.GetComponent<PlayerMove>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        if (moveScript != null) moveScript.enabled = false;

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 5. Preparation countdown (3 Seconds)
        Debug.Log("Get Ready... 3");
        yield return new WaitForSeconds(1f);
        Debug.Log("2");
        yield return new WaitForSeconds(1f);
        Debug.Log("1");
        yield return new WaitForSeconds(1f);
        Debug.Log("GO!");

        // 6. Countdown complete! Turn everything back on safely
        IsCountdownActive = false;

        if (moveScript != null) moveScript.enabled = true;
        ToggleTaxiSpawning(true);

        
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
            else
            {
                Debug.Log("GameManager: Protected master scene layout object: " + taxi.name);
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
        else
        {
            Debug.LogError("GameManager: Please drag your Spawner component into the Taxi Spawner Script slot in the Inspector!");
        }
    }

    public void mainMenu() { SceneManager.LoadScene("MainMenu"); }
    public void quit() { Debug.Log("Game Quit"); Application.Quit(); }
    public void playGame() { SceneManager.LoadScene("Instructions"); }
    public void DemoPlay() { SceneManager.LoadScene("Demo Level"); }

    public void completeLevel()
    {
        if (completeLevelUI != null)
        {
            completeLevelUI.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class GameManagerScript : MonoBehaviour
{
    public static GameManagerScript instance;

    [Header("UI Reference")]
    [SerializeField] private GameObject gameUI;
    [SerializeField] private GameObject completeLevelUI;

    [Header("Countdown UI Display")]
    [SerializeField] private TextMeshProUGUI countdownText;

    [Header("Spawner Reference")]
    [SerializeField] private MonoBehaviour taxiSpawnerScript;

    // Global gate that other scripts can read to pause input/motion during countdown.
    public bool IsCountdownActive { get; private set; } = false;

    // Checkpoint data
    private Vector3 lastCheckpointPosition;
    private float savedTimeRemaining;
    private bool hasCheckpoint = false;

    // Cached player
    private GameObject playerInstance;

    // -------------------- LIFECYCLE --------------------

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // persist so checkpoint state survives reloads
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void OnEnable()
    {
        // Re-hook sceneLoaded to refresh player cache after scene changes
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        SafeSetActive(completeLevelUI, false);
        SafeSetActive(gameUI, false);
        if (countdownText != null) countdownText.gameObject.SetActive(false);

        Time.timeScale = 1f;
        FindPlayerInstance();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // After a scene load, refresh the cached player reference.
        StartCoroutine(RefindPlayerNextFrame());
    }

    private IEnumerator RefindPlayerNextFrame()
    {
        // Wait a frame so spawned objects in Start() of other scripts can appear.
        yield return null;
        FindPlayerInstance();
    }

    // -------------------- PLAYER LOOKUP --------------------

    private void FindPlayerInstance()
    {
        if (playerInstance != null) return;

        // 1) Try by tag
        GameObject tagged = GameObject.FindGameObjectWithTag("Player");
        if (tagged != null)
        {
            playerInstance = tagged;
            return;
        }

        // 2) Fallback by component type
        PlayerMove pm = Object.FindFirstObjectByType<PlayerMove>();
        if (pm != null)
        {
            playerInstance = pm.gameObject;
        }
    }

    // -------------------- CHECKPOINT API --------------------

    public void UpdateCheckpoint(Vector3 newPosition, float timeAtCheckpoint)
    {
        lastCheckpointPosition = newPosition;
        savedTimeRemaining = timeAtCheckpoint;
        hasCheckpoint = true;

        Debug.Log($"Checkpoint set at {lastCheckpointPosition} (time={savedTimeRemaining:0.00})");
    }

    // -------------------- GAME OVER / RESTART --------------------

    public void gameOver()
    {
        SafeSetActive(gameUI, true);
        Time.timeScale = 0f;
    }

    public void restart()
    {
        FindPlayerInstance();
        Debug.Log($"Restart pressed. hasCheckpoint={hasCheckpoint}, playerFound={(playerInstance != null)}");

        if (hasCheckpoint && playerInstance != null)
        {
            StartCoroutine(RespawnSequence());
        }
        else
        {
            // Fallback: full scene reload (no checkpoint recorded)
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // -------------------- RESPAWN SEQUENCE --------------------

    private IEnumerator RespawnSequence()
    {
        // Ensure we have a player; wait briefly if spawned late.
        float wait = 0f;
        while (playerInstance == null && wait < 1f)
        {
            FindPlayerInstance();
            wait += Time.unscaledDeltaTime;
            yield return null;
        }

        if (playerInstance == null)
        {
            Debug.LogError("Respawn failed: No player found. Reloading scene.");
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            yield break;
        }

        IsCountdownActive = true;

        // Hide UI and pause spawners during respawn
        SafeSetActive(gameUI, false);
        ToggleTaxiSpawning(false);
        ClearActiveTaxis();

        // Place player at checkpoint (preserve Z)
        float currentZ = playerInstance.transform.position.z;
        Vector3 targetRespawnPosition = new Vector3(lastCheckpointPosition.x, lastCheckpointPosition.y, currentZ);
        playerInstance.transform.position = targetRespawnPosition;
        Debug.Log($"Respawning player at {playerInstance.transform.position}");

        // Restore timer if present
        Timer levelTimer = Object.FindFirstObjectByType<Timer>();
        if (levelTimer != null)
        {
            levelTimer.timeRemaining = savedTimeRemaining;
        }

        // Zero physics and temporarily disable input handling
        Rigidbody2D rb = playerInstance.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = true;
        }

        PlayerMove moveScript = playerInstance.GetComponent<PlayerMove>();
        if (moveScript != null) moveScript.enabled = false;

        // Ensure game time is running for countdown; use unscaled waits anyway
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (countdownText != null) countdownText.gameObject.SetActive(true);

        // 3-2-1 GO! using realtime so timescale changes won't break it
        if (countdownText != null) countdownText.text = "GET READY...\n3";
        ClearActiveTaxis();
        yield return new WaitForSecondsRealtime(1f);

        if (countdownText != null) countdownText.text = "2";
        ClearActiveTaxis();
        yield return new WaitForSecondsRealtime(1f);

        if (countdownText != null) countdownText.text = "1";
        ClearActiveTaxis();
        yield return new WaitForSecondsRealtime(1f);

        if (countdownText != null) countdownText.text = "GO!";

        // Release the global block before input is re-enabled
        IsCountdownActive = false;

        // Re-enable movement and apply respawn shield
        if (moveScript != null)
        {
            moveScript.enabled = true;
            moveScript.TriggerRespawnShield();
            Debug.Log("GameManager: PlayerMove re-enabled.");
        }
        else
        {
            Debug.LogWarning("GameManager: PlayerMove missing on player during respawn.");
        }

        ToggleTaxiSpawning(true);

        yield return new WaitForSecondsRealtime(0.5f);
        if (countdownText != null) countdownText.gameObject.SetActive(false);
    }

    // -------------------- TAXI UTILS --------------------

    private void ClearActiveTaxis()
    {
        GameObject[] activeTaxis = GameObject.FindGameObjectsWithTag("Taxi");
        foreach (GameObject taxi in activeTaxis)
        {
            // Keep base scene taxi if needed; remove spawned clones/children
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
        if (taxiSpawnerScript == null) return;

        taxiSpawnerScript.enabled = shouldSpawn;

        // If your spawner requires a manual kick, you can expose a public method on it
        // and call via interface instead of Invoke. Keeping Invoke for parity with your code.
        if (shouldSpawn)
        {
            taxiSpawnerScript.Invoke("Start", 0f);
        }
    }

    // -------------------- NAV UTILS --------------------

    public void mainMenu() { SceneManager.LoadScene("MainMenu"); }
    public void quit() { Debug.Log("Game Quit"); Application.Quit(); }
    public void playGame() { SceneManager.LoadScene("Instructions"); }
    public void DemoPlay() { SceneManager.LoadScene("Demo Level"); }

    public void completeLevel()
    {
        SafeSetActive(completeLevelUI, true);
        Time.timeScale = 0f;
    }

    // -------------------- HELPERS --------------------

    private static void SafeSetActive(GameObject go, bool active)
    {
        if (go != null) go.SetActive(active);
    }
}

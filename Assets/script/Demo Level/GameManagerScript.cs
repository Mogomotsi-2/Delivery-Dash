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

    private void FindPlayerInstance()
    {
        if (playerInstance == null)
        {
            playerInstance = GameObject.FindGameObjectWithTag("Player");

            if (playerInstance == null)
            {
                PlayerMove pm = Object.FindFirstObjectByType<PlayerMove>();
                if (pm != null) playerInstance = pm.gameObject;
            }
        }

        // Always log what we found so you can verify in Console
        if (playerInstance != null)
            Debug.Log($"[GameManager] Player found: {playerInstance.name}");
        else
            Debug.LogError("[GameManager] Player NOT found! Check the 'Player' tag is assigned in the Inspector.");
    }

    public void UpdateCheckpoint(Vector3 newPosition, float timeAtCheckpoint)
    {
        lastCheckpointPosition = newPosition;
        savedTimeRemaining = timeAtCheckpoint;
        hasCheckpoint = true;
        Debug.Log($"[GameManager] Checkpoint saved at {newPosition}, time={timeAtCheckpoint}");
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
        // Always re-search for the player on restart in case the reference dropped
        playerInstance = null;
        FindPlayerInstance();

        Debug.Log($"[GameManager] restart() called. hasCheckpoint={hasCheckpoint}, playerInstance={playerInstance}");

        if (hasCheckpoint && playerInstance != null)
        {
            Debug.Log("[GameManager] Checkpoint exists — starting RespawnSequence.");
            StartCoroutine(RespawnSequence());
        }
        else
        {
            // Log why we're falling through to a full reload
            if (!hasCheckpoint)
                Debug.LogWarning("[GameManager] No checkpoint registered yet — reloading scene. Did the player pass through a Checkpoint trigger?");
            if (playerInstance == null)
                Debug.LogError("[GameManager] Player instance is null — cannot respawn. Check the Player tag.");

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

        // Re-find player in case something changed
        FindPlayerInstance();

        // --- POSITION RESET ---
        float currentZ = playerInstance != null ? playerInstance.transform.position.z : 0f;
        Vector3 targetRespawnPosition = new Vector3(
            lastCheckpointPosition.x,
            lastCheckpointPosition.y,
            currentZ
        );

        if (playerInstance != null)
        {
            playerInstance.transform.position = targetRespawnPosition;
            Debug.Log($"[GameManager] Player repositioned to checkpoint: {targetRespawnPosition}");
        }

        // --- TIMER RESET ---
        Timer levelTimer = Object.FindFirstObjectByType<Timer>();
        if (levelTimer != null)
            levelTimer.timeRemaining = savedTimeRemaining;

        // --- CACHE COMPONENTS ---
        Rigidbody2D rb = playerInstance != null ? playerInstance.GetComponent<Rigidbody2D>() : null;
        PlayerMove moveScript = playerInstance != null ? playerInstance.GetComponent<PlayerMove>() : null;

        // --- FIX 1: Re-enable physics ---
        // Die() sets body.simulated = false to freeze the corpse.
        // Without this the player stays ghosted out of the physics world
        // and falls straight through the ground on respawn.
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = true;
            Debug.Log("[GameManager] Rigidbody2D re-simulated.");
        }
        else
        {
            Debug.LogError("[GameManager] No Rigidbody2D found on player!");
        }

        // --- FIX 2: Reset player state out of Dead ---
        // Die() sets currentState = Dead. Every branch of Update() returns
        // immediately when Dead, so movement never runs without this reset.
        if (moveScript != null)
        {
            moveScript.currentState = PlayerMove.PlayerState.Driving;
            Debug.Log("[GameManager] PlayerState reset to Driving.");
        }
        else
        {
            Debug.LogError("[GameManager] No PlayerMove script found on player!");
        }

        // Disable input during the countdown
        if (moveScript != null) moveScript.enabled = false;

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // --- COUNTDOWN ---
        if (countdownText != null) countdownText.gameObject.SetActive(true);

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

        // Unblock movement BEFORE re-enabling the script
        IsCountdownActive = false;

        // --- RE-ENABLE MOVEMENT ---
        if (moveScript != null)
        {
            moveScript.enabled = true;
            moveScript.TriggerRespawnShield();
            Debug.Log("[GameManager] PlayerMove re-enabled with respawn shield.");
        }
        else
        {
            Debug.LogError("[GameManager] Could not re-enable PlayerMove — script reference is null!");
        }

        ToggleTaxiSpawning(true);

        yield return new WaitForSeconds(0.5f);
        if (countdownText != null)
            countdownText.gameObject.SetActive(false);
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
                taxiSpawnerScript.Invoke("Start", 0f);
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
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

    public bool IsCountdownActive { get; private set; } = false;

    private Vector3 lastCheckpointPosition;
    private float savedTimeRemaining;
    private bool hasCheckpoint = false;

    private GameObject playerInstance;

    // -------------------- LIFECYCLE --------------------

    private void Awake()
    {
        if (instance == null) instance = this;
        else { Destroy(gameObject); return; }
    }

    private void Start()
    {
        SafeSetActive(completeLevelUI, false);
        SafeSetActive(gameUI, false);
        if (countdownText != null) countdownText.gameObject.SetActive(false);

        Time.timeScale = 1f;
        FindPlayerInstance();
    }

    // -------------------- PLAYER LOOKUP --------------------

    private void FindPlayerInstance()
    {
        if (playerInstance != null) return;

        GameObject byTag = GameObject.FindGameObjectWithTag("Player");
        if (byTag != null) { playerInstance = byTag; return; }

        PlayerMove pm = Object.FindFirstObjectByType<PlayerMove>();
        if (pm != null) playerInstance = pm.gameObject;
    }

    // -------------------- CHECKPOINT API --------------------

    public void UpdateCheckpoint(Vector3 newPosition, float timeAtCheckpoint)
    {
        lastCheckpointPosition = newPosition;
        savedTimeRemaining = timeAtCheckpoint;
        hasCheckpoint = true;
        Debug.Log($"[Checkpoint] Set at {lastCheckpointPosition} (time={savedTimeRemaining:0.00})");
    }

    // -------------------- GAME OVER / RESTART --------------------

    public void gameOver()
    {
        SafeSetActive(gameUI, true);
        Time.timeScale = 0f;
    }

    public void restart()
    {
        // Always refresh before branching
        playerInstance = null;
        FindPlayerInstance();

        Debug.Log($"[Restart] hasCheckpoint={hasCheckpoint}, lastCP={lastCheckpointPosition}, player={(playerInstance != null ? playerInstance.name : "null")}");

        if (hasCheckpoint && playerInstance != null)
            StartCoroutine(RespawnSequence());
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // -------------------- RESPAWN SEQUENCE --------------------

    private IEnumerator RespawnSequence()
    {
        // Wait up to 1s for player in case of late spawn
        float t = 0f;
        while (playerInstance == null && t < 1f)
        {
            FindPlayerInstance();
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        if (playerInstance == null)
        {
            Debug.LogError("[Respawn] No player found — reloading scene.");
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            yield break;
        }

        IsCountdownActive = true;

        SafeSetActive(gameUI, false);
        ToggleTaxiSpawning(false);
        ClearActiveTaxis();

        // Unparent in case this scene parents the player under a moving object
        playerInstance.transform.SetParent(null, true);

        float z = playerInstance.transform.position.z;
        Vector3 target = new Vector3(lastCheckpointPosition.x, lastCheckpointPosition.y, z);

        // First placement
        playerInstance.transform.position = target;
        Debug.Log($"[Respawn] Placed at {playerInstance.transform.position}");

        // Restore timer
        Timer levelTimer = Object.FindFirstObjectByType<Timer>();
        if (levelTimer != null) levelTimer.timeRemaining = savedTimeRemaining;

        // Physics reset
        Rigidbody2D rb = playerInstance.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = true;
        }

        // Disable input during countdown
        PlayerMove move = playerInstance.GetComponent<PlayerMove>();
        if (move != null) move.enabled = false;

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (countdownText != null) countdownText.gameObject.SetActive(true);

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

        // Re-apply position one frame later to beat any Start() scripts that reposition
        yield return null;
        if (playerInstance != null)
        {
            playerInstance.transform.position = target;
            if (rb != null) { rb.linearVelocity = Vector2.zero; rb.angularVelocity = 0f; }
            Debug.Log($"[Respawn] Re-applied position: {playerInstance.transform.position}");
        }

        IsCountdownActive = false;

        if (move != null)
        {
            move.enabled = true;
            move.TriggerRespawnShield();
            Debug.Log("[Respawn] PlayerMove re-enabled.");
        }
        else
        {
            Debug.LogWarning("[Respawn] PlayerMove missing on player.");
        }

        ToggleTaxiSpawning(true);

        yield return new WaitForSecondsRealtime(0.5f);
        if (countdownText != null) countdownText.gameObject.SetActive(false);
    }

    // -------------------- TAXI UTILS --------------------

    private void ClearActiveTaxis()
    {
        GameObject[] activeTaxis = GameObject.FindGameObjectsWithTag("Taxi");
        foreach (var taxi in activeTaxis)
        {
            if (taxi.name.Contains("(Clone)")) Destroy(taxi);
            else if (taxi.name != "Taxi01_0" && taxi.transform.parent != null) Destroy(taxi);
        }
    }

    private void ToggleTaxiSpawning(bool shouldSpawn)
    {
        if (taxiSpawnerScript == null) return;
        taxiSpawnerScript.enabled = shouldSpawn;
        if (shouldSpawn) taxiSpawnerScript.Invoke("Start", 0f);
    }

    // -------------------- NAV UTILS --------------------

    public void mainMenu() { SceneManager.LoadScene("MainMenu"); }
    public void quit() { Debug.Log("Game Quit"); Application.Quit(); }
    public void playGame() { SceneManager.LoadScene("Instructions"); }
    public void DemoPlay() { SceneManager.LoadScene("Level 0 Demo Level"); }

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

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // REQUIRED for reloading the level from the beginning

public class Timer : MonoBehaviour
{
    public float timeRemaining = 60.0f;
    public Text timerText;
    private bool timerIsRunning = false;

    [Header("Audio Settings")]
    private AudioManager audioManager;
    [SerializeField] private AudioClip countdownTickSound;

    [Tooltip("When to start the ticking (seconds left)")]
    [SerializeField] private float countdownTriggerTime = 10f;

    [Tooltip("When to stop the ticking (seconds left)")]
    [SerializeField] private float countdownStopTime = 0f;

    private float nextTickTime;

    private void Awake()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            audioManager = audioObj.GetComponent<AudioManager>();
        }
    }

    private void Start()
    {
        timerIsRunning = true;
        nextTickTime = countdownTriggerTime;
    }

    void Update()
    {
        if (timerIsRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                DisplayTime(timeRemaining);

                if (timeRemaining <= countdownTriggerTime && timeRemaining > countdownStopTime)
                {
                    if (timeRemaining <= nextTickTime)
                    {
                        PlayTickSFX();
                        nextTickTime -= 1f;
                    }
                }
            }
            else
            {
                // --- TIMER EXPIRED LOGIC ---
                timeRemaining = 0;
                timerIsRunning = false;
                DisplayTime(0);

                // Executes the clean level restart sequence
                TriggerTimeOutGameOver();
            }
        }
    }

    // --- NEW: PUBLIC METHOD TO FREEZE THE CLOCK FOR CUTSCENES ---
    public void StopTimer()
    {
        timerIsRunning = false;
        Debug.Log($"Timer explicitly stopped via external script trigger. Saved at: {timeRemaining}s");
    }

    void PlayTickSFX()
    {
        if (audioManager != null && countdownTickSound != null)
        {
            audioManager.PlaySFX(countdownTickSound);
        }
    }

    void TriggerTimeOutGameOver()
    {
        Debug.Log("Timer ran out! Instantly reloading the level from the beginning.");

        // Clean up UI Cursor states before the screen switches
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // FIXED: Grabs the name of whatever level you are currently playing, and reloads it clean
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    void DisplayTime(float timeToDisplay)
    {
        float displayValue = Mathf.Max(0, timeToDisplay);
        float minutes = Mathf.FloorToInt(displayValue / 60);
        float seconds = Mathf.FloorToInt(displayValue % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
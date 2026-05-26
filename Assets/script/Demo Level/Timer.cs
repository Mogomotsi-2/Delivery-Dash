using UnityEngine;
using UnityEngine.UI;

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

                // Sound only plays if time is BETWEEN the trigger and the stop time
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

                // UPDATED: Skip fading completely and execute a fast Game Over screen
                TriggerTimeOutGameOver();
            }
        }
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
        Debug.Log("Timer ran out! Instantly switching to Game Over.");

        if (GameManagerScript.instance != null)
        {
            GameManagerScript.instance.gameOver();
        }
        else
        {
            Debug.LogWarning("Timer: No GameManagerScript instance found in the scene!");
        }

        // Configure cursor settings so the user can easily select the menu options
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void DisplayTime(float timeToDisplay)
    {
        float displayValue = Mathf.Max(0, timeToDisplay);
        float minutes = Mathf.FloorToInt(displayValue / 60);
        float seconds = Mathf.FloorToInt(displayValue % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
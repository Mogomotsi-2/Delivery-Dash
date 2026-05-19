using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public float timeRemaining = 60.0f;
    public Text timerText;
    private bool timerIsRunning = false;

    [Header("Game Over Settings")]
    public Image blackOverlay;
    public float fadeSpeed = 2f;
    [Range(0f, 1f)]
    [SerializeField] private float maxOpacity = 1f;

    [Header("Audio Settings")]
    private AudioManager audioManager;
    [SerializeField] private AudioClip countdownTickSound;

    [Tooltip("When to start the ticking (seconds left)")]
    [SerializeField] private float countdownTriggerTime = 10f;

    [Tooltip("When to stop the ticking (seconds left)")]
    [SerializeField] private float countdownStopTime = 0f;

    private float nextTickTime;
    private bool isFading = false;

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

        if (blackOverlay != null)
        {
            Color c = blackOverlay.color;
            c.a = 0;
            blackOverlay.color = c;
        }
    }

    void Update()
    {
        if (timerIsRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                DisplayTime(timeRemaining);

                // --- REFINED TICK LOGIC ---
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
                timeRemaining = 0;
                timerIsRunning = false;
                DisplayTime(0);
                isFading = true;
            }
        }

        if (isFading && blackOverlay != null)
        {
            FadeToBlack();
        }
    }

    void PlayTickSFX()
    {
        if (audioManager != null && countdownTickSound != null)
        {
            audioManager.PlaySFX(countdownTickSound);
        }
    }

    void FadeToBlack()
    {
        Color c = blackOverlay.color;
        c.a = Mathf.MoveTowards(c.a, maxOpacity, fadeSpeed * Time.deltaTime);
        blackOverlay.color = c;

        if (c.a >= maxOpacity)
        {
            isFading = false;
        }
    }

    void DisplayTime(float timeToDisplay)
    {
        float displayValue = Mathf.Max(0, timeToDisplay);
        float minutes = Mathf.FloorToInt(displayValue / 60);
        float seconds = Mathf.FloorToInt(displayValue % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
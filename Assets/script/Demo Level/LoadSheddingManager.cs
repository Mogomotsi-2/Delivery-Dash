using UnityEngine;
using UnityEngine.UI; // Required for standard legacy UI Text
using System.Collections;

public class LoadSheddingManager : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Drag your black semi-transparent GameObject panel here!")]
    [SerializeField] private GameObject blackoutPanel;

    [Tooltip("Drag your standard UI Text component here!")]
    [SerializeField] private Text warningText;

    [Header("Timing Configurations (Seconds)")]
    [SerializeField] private float minTimeBetweenEvents = 15f;
    [SerializeField] private float maxTimeBetweenEvents = 45f;
    [SerializeField] private float minBlackoutDuration = 3f;
    [SerializeField] private float maxBlackoutDuration = 7f;

    [Tooltip("How many seconds the warning flashes before load shedding starts.")]
    [SerializeField] private float warningDuration = 5f;

    [Tooltip("How fast the text bleeps/blinks. Lower = faster flashing (e.g., 0.25 means it toggles every quarter second).")]
    [SerializeField] private float flashInterval = 0.3f;

    [Header("Fade Settings (Optional CanvasGroup)")]
    [Tooltip("If your panel has a CanvasGroup component, this enables smooth fading.")]
    [SerializeField] private bool useSmoothFade = true;
    [SerializeField] private float fadeSpeed = 2f;

    private CanvasGroup panelCanvasGroup;
    private bool isSheddingActive = false;

    void Start()
    {
        // Setup the blackout panel safely
        if (blackoutPanel != null)
        {
            if (useSmoothFade)
            {
                panelCanvasGroup = blackoutPanel.GetComponent<CanvasGroup>();
                if (panelCanvasGroup == null)
                {
                    panelCanvasGroup = blackoutPanel.AddComponent<CanvasGroup>();
                }
                panelCanvasGroup.alpha = 0f;
            }
            blackoutPanel.SetActive(false);
        }

        // Hide warning text at start
        if (warningText != null)
        {
            warningText.gameObject.SetActive(false);
        }

        // Kick off the infinite background loop
        StartCoroutine(LoadSheddingLoop());
    }

    private IEnumerator LoadSheddingLoop()
    {
        while (true)
        {
            // 1. Wait for a random time interval between events
            float randomWait = Random.Range(minTimeBetweenEvents, maxTimeBetweenEvents);
            yield return new WaitForSeconds(randomWait);

            // Guard check: Don't run warnings or events if game is paused or in countdown
            if (Time.timeScale > 0f && GameManagerScript.instance != null && !GameManagerScript.instance.IsCountdownActive)
            {
                // 2. Run the warning flashing countdown phase
                yield return StartCoroutine(RunWarningCountdown());

                // 3. Double check game state again before killing the lights
                if (Time.timeScale > 0f)
                {
                    yield return StartCoroutine(TriggerBlackoutSequence());
                }
            }
        }
    }

    private IEnumerator RunWarningCountdown()
    {
        if (warningText == null) yield break;

        warningText.gameObject.SetActive(true);
        float timeRemaining = warningDuration;
        float flashTimer = 0f;

        // Loop dynamic updates down to zero
        while (timeRemaining > 0f)
        {
            // Update Text content cleanly
            warningText.text = $"WARNING: LOAD SHEDDING IN {Mathf.CeilToInt(timeRemaining)}s";

            // Handle the flashing/bleeping logic here
            flashTimer += Time.deltaTime;
            if (flashTimer >= flashInterval)
            {
                // Toggle the visible tracking state of the text component
                warningText.enabled = !warningText.enabled;
                flashTimer = 0f;
            }

            timeRemaining -= Time.deltaTime;
            yield return null;
        }

        // Clean up text properties when exiting the countdown phase
        warningText.gameObject.SetActive(false);
        warningText.enabled = true;
    }

    private IEnumerator TriggerBlackoutSequence()
    {
        isSheddingActive = true;
        blackoutPanel.SetActive(true);
        Debug.Log("Eskom: Grid collapse! Load Shedding active.");

        // Fade IN the black overlay
        if (useSmoothFade && panelCanvasGroup != null)
        {
            while (panelCanvasGroup.alpha < 1f)
            {
                panelCanvasGroup.alpha += Time.deltaTime * fadeSpeed;
                yield return null;
            }
        }

        // Keep the lights out for a random duration
        float blackoutDuration = Random.Range(minBlackoutDuration, maxBlackoutDuration);
        yield return new WaitForSeconds(blackoutDuration);

        // Fade OUT the black overlay
        if (useSmoothFade && panelCanvasGroup != null)
        {
            while (panelCanvasGroup.alpha > 0f)
            {
                panelCanvasGroup.alpha -= Time.deltaTime * fadeSpeed;
                yield return null;
            }
        }

        blackoutPanel.SetActive(false);
        isSheddingActive = false;
        Debug.Log("Eskom: Power restored... for now.");
    }
}
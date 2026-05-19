using UnityEngine;
using System.Collections;

public class StartLaunch : MonoBehaviour
{
    [Header("Garage Settings")]
    [SerializeField] private Animator garageAnimator;
    [SerializeField] private string openTriggerName = "Open";
    [SerializeField] private float timeForDoorToOpen = 3.5f; // Updated based on your animation clip

    [Header("Launch Settings")]
    [SerializeField] private float launchForceUp = 25f;
    [SerializeField] private float launchForceForward = 15f;

    // NEW: Simulated Z-Depth force
    [SerializeField] private float launchForceZ = -2f;
    [SerializeField] private float zTransitionSpeed = 5f;

    [SerializeField] private float delayAfterDoorOpens = 0.2f;
    [SerializeField] private float lockControlDuration = 0.5f;

    [Header("Player Settings")]
    [SerializeField] private string playerTag = "Player";

    private AudioManager audioManager;
    [SerializeField] private AudioClip launchSound;

    void Awake()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null) audioManager = audioObj.GetComponent<AudioManager>();
    }

    void Start()
    {
        StartCoroutine(ExecuteFullIntroSequence());
    }

    private IEnumerator ExecuteFullIntroSequence()
    {
        GameObject player = GameObject.FindGameObjectWithTag(playerTag);
        if (player == null) yield break;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        PlayerMove moveScript = player.GetComponent<PlayerMove>();

        // 1. FREEZE PHYSICS
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
        }
        if (moveScript != null) moveScript.enabled = false;

        // 2. ANIMATION
        if (garageAnimator != null) garageAnimator.SetTrigger(openTriggerName);
        yield return new WaitForSeconds(timeForDoorToOpen);
        yield return new WaitForSeconds(delayAfterDoorOpens);

        // 3. ENABLE PHYSICS & LAUNCH
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;

            if (audioManager != null && launchSound != null)
                audioManager.PlaySFX(launchSound);

            // Apply X and Y forces via Rigidbody
            Vector2 launchDirection = new Vector2(launchForceForward, launchForceUp);
            rb.AddForce(launchDirection, ForceMode2D.Impulse);

            // Start the Z-Depth transition simultaneously
            StartCoroutine(SimulateZDepth(player.transform));

            yield return new WaitForSeconds(lockControlDuration);
            if (moveScript != null) moveScript.enabled = true;
        }
    }

    // --- THE Z-CONTROLLER LOGIC ---
    private IEnumerator SimulateZDepth(Transform playerTransform)
    {
        float targetZ = playerTransform.position.z + launchForceZ;
        float elapsed = 0;
        float duration = lockControlDuration; // Sync Z-move with the lock duration

        Vector3 startPos = playerTransform.position;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            // We only modify the Z, allowing Rigidbody to handle X and Y
            float newZ = Mathf.Lerp(startPos.z, targetZ, elapsed / duration);
            playerTransform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, newZ);

            yield return null;
        }
    }
}
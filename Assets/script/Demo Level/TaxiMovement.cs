using Unity.VisualScripting;
using UnityEngine;

public class TaxiMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float driveSpeed = 15f;
    public float stopDuration = 2f;

    [Header("Random Stop Settings")]
    public float minDriveTime = 2f;
    public float maxDriveTime = 5f;

    [Header("Horn Settings")]
    [SerializeField] private AudioClip hornSound;
    [SerializeField] private float honkDistance = 10f;
    [SerializeField] private float honkCooldown = 3f;

    [Range(0f, 1f)][SerializeField] private float hornVolume = 0.5f;

    [Header("Components")]
    [SerializeField] private Animator animator;

    private float nextHonkTime;
    private Transform playerTransform;
    private AudioManager audioManager;
    private Rigidbody2D rb;
    private bool isStopping = false;
    private float timer;

    // STATIC SWITCH: Shared across EVERY taxi in the scene to track post-launch spawning
    private static bool hasFirstTaxiSpawnedPostLaunch = false;

    void Awake()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null) audioManager = audioObj.GetComponent<AudioManager>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        timer = Random.Range(minDriveTime, maxDriveTime);

        // Check if the player has already launched AND the countdown is completely over
        if (GameManagerScript.instance != null && !GameManagerScript.instance.IsCountdownActive)
        {
            // If this is the first taxi to spawn after launch, flip the global switch!
            if (!hasFirstTaxiSpawnedPostLaunch)
            {
                hasFirstTaxiSpawnedPostLaunch = true;
            }

            // Honk normally since the game is in full swing
            PlayHorn();
        }

        // Put the standard proximity honker on its initial cooldown layout
        nextHonkTime = Time.time + honkCooldown;
    }

    void Update()
    {
        // If the countdown is running, hold everything and stay dead silent
        if (GameManagerScript.instance != null && GameManagerScript.instance.IsCountdownActive)
        {
            return;
        }

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            isStopping = !isStopping;
            timer = isStopping ? stopDuration : Random.Range(minDriveTime, maxDriveTime);
        }

        // Continuous proximity-based honking loop (Only triggers if the first spawn has occurred)
        if (playerTransform != null && Time.time >= nextHonkTime && hasFirstTaxiSpawnedPostLaunch)
        {
            float distance = Vector2.Distance(transform.position, playerTransform.position);

            if (distance <= honkDistance)
            {
                PlayHorn();
                nextHonkTime = Time.time + honkCooldown;
            }
        }
    }

    void PlayHorn()
    {
        if (audioManager != null && hornSound != null)
        {
            audioManager.PlaySFX(hornSound, hornVolume);
        }
    }

    void FixedUpdate()
    {
        // 1. CHECKPOINT TIMEOUT FREEZE:
        if (GameManagerScript.instance != null && GameManagerScript.instance.IsCountdownActive)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

            if (animator != null && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null)
            {
                animator.SetBool("isMoving", false);
            }
            return;
        }

        // 2. Standard AI Driving Vector Calculation
        if (!isStopping)
        {
            rb.linearVelocity = new Vector2(driveSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }

        // 3. Dynamic Animation State Pipeline Update
        if (animator != null && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null)
        {
            if (rb.linearVelocity.magnitude > 0.01f)
            {
                animator.SetBool("isMoving", true);
            }
            else
            {
                animator.SetBool("isMoving", false);
            }
        }
    }

    // Optional Safety Cleanup: Resets the static state when the level reloads or changes
    private void OnDestroy()
    {
        // If there are no taxis left on screen, reset the switch for the next run sequence
        if (Object.FindFirstObjectByType<TaxiMovement>() == null)
        {
            hasFirstTaxiSpawnedPostLaunch = false;
        }
    }
}
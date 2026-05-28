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
    }

    void Update()
    {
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

        if (playerTransform != null && Time.time >= nextHonkTime)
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

            // BULLETPROOF CHECK: Only sets parameter if animator component is active, enabled, AND has a valid controller file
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
        // BULLETPROOF CHECK: Prevents the "Animator is not playing an AnimatorController" spam forever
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
}
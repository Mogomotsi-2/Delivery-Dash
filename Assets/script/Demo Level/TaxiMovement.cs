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

    // NEW: Volume controller slider (0 = Muted, 1 = Full Volume)
    [Range(0f, 1f)][SerializeField] private float hornVolume = 0.5f;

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
            // UPDATED: Now passing the hornVolume value to the AudioManager
            audioManager.PlaySFX(hornSound, hornVolume);
        }
    }

    void FixedUpdate()
    {
        if (!isStopping)
            rb.linearVelocity = new Vector2(driveSpeed, rb.linearVelocity.y);
        else
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        if (animator != null)
        {
            if (rb.linearVelocity.magnitude > 0.0f)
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
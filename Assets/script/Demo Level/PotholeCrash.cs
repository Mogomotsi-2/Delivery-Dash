using UnityEngine;
using System.Collections;

public class PotholeCrash : MonoBehaviour
{
    [Header("Collision Settings")]
    public string playerTag = "Player";
    [SerializeField] private string crashTriggerParameter = "Dismount";

    [Header("Audio Settings")]
    private AudioManager audioManager;
    [SerializeField] private AudioClip collisionSound;

    [Header("Camera Settings")]
    [SerializeField] private float cameraCrashShift = -10f; // Shift distance

    private bool isCollided;

    void Awake()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            audioManager = audioObj.GetComponent<AudioManager>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            HandleCrash(other.gameObject);
        }
    }

    private void HandleCrash(GameObject player)
    {
        if (isCollided) return;
        isCollided = true;

        if (audioManager != null && collisionSound != null)
        {
            audioManager.PlaySFX(collisionSound);
        }

        Animator playerAnimator = player.GetComponent<Animator>();
        if (playerAnimator == null)
        {
            playerAnimator = player.GetComponentInChildren<Animator>();
        }

        if (playerAnimator != null)
        {
            playerAnimator.SetBool("isMoving", false);
            playerAnimator.SetBool("isReversing", false);
            playerAnimator.SetBool("isJumping", false);
        }

        PlayerMove movementScript = player.GetComponent<PlayerMove>();
        if (movementScript != null)
        {
            movementScript.FallOffBike();
        }

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        // --- NEW: Tell the camera to back away by -10 on the X-axis ---
        CameraMovement camScript = Camera.main.GetComponent<CameraMovement>();
        if (camScript != null)
        {
            camScript.SetCrashOffset(cameraCrashShift);
        }

        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger(crashTriggerParameter);
        }
    }
}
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

    private bool isCollided = false;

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
        // If this pothole instance already registered a final fatal crash, ignore everything else
        if (isCollided) return;

        if (other.CompareTag(playerTag))
        {
            // 1. Check if the player has the manual inventory shield item active right now
            PlayerShield shield = other.GetComponent<PlayerShield>();
            if (shield != null && shield.isShieldActive)
            {
                Debug.Log("PotholeCrash: Shield absorbed the pothole hit! Deactivating shield safely.");

                // Break/Pop the bubble early
                shield.DeactivateShieldEarly();
                return; // EXIT EARLY! Player survives, isCollided stays false for safety
            }

            // 2. Check if the player is globally invincible (from a recent respawn/hit window)
            PlayerMove movementScript = other.GetComponent<PlayerMove>();
            if (movementScript != null && movementScript.isInvincible)
            {
                Debug.Log("PotholeCrash: Player is invincible. Ignoring pothole trigger.");
                return; // EXIT EARLY!
            }

            // If no shields or invincibility are active, proceed with the normal crash sequence
            HandleCrash(other.gameObject);
        }
    }

    private void HandleCrash(GameObject player)
    {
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

        // --- Tell the camera to back away by -10 on the X-axis ---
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
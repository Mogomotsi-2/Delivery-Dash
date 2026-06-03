using UnityEngine;

public class PotholeCrash : MonoBehaviour
{
    [Header("Collision Settings")]
    public string playerTag = "Player";
    [SerializeField] private string crashTriggerParameter = "Dismount"; // Animator Trigger that plays the dismount/fall anim

    [Header("Audio Settings")]
    private AudioManager audioManager;
    [SerializeField] private AudioClip collisionSound;

    private bool isCollided;

    void Awake()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null) audioManager = audioObj.GetComponent<AudioManager>();
    }

    // Use 2D only if your player uses Rigidbody2D + 2D colliders
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollided) return;
        if (!other.CompareTag(playerTag)) return;

        HandleCrash(other.gameObject);
    }

    private void HandleCrash(GameObject player)
    {
        isCollided = true;

        // 1) SFX
        if (audioManager != null && collisionSound != null)
            audioManager.PlaySFX(collisionSound);

        // 2) Cache components
        var playerMove = player.GetComponent<PlayerMove>();
        var rb = player.GetComponent<Rigidbody2D>();
        var anim = player.GetComponent<Animator>() ?? player.GetComponentInChildren<Animator>();

        // 3) Stop physics motion
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        // 4) Flip to OnFoot state (don’t disable the script)
        if (playerMove != null)
        {
            playerMove.FallOffBike(); // sets currentState = OnFoot and resets jumps
            // Optional: you can add a small stun window here by exposing a method/property on PlayerMove to ignore input briefly.
        }

        // 5) Clear movement booleans and fire crash trigger
        if (anim != null)
        {
            anim.SetBool("isMoving", false);
            anim.SetBool("isReversing", false);
            anim.SetBool("isJumping", false);
            anim.SetTrigger(crashTriggerParameter);
            Debug.Log($"Pothole Crash: Triggered '{crashTriggerParameter}'.");
        }
        else
        {
            Debug.LogWarning("Pothole Crash: No Animator found on player.");
        }

        // If you want this pothole usable once, keep isCollided true.
        // If you want it reusable, reset isCollided after a short delay:
        // StartCoroutine(ResetCollidedAfter(0.5f));
    }

    // private IEnumerator ResetCollidedAfter(float t) { yield return new WaitForSeconds(t); isCollided = false; }
}

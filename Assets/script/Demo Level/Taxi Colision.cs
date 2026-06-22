using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class TaxiColision : MonoBehaviour
{
    [Header("Collision Settings")]
    public string playerTag = "Player";
    [SerializeField] private float deathDelay = 2f;
    [SerializeField] private float roofBounceForce = 12f;

    [Header("Screen Shake Settings")]
    [SerializeField] private float shakeDuration = 0.4f;
    [SerializeField] private float shakeMagnitude = 0.35f;

    [Header("Audio Settings")]
    private AudioManager audioManager;
    [SerializeField] private AudioClip collisionSound;

    private bool isCollided;

    void Awake()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            audioManager = audioObj.GetComponent<AudioManager>();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(playerTag))
        {
            PlayerMove playerMove = collision.gameObject.GetComponent<PlayerMove>();

            // Guard check: If the player script is invincible or already dead, ignore the hit
            if (playerMove != null)
            {
                if (playerMove.isInvincible) return;
                if (playerMove.currentState == PlayerMove.PlayerState.Dead) return;
            }

            // --- CHECK SHIELD BEFORE ANY MOVEMENT OR SIDE IMPACT LOGIC ---
            PlayerShield shield = collision.gameObject.GetComponent<PlayerShield>();
            if (shield != null && shield.isShieldActive)
            {
                float playerHeight = collision.transform.position.y;
                float taxiHeight = transform.position.y;
                float bounceHeightThreshold = 0.2f;

                if (playerHeight <= taxiHeight + bounceHeightThreshold)
                {
                    Debug.Log("TaxiCollision: Shield popped! Safeguarding player controls and deleting taxi.");

                    // FIX: Give player temporary invincibility window so next frames don't kill them while this destroys!
                    if (playerMove != null)
                    {
                        playerMove.TriggerRespawnShield();
                    }

                    shield.DeactivateShieldEarly();
                    Destroy(gameObject);
                    return; // EXIT EARLY! Do not activate death animation or trigger game over.
                }
            }

            // --- DEFAULT DETAILED COLLISION TRACKING SYSTEM ---
            StartCoroutine(DelayedDeathSequence(playerMove));
        }
    }

    private IEnumerator DelayedDeathSequence(PlayerMove playerMove)
    {
        if (playerMove != null)
        {
            playerMove.Die(null);
        }

        yield return new WaitForSeconds(deathDelay);

        if (GameManagerScript.instance != null)
        {
            GameManagerScript.instance.gameOver();
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void TriggerGameOver()
    {
        if (!isCollided)
        {
            isCollided = true;

            CameraMovement camScript = Camera.main.GetComponent<CameraMovement>();
            if (camScript != null)
            {
                camScript.TriggerScreenShake(shakeDuration, shakeMagnitude);
            }

            if (audioManager != null && collisionSound != null)
            {
                audioManager.PlaySFX(collisionSound);
            }

            Rigidbody2D taxiRb = GetComponent<Rigidbody2D>();
            if (taxiRb != null)
            {
                taxiRb.linearVelocity = Vector2.zero;
                taxiRb.angularVelocity = 0f;
                taxiRb.simulated = false;
            }

            if (GameManagerScript.instance != null)
            {
                GameManagerScript.instance.gameOver();
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void RestartGame()
    {
        if (GameManagerScript.instance != null)
        {
            GameManagerScript.instance.restart();
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
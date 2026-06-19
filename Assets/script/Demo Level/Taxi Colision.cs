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
                Debug.Log("TaxiColision: Shield absorbed the vehicle hit! Deactivating shield early.");

                // Break/Pop the shield bubble visually and functionally
                shield.DeactivateShieldEarly();

                // Destroy the obstacle safely
                HandleShieldBounce();
                return;
            }

            // --- CRITICAL FIX: IF PLAYER IS ON FOOT, THEY CANNOT ROOF-BOUNCE, THEY DIE IMMEDIATELY ---
            if (playerMove != null && playerMove.currentState == PlayerMove.PlayerState.OnFoot)
            {
                Debug.Log("TaxiColision: Player was hit while on foot! Initiating death sequence...");
                if (!isCollided)
                {
                    StartCoroutine(DelayedDeathSequence(collision.gameObject));
                }
                return;
            }

            // --- CHECK FOR TOP ROOF LANDING (Only applies if driving bike) ---
            float playerHeight = collision.transform.position.y;
            float taxiHeight = transform.position.y;

            if (playerHeight > taxiHeight + 0.2f)
            {
                Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, roofBounceForce);

                    Animator playerAnim = collision.gameObject.GetComponent<Animator>();
                    if (playerAnim != null)
                    {
                        playerAnim.SetBool("isJumping", true);
                    }
                }
                Debug.Log("TaxiColision: Safe roof bounce triggered!");
                return;
            }

            // --- SIDE COLLISION CHECK ---
            Vector2 hitNormal = collision.contacts[0].normal;

            // hitNormal.x > 0.5f means something struck the LEFT face of the taxi
            if (hitNormal.x > 0.5f)
            {
                if (!isCollided)
                {
                    StartCoroutine(DelayedDeathSequence(collision.gameObject));
                }
            }
            else
            {
                // Instant game over fallback if hit from below/right
                TriggerGameOver();
            }
        }
    }

    private IEnumerator DelayedDeathSequence(GameObject player)
    {
        isCollided = true;

        // --- NEW: Trigger screen shake immediately on impact ---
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

        PlayerMove playerMove = player.GetComponent<PlayerMove>();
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

    private void HandleShieldBounce()
    {
        Destroy(gameObject);
    }

    public void TriggerGameOver()
    {
        if (!isCollided)
        {
            isCollided = true;

            // --- NEW: Trigger screen shake immediately on impact ---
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

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
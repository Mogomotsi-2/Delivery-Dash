using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PotholeDeath : MonoBehaviour
{
    [Header("UI Settings")]
    public GameObject GameoverPanel;
    public string panelTag = "GameOverPanel";

    [Header("Collision Settings")]
    public string playerTag = "Player";

    [Header("Audio Settings")]
    private AudioManager audioManager;
    [SerializeField] private AudioClip collisionSound;
    [SerializeField] private float deathDelay = 1.5f;

    private bool isCollided;

    void Awake()
    {
        // 1. Setup Audio
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            audioManager = audioObj.GetComponent<AudioManager>();
        }

        // 2. Setup Panel
        if (GameoverPanel == null)
            GameoverPanel = GameObject.FindGameObjectWithTag(panelTag);

        if (GameoverPanel != null)
            GameoverPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    // --- TRIGGER DETECTION (For your Cube Killbox) ---
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            HandleDeath(other.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            HandleDeath(other.gameObject);
        }
    }

    private void HandleDeath(GameObject player)
    {
        if (isCollided) return; // Prevent double trigger

        Debug.Log("Player hit a pothole!");

        // 1. Stop Camera immediately
        StopCameraFollow();

        // 2. Disable player control
        PlayerMove movementScript = player.GetComponent<PlayerMove>();
        if (movementScript != null) movementScript.enabled = false;

        // 3. Trigger UI and Sound
        TriggerGameOver();
    }
    private IEnumerator HandleDeathSequence(GameObject player)
    {
        if (isCollided) yield break;
        isCollided = true;
        yield return new WaitForSecondsRealtime(deathDelay);
    }

    public void TriggerGameOver()
    {
        if (!isCollided && GameoverPanel != null)
        {
            isCollided = true;

            if (audioManager != null && collisionSound != null)
            {
                audioManager.PlaySFX(collisionSound);
            }

            GameoverPanel.SetActive(true);

            // This freezes the game so the player can use the UI
            Time.timeScale = 0f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void StopCameraFollow()
    {
        // Disables the follow script on the Main Camera
        MonoBehaviour camScript = Camera.main.GetComponent<MonoBehaviour>();
        if (camScript != null) camScript.enabled = false;
    }
}
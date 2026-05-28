using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EndTrigger : MonoBehaviour
{
    [Header("References")]
    public GameManagerScript gameManager;

    [Header("Cinematic Finish Settings")]
    [SerializeField] private float driveForwardDuration = 3f;
    [SerializeField] private float autoDriveSpeed = 12f;

    private bool isFinished = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isFinished && other.CompareTag("Player"))
        {
            isFinished = true;

            // --- NEW: SHUT DOWN THE SPAWNER OBJECT IMMEDIATELY ---
            DisableSpawnersInScene();

            PlayerMove player = other.GetComponent<PlayerMove>();
            if (player != null)
            {
                StartCoroutine(FinishLineSequence(player));
            }
            else
            {
                TriggerWinScreen();
            }
        }
    }

    private void DisableSpawnersInScene()
    {
        // 1. Find all objects in your hierarchy tagged "Spawner"
        GameObject[] spawners = GameObject.FindGameObjectsWithTag("Spawner");

        foreach (GameObject spawner in spawners)
        {
            // 2. Try to disable common spawner script types if they exist on the object
            // This disables the custom script component box without deleting the object itself
            MonoBehaviour[] scripts = spawner.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour script in scripts)
            {
                // Disables the spawner logic script so its internal Spawn timers freeze instantly
                script.enabled = false;
            }

            Debug.Log($"EndTrigger: Successfully shut down spawner mechanics on: {spawner.name}");
        }

        // 3. OPTIONAL CLEANUP: Clean up any active taxis remaining on screen so Stanley doesn't hit them
        GameObject[] activeTaxis = GameObject.FindGameObjectsWithTag("Taxi");
        foreach (GameObject taxi in activeTaxis)
        {
            Destroy(taxi);
        }
    }

    private IEnumerator FinishLineSequence(PlayerMove player)
    {
        // 1. FREEZE THE CAMERA
        MonoBehaviour cameraScript = Camera.main.GetComponent<MonoBehaviour>();
        if (cameraScript != null)
        {
            cameraScript.enabled = false;
            Debug.Log("EndTrigger: Camera tracking frozen.");
        }

        // 2. TAKE OVER DRIVER INPUTS
        player.enabled = false;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        Animator animator = player.GetComponent<Animator>();

        if (animator != null && animator.runtimeAnimatorController != null)
        {
            animator.SetBool("isMoving", true);
            animator.SetBool("isReversing", false);
            animator.SetBool("isJumping", false);
        }

        // 3. AUTO-DRIVE LOOP (Perfectly clear track ahead!)
        float elapsed = 0f;
        while (elapsed < driveForwardDuration)
        {
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(autoDriveSpeed, rb.linearVelocity.y);
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        // 4. STOP VEHICLE AND SHOW WIN SCREEN
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }

        if (animator != null && animator.runtimeAnimatorController != null)
        {
            animator.SetBool("isMoving", false);
        }

        TriggerWinScreen();
    }

    private void TriggerWinScreen()
    {
        if (gameManager != null)
        {
            gameManager.completeLevel();
        }
        else if (GameManagerScript.instance != null)
        {
            GameManagerScript.instance.completeLevel();
        }
    }

    public void LoadMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
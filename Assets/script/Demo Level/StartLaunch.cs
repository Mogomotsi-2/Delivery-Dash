using UnityEngine;
using System.Collections;

public class StartLaunch : MonoBehaviour
{
    [Header("Launch Settings")]
    [SerializeField] private float launchForceUp = 25f;
    [SerializeField] private float launchForceForward = 15f;
    [SerializeField] private float delayBeforeLaunch = 0.1f;
    [SerializeField] private float lockControlDuration = 0.5f; // How long to wait before player can move

    [Header("Player Settings")]
    [SerializeField] private string playerTag = "Player";

    private AudioManager audioManager;
    [SerializeField] private AudioClip launchSound; 

    void Awake()
    {
        
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            audioManager = audioObj.GetComponent<AudioManager>();
        }
    }

    void Start()
    {
        StartCoroutine(LaunchPlayerAtStart());
    }

    private IEnumerator LaunchPlayerAtStart()
    {
        yield return new WaitForSeconds(delayBeforeLaunch);

        GameObject player = GameObject.FindGameObjectWithTag(playerTag);

        if (player != null)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            PlayerMove moveScript = player.GetComponent<PlayerMove>();

            if (rb != null)
            {
                if (moveScript != null)
                {
                    moveScript.enabled = false;
                }

                
                if (audioManager != null && launchSound != null)
                {
                    audioManager.PlaySFX(launchSound);
                }

                rb.linearVelocity = Vector2.zero;
                Vector2 launchDirection = new Vector2(launchForceForward, launchForceUp);
                rb.AddForce(launchDirection, ForceMode2D.Impulse);

                

                yield return new WaitForSeconds(lockControlDuration);

                if (moveScript != null)
                {
                    moveScript.enabled = true;
                }
            }
        }
    }
}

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
                // 1. Tell the player script to stop overriding velocity
                if (moveScript != null)
                {
                    // If you haven't added the 'isLaunched' logic to PlayerMove, 
                    // we can temporarily disable the script component itself.
                    moveScript.enabled = false;
                }

                // 2. Reset velocity and apply force
                rb.linearVelocity = Vector2.zero;
                Vector2 launchDirection = new Vector2(launchForceForward, launchForceUp);
                rb.AddForce(launchDirection, ForceMode2D.Impulse);

                Debug.Log("Player Launched on X: " + launchForceForward + " and Y: " + launchForceUp);

                // 3. Wait a moment, then give control back to the player
                yield return new WaitForSeconds(lockControlDuration);

                if (moveScript != null)
                {
                    moveScript.enabled = true;
                }
            }
        }
    }
}

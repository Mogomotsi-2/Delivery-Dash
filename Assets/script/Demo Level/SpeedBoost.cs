using UnityEngine;
using System.Collections;

public class SpeedBoost : MonoBehaviour
{
    [Header("Boost Settings")]
    [SerializeField] private float speedMultiplier = 1.5f;
    [SerializeField] private float boostDuration = 3f;

    private bool isCollected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;
        if (!other.CompareTag("Player")) return;

        PlayerMove player = other.GetComponent<PlayerMove>();
        if (player == null) return;

        // Optional: Only boost if currently driving
        if (player.currentState != PlayerMove.PlayerState.Driving) return;

        StartCoroutine(ApplyBoostRoutine(player));
    }

    private IEnumerator ApplyBoostRoutine(PlayerMove player)
    {
        isCollected = true;

        // Hide/disable pickup immediately
        Collider2D col = GetComponent<Collider2D>();
        if (col) col.enabled = false;

        if (transform.childCount > 0)
        {
            transform.GetChild(0).gameObject.SetActive(false);
        }
        else
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr) sr.enabled = false;
        }

        if (player == null) yield break; // safety

        // Cache original speeds
        float originalBikeSpeed = player.BikeSpeed;
        float originalWalkingSpeed = player.WalkingSpeed; // in case you decide to boost walking too

        Animator playerAnimator = player.GetComponent<Animator>() ?? player.GetComponentInChildren<Animator>();

        // Apply boost
        player.BikeSpeed = originalBikeSpeed * speedMultiplier;
        // If you also want on-foot boosted, uncomment:
        // player.WalkingSpeed = originalWalkingSpeed * speedMultiplier;

        if (playerAnimator != null)
            playerAnimator.SetBool("isBoosting", true);

        float t = 0f;
        while (t < boostDuration)
        {
            if (player == null) break; // player was destroyed or scene changed
            t += Time.deltaTime;
            yield return null;
        }

        // Restore
        if (player != null)
        {
            player.BikeSpeed = originalBikeSpeed;
            // If boosted walking too, restore here:
            // player.WalkingSpeed = originalWalkingSpeed;

            if (playerAnimator != null)
                playerAnimator.SetBool("isBoosting", false);
        }

        Destroy(gameObject);
    }
}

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
        if (!isCollected && other.CompareTag("Player"))
        {
            PlayerMove player = other.GetComponent<PlayerMove>();
            if (player != null)
            {
                StartCoroutine(ApplyBoostRoutine(player));
            }
        }
    }

    private IEnumerator ApplyBoostRoutine(PlayerMove player)
    {
        isCollected = true;

        // 1. Hide pickup object from the track layout instantly
        GetComponent<Collider2D>().enabled = false;
        if (transform.childCount > 0) transform.GetChild(0).gameObject.SetActive(false);
        else if (GetComponent<SpriteRenderer>() != null) GetComponent<SpriteRenderer>().enabled = false;

        // 2. Cache original states and components
        float originalSpeed = player.speed;

        SpriteRenderer playerSprite = player.GetComponent<SpriteRenderer>();
        Color originalColor = playerSprite != null ? playerSprite.color : Color.white;

        // Grab the Animator component directly from Stanley's car object
        Animator playerAnimator = player.GetComponent<Animator>();

        // 3. --- ACTIVATION: APPLY MATH AND FLIP ANIMATION TRIGGERS ---
        player.speed *= speedMultiplier;
        

        if (playerAnimator != null)
        {
            // Tells the state machine grid to switch to your boost animation loop
            playerAnimator.SetBool("isBoosting", true);
        }

        Debug.Log("Speed boost activated! Animation parameter 'isBoosting' set to true.");

        // 4. Wait for the duration of the nitro power
        yield return new WaitForSeconds(boostDuration);

        // 5. --- DEACTIVATION: RESTORE BASELINE DRIVING LOOPS ---
        player.speed = originalSpeed;
        if (playerSprite != null) playerSprite.color = originalColor;

        if (playerAnimator != null)
        {
            // Drops back to default idle/driving logic parameters
            playerAnimator.SetBool("isBoosting", false);
        }

        Debug.Log("Speed boost expired. Animation parameter 'isBoosting' set to false.");

        // 6. Clean up object allocation
        Destroy(gameObject);
    }
}
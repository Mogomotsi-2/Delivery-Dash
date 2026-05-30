using UnityEngine;
using System.Collections;
using TMPro;

public class TimeBoost : MonoBehaviour
{
    [Header("Time Settings")]
    [SerializeField] private float timeBonusAmount = 10f;

    [Header("Visual Feedback")]
    [SerializeField] private Color pickupFlashColor = Color.green;

    [Header("Popup Text Settings")]
    [SerializeField] private GameObject popupTextObject;
    [SerializeField] private float displayDuration = 1.5f;
    [SerializeField] private float floatSpeed = 1.0f;

    private bool isCollected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Prevent double pickups
        if (!isCollected && other.CompareTag("Player"))
        {
            isCollected = true;

            // 1. Add the bonus time
            Timer levelTimer = Object.FindFirstObjectByType<Timer>();
            if (levelTimer != null)
            {
                levelTimer.timeRemaining += timeBonusAmount;
                Debug.Log($"+{timeBonusAmount}s added! New remaining time: {levelTimer.timeRemaining}");
            }

            // 2. Start the sequence that hides visuals first and destroys later
            PlayerMove player = other.GetComponent<PlayerMove>();
            StartCoroutine(PickupAndDisplaySequence(player));
        }
    }

    private IEnumerator PickupAndDisplaySequence(PlayerMove player)
    {
        // STEP A: Turn off the collider immediately so Stanley can't trigger it again
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null) collider.enabled = false;

        // STEP B: Hide the clock sprite renderer immediately so it looks "collected"
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) spriteRenderer.enabled = false;

        // If your sprite artwork is hidden inside a child object, turn off all children EXCEPT the text
        for (int i = 0; i < transform.childCount; i++)
        {
            GameObject child = transform.GetChild(i).gameObject;
            if (child != popupTextObject)
            {
                child.SetActive(false);
            }
        }

        // STEP C: Flash Stanley's car color quickly (runs side-by-side)
        if (player != null)
        {
            StartCoroutine(FlashPlayerOnly(player));
        }

        // STEP D: Turn on and float the text (This holds up the script destruction)
        if (popupTextObject != null)
        {
            yield return StartCoroutine(FloatTextRoutine());
        }

        // STEP E: Now that the text is completely finished, destroy the game object safely!
        Destroy(gameObject);
    }

    private IEnumerator FlashPlayerOnly(PlayerMove player)
    {
        SpriteRenderer playerSprite = player.GetComponent<SpriteRenderer>();
        if (playerSprite != null)
        {
            Color originalColor = playerSprite.color;
            playerSprite.color = pickupFlashColor;
            yield return new WaitForSeconds(0.2f);
            playerSprite.color = originalColor;
        }
    }

    private IEnumerator FloatTextRoutine()
    {
        popupTextObject.SetActive(true);

        float elapsed = 0f;
        Vector3 startPos = popupTextObject.transform.position;

        while (elapsed < displayDuration)
        {
            // Gently lift the text up along the Y-axis over time
            popupTextObject.transform.position += new Vector3(0f, floatSpeed * Time.deltaTime, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        popupTextObject.SetActive(false);

        // Reset the position back to the original spot for prefab structural stability
        popupTextObject.transform.position = startPos;
    }
}
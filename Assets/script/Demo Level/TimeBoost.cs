using UnityEngine;
using System.Collections;

public class TimeBoost : MonoBehaviour
{
    [Header("Time Settings")]
    [SerializeField] private float timeBonusAmount = 10f;

    [Header("Visual Feedback")]
    [SerializeField] private Color pickupFlashColor = Color.green;

    [Header("Popup Text Settings")]
    // Drag your nested Canvas or Text object here from the Hierarchy
    [SerializeField] private GameObject popupTextObject;
    [SerializeField] private float displayDuration = 1.5f;

    private bool isCollected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isCollected && other.CompareTag("Player"))
        {
            isCollected = true;

            Timer levelTimer = Object.FindFirstObjectByType<Timer>();

            if (levelTimer != null)
            {
                levelTimer.timeRemaining += timeBonusAmount;
                Debug.Log($"+{timeBonusAmount}s added! New remaining time: {levelTimer.timeRemaining}");
            }

            // Start the visual flash on Stanley and the floating text effect
            PlayerMove player = other.GetComponent<PlayerMove>();
            StartCoroutine(FlashPlayerAndPopup(player));
        }
    }

    private IEnumerator FlashPlayerAndPopup(PlayerMove player)
    {
        // 1. Hide the main pickup art sprite instantly so it looks collected
        GetComponent<Collider2D>().enabled = false;

        // If your art is on a child object, hide it. Otherwise hide this object's renderer safely
        if (transform.childCount > 0 && transform.GetChild(0).name != popupTextObject.name)
            transform.GetChild(0).gameObject.SetActive(false);
        else if (GetComponent<SpriteRenderer>() != null)
            GetComponent<SpriteRenderer>().enabled = false;

        // 2. Flash Stanley's car color briefly
        if (player != null)
        {
            SpriteRenderer playerSprite = player.GetComponent<SpriteRenderer>();
            if (playerSprite != null)
            {
                Color originalColor = playerSprite.color;
                playerSprite.color = pickupFlashColor;

                // Trigger the text floating coroutine running alongside this flash
                if (popupTextObject != null)
                {
                    yield return StartCoroutine(FloatTextRoutine());
                }
                else
                {
                    yield return new WaitForSeconds(0.2f);
                }

                playerSprite.color = originalColor;
            }
        }
        else
        {
            // Fallback if player component isn't accessible
            if (popupTextObject != null) yield return StartCoroutine(FloatTextRoutine());
        }

        // 3. Destroy the pickup object completely when done
        Destroy(gameObject);
    }

    private IEnumerator FloatTextRoutine()
    {
        popupTextObject.SetActive(true);

        float elapsed = 0f;
        // The text will move relative to the pickup's initial world spot
        while (elapsed < displayDuration)
        {
            // Gently lift the text up along the Y-axis over time
            popupTextObject.transform.position += new Vector3(0f, 1.2f * Time.deltaTime, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        popupTextObject.SetActive(false);
    }
}
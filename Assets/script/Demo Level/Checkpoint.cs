using UnityEngine;
using System.Collections;
using TMPro; 

public class Checkpoint : MonoBehaviour
{
    [Header("Visual Effects")]
    [SerializeField] private GameObject effectVisualObject;
    [SerializeField] private Animator checkpointAnimator;

    [Header("Popup Indicator Text Settings")]
    // Drag your nested Canvas or Text object here
    [SerializeField] private GameObject popupTextObject;
    [SerializeField] private float displayDuration = 2f;

    private bool isActivated = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Safety check to ensure it only fires once and only for the player
        if (!isActivated && other.CompareTag("Player"))
        {
            isActivated = true;

            Timer levelTimer = Object.FindFirstObjectByType<Timer>();
            float timeToSave = 60.0f;

            if (levelTimer != null)
            {
                timeToSave = levelTimer.timeRemaining;
            }

            if (GameManagerScript.instance != null)
            {
                GameManagerScript.instance.UpdateCheckpoint(transform.position, timeToSave);
                Debug.Log($"Checkpoint Registered! Position: {transform.position}");
            }

            // Trigger animations and the floating text popup
            TriggerCheckpointFeedback();

            // Disable the collider so it doesn't interfere with physics layout anymore
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }
    }

    private void TriggerCheckpointFeedback()
    {
        if (effectVisualObject != null)
        {
            effectVisualObject.SetActive(true);
        }

        if (checkpointAnimator != null)
        {
            checkpointAnimator.SetTrigger("Activate");
        }

        // Run the popup routine if an object is assigned
        if (popupTextObject != null)
        {
            StartCoroutine(ShowPopupText());
        }
    }

    private IEnumerator ShowPopupText()
    {
        popupTextObject.SetActive(true);

        // Optional basic movement: make it float upwards slightly over time
        float elapsed = 0f;
        Vector3 startPos = popupTextObject.transform.position;

        while (elapsed < displayDuration)
        {
            // Gently nudge the text upward on the Y axis
            popupTextObject.transform.position += new Vector3(0f, 1f * Time.deltaTime, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        popupTextObject.SetActive(false);
        // Reset position back for layout stability
        popupTextObject.transform.position = startPos;
    }
}
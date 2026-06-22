using UnityEngine;
using System.Collections;
using TMPro;

public class Checkpoint : MonoBehaviour
{
    [Header("Visual Effects")]
    [SerializeField] private GameObject effectVisualObject;
    [SerializeField] private Animator checkpointAnimator;

    [Header("Popup Indicator Text Settings")]
    [SerializeField] private GameObject popupTextObject;
    [SerializeField] private float displayDuration = 2f;

    private bool isActivated = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // FIX: Also check the root of the collider's hierarchy.
        // If the player has child colliders (wheels, body parts etc.), 'other' will
        // be the child object which isn't tagged "Player" — only the root is.
        // other.transform.root.CompareTag catches those child colliders.
        bool isPlayer = other.CompareTag("Player") || other.transform.root.CompareTag("Player");

        if (!isActivated && isPlayer)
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
                Debug.Log($"[Checkpoint] Registered! Position: {transform.position}, Time saved: {timeToSave}");
            }
            else
            {
                Debug.LogError("[Checkpoint] GameManagerScript.instance is null — checkpoint could not be saved!");
            }

            TriggerCheckpointFeedback();

            // Disable the collider so it doesn't fire again
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }
    }

    private void TriggerCheckpointFeedback()
    {
        if (effectVisualObject != null)
            effectVisualObject.SetActive(true);

        if (checkpointAnimator != null)
            checkpointAnimator.SetTrigger("Activate");

        if (popupTextObject != null)
            StartCoroutine(ShowPopupText());
    }

    private IEnumerator ShowPopupText()
    {
        popupTextObject.SetActive(true);

        float elapsed = 0f;
        Vector3 startPos = popupTextObject.transform.position;

        while (elapsed < displayDuration)
        {
            popupTextObject.transform.position += new Vector3(0f, 1f * Time.deltaTime, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        popupTextObject.SetActive(false);
        popupTextObject.transform.position = startPos;
    }
}
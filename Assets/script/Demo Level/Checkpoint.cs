using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Update the GameManager with this checkpoint's position
            if (GameManagerScript.instance != null)
            {
                // We add a tiny bit of height (Y) or forward offset so the player doesn't spawn stuck in the road
                Vector3 checkpointPos = transform.position;
                GameManagerScript.instance.UpdateCheckpoint(checkpointPos);

                Debug.Log("Checkpoint Saved at: " + checkpointPos);
            }

            // Disable this collider so the player can't trigger the same checkpoint twice
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }
    }
}
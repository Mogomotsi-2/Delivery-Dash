using UnityEngine;

public class PlayerCheckpoint : MonoBehaviour
{
    private Vector3 checkpointPosition;

    private void Start()
    {
        checkpointPosition = transform.position;
    }

    public void SetCheckpoint(Vector3 newCheckpoint)
    {
        checkpointPosition = newCheckpoint;
        Debug.Log("Checkpoint Saved!");
    }

    public void Respawn()
    {
        transform.position = checkpointPosition;
    }
}
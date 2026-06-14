using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    
    [SerializeField] private Transform player;
    [SerializeField] private float lookAhead;
    [SerializeField] private float cameraSpeed;
    [SerializeField] private float lookUp;
    private float Ahead;
    private float currentPosX;

<<<<<<< HEAD
    [Header("Smooth Crash Transition Settings")]
    [Tooltip("How fast the camera shifts positions when crashing or recovering. Higher numbers = faster snap.")]
    [SerializeField] private float transitionSpeed = 5f;

    private float targetCrashOffsetX = 0f; // The destination offset we want to reach
    private float currentCrashOffsetX = 0f; // The shifting offset right now frame-by-frame

    private void Update()
    {
        if (player == null) return;

        // Smoothly interpolate from our current offset to our target offset over time
        currentCrashOffsetX = Mathf.Lerp(currentCrashOffsetX, targetCrashOffsetX, Time.deltaTime * transitionSpeed);

        float targetY = player.position.y + lookUp + offsetY;

        // Add the smoothly changing currentCrashOffsetX to the final X math
        float targetX = player.position.x + Ahead + offsetX + currentCrashOffsetX;

        transform.position = new Vector3(targetX, targetY, transform.position.z);
=======

    private void Update()
    {
        float targetY = player.position.y + lookUp;

        transform.position = new Vector3(player.position.x + Ahead, targetY, transform.position.z);
>>>>>>> parent of 9b4fcc8 (Camera movment)

        Ahead = Mathf.Lerp(Ahead, (lookAhead * player.localScale.x), Time.deltaTime * cameraSpeed);
    }
    public void MoveCamera(Transform moveCamera)
    {
        currentPosX = moveCamera.position.x;
    }

<<<<<<< HEAD
    // This now smoothly changes the target destination instead of forcing an instant snap!
    public void SetCrashOffset(float amount)
    {
        targetCrashOffsetX = amount;
    }
}
=======


}
>>>>>>> parent of 9b4fcc8 (Camera movment)

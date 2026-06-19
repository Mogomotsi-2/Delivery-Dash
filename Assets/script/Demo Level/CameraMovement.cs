using UnityEngine;
using System.Collections;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float lookAhead;
    [SerializeField] private float cameraSpeed;
    [SerializeField] private float lookUp;
    public float offsetX;
    public float offsetY;
    private float Ahead;
    private float currentPosX;

    [Header("Smooth Crash Transition Settings")]
    [SerializeField] private float transitionSpeed = 5f;

    private float targetCrashOffsetX = 0f;
    private float currentCrashOffsetX = 0f;

    // Last recorded stable target positions before freezing tracking
    private float lastTargetX;
    private float lastTargetY;
    private bool positionInitialized = false;

    // Screen Shake Tracking Offset Matrix
    private Vector3 shakeOffset = Vector3.zero;

    // Cache reference to the player's movement script
    private PlayerMove playerMoveScript;

    private void Start()
    {
        if (player != null)
        {
            playerMoveScript = player.GetComponent<PlayerMove>();
        }
    }

    private void Update()
    {
        if (player == null) return;

        // --- FIXED PIPELINE: HANDLE POSITION CALCULATIONS ONLY IF ALIVE ---
        if (playerMoveScript == null || playerMoveScript.currentState != PlayerMove.PlayerState.Dead)
        {
            // Smoothly interpolate from our current offset to our target offset over time
            currentCrashOffsetX = Mathf.Lerp(currentCrashOffsetX, targetCrashOffsetX, Time.deltaTime * transitionSpeed);

            lastTargetY = player.position.y + lookUp + offsetY;
            lastTargetX = player.position.x + Ahead + offsetX + currentCrashOffsetX;
            positionInitialized = true;

            Ahead = Mathf.Lerp(Ahead, (lookAhead * player.localScale.x), Time.deltaTime * cameraSpeed);
        }
        else
        {
            // Fallback initialization if player died on frame one before initializing coordinates
            if (!positionInitialized)
            {
                lastTargetY = player.position.y + lookUp + offsetY;
                lastTargetX = player.position.x + offsetX;
                positionInitialized = true;
            }
        }

        // --- APPLY ABSOLUTE MATRIX POSITION WITH SHAKE INCLUDED ---
        // Even when player is dead, this line still runs so the shake vibrates from the locked coordinates!
        transform.position = new Vector3(lastTargetX, lastTargetY, transform.position.z) + shakeOffset;
    }

    public void MoveCamera(Transform moveCamera)
    {
        currentPosX = moveCamera.position.x;
    }

    public void SetCrashOffset(float amount)
    {
        targetCrashOffsetX = amount;
    }

    // CALLABLE SCREENSHAKE GATEWAY
    public void TriggerScreenShake(float duration, float magnitude)
    {
        StartCoroutine(ShakeCoroutine(duration, magnitude));
    }

    private IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float xShake = Random.Range(-1f, 1f) * magnitude;
            float yShake = Random.Range(-1f, 1f) * magnitude;

            shakeOffset = new Vector3(xShake, yShake, 0f);
            elapsed += Time.deltaTime;

            yield return null;
        }

        shakeOffset = Vector3.zero;
    }
}
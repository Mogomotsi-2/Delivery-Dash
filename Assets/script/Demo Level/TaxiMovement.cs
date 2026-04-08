using UnityEngine;

public class TaxiMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float driveSpeed = 15f;
    public float stopDuration = 2f;

    [Header("Random Stop Settings")]
    public float minDriveTime = 2f;
    public float maxDriveTime = 5f;

    private Rigidbody2D rb;
    private bool isStopping = false;
    private float timer;

    void Start()

    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        // Set the initial random time until the first stop
        timer = Random.Range(minDriveTime, maxDriveTime);
    }


    void Update()

    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            // Toggle between stopping and driving
            isStopping = !isStopping;

            if (isStopping)
            {
                // Set timer for how long to stay stopped
                timer = stopDuration;
            }
            else
            {
                // Set timer for how long to drive before next stop
                timer = Random.Range(minDriveTime, maxDriveTime);
            }
        }
    }

    void FixedUpdate()
    {
        if (!isStopping)
        {
            // Move forward
            rb.linearVelocity = new Vector2(driveSpeed, rb.linearVelocity.y);
        }
        else
        {
            // Stop movement
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

}
using UnityEngine;

public class DynamicShadow : MonoBehaviour
{
    [Header("Tracking")]
    [SerializeField] private Transform driver;          // Reference to the driver/car Transform
    [SerializeField] private LayerMask groundLayer;      // Set this to your "Ground" layer

    [Header("Shadow Constraints")]
    [SerializeField] private float maxDistance = 5f;     // Height at which shadow completely disappears
    [SerializeField] private Vector3 maxShadowScale = new Vector3(1f, 0.3f, 1f); // Scale when grounded
    [SerializeField] private float maxAlpha = 0.6f;      // Max opacity of the shadow when grounded

    private SpriteRenderer shadowRenderer;

    private void Awake()
    {
        shadowRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (driver == null) return;

        // 1. Raycast downwards from the driver to find the ground
        RaycastHit2D hit = Physics2D.Raycast(driver.position, Vector2.down, maxDistance, groundLayer);

        if (hit.collider != null)
        {
            // Enable the shadow if we hit ground
            shadowRenderer.enabled = true;

            // 2. Position the shadow exactly on the ground surface
            transform.position = new Vector3(driver.position.x, hit.point.y, transform.position.z);

            // 3. Calculate distance and normalise it to a 0-1 scale
            float distance = Vector2.Distance(driver.position, hit.point);
            float ratio = Mathf.Clamp01(distance / maxDistance);
            // ratio: 0 = on the ground, 1 = at max jump height or higher

            // 4. Scale the shadow (shrink as we get higher)
            // Interpolates from max scale down to a tiny dot (or zero)
            transform.localScale = Vector3.Lerp(maxShadowScale, Vector3.zero, ratio);

            // 5. Fade the shadow (more transparent as we get higher)
            if (shadowRenderer != null)
            {
                Color tempColor = shadowRenderer.color;
                tempColor.a = Mathf.Lerp(maxAlpha, 0f, ratio);
                shadowRenderer.color = tempColor;
            }
        }
        else
        {
            // If the driver is too high (exceeds maxDistance), hide the shadow completely
            shadowRenderer.enabled = false;
        }
    }
}
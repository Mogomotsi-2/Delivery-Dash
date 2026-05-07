using UnityEngine;

public class DynamicShadow : MonoBehaviour
{
    [Header("Tracking")]
    [SerializeField] private Transform target;         // The object to cast a shadow (Driver, Coin, etc.)
    [SerializeField] private LayerMask groundLayer;

    [Header("Shadow Constraints")]
    [SerializeField] private float maxDistance = 5f;
    [SerializeField] private Vector3 maxShadowScale = new Vector3(1f, 0.3f, 1f);
    [SerializeField] private float maxAlpha = 0.6f;

    private SpriteRenderer shadowRenderer;

    private void Awake()
    {
        shadowRenderer = GetComponent<SpriteRenderer>();

        // If you forget to drag the target in, try to assume the parent is the target
        if (target == null && transform.parent != null)
        {
            target = transform.parent;
        }
    }

    private void Update()
    {
        if (target == null) return;

        // Raycast down from the target's current position
        RaycastHit2D hit = Physics2D.Raycast(target.position, Vector2.down, maxDistance, groundLayer);

        if (hit.collider != null)
        {
            shadowRenderer.enabled = true;

            // Pin the shadow to the ground point found by the raycast
            transform.position = new Vector3(target.position.x, hit.point.y, transform.position.z);

            float distance = Vector2.Distance(target.position, hit.point);
            float ratio = Mathf.Clamp01(distance / maxDistance);

            // Scale and Fade based on distance
            transform.localScale = Vector3.Lerp(maxShadowScale, Vector3.zero, ratio);

            if (shadowRenderer != null)
            {
                Color tempColor = shadowRenderer.color;
                tempColor.a = Mathf.Lerp(maxAlpha, 0f, ratio);
                shadowRenderer.color = tempColor;
            }
        }
        else
        {
            shadowRenderer.enabled = false;
        }
    }
}
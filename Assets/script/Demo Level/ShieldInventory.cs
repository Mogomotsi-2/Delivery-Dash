using UnityEngine;
using System.Collections;

public class ShieldInventory : MonoBehaviour
{
    [Header("Inventory Settings")]
    [SerializeField] private int maxShieldStacks = 2;
    private int currentShieldCount = 0;

    [Header("UI Reference (Optional)")]
    [Tooltip("If you have a UI text element or icons to show shield count, you can update them here.")]
    [SerializeField] private UnityEngine.UI.Text shieldCountText;

    [Header("Pickup Filtering")]
    [Tooltip("Make sure your Shield collectible items have this exact tag, or they won't trigger the built-in pickup logic!")]
    [SerializeField] private string shieldItemTag = "ShieldPickup";

    private PlayerMove playerMove;

    // Public properties so external items can read the stats if necessary
    public int CurrentShieldCount => currentShieldCount;
    public int MaxShieldStacks => maxShieldStacks;

    void Awake()
    {
        playerMove = GetComponent<PlayerMove>();
    }

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        // Don't allow activation if player is dead
        if (playerMove != null && playerMove.currentState == PlayerMove.PlayerState.Dead) return;

        // Check for activation press
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryActivateShield();
        }
    }

    // --- BUILT-IN PICKUP INTERCEPTOR ---
    // If your shield icon has a 'Trigger' collider, this method will catch it instantly!
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the hit object is a shield pickup icon
        if (other.CompareTag(shieldItemTag) || other.name.Contains("Shield"))
        {
            if (TryAddShield())
            {
                Destroy(other.gameObject); // Safely clear out the icon from the game world
            }
        }
    }

    // --- CALLED BY EXTERNAL SHIELD PICKUP OBJECTS ---
    public bool TryAddShield()
    {
        if (currentShieldCount >= maxShieldStacks)
        {
            Debug.Log("Shield Inventory: Already at max capacity!");
            return false; // Tells the pickup object NOT to destroy itself yet
        }

        currentShieldCount++;
        Debug.Log($"Shield Inventory: Collected! Total stock: {currentShieldCount}");
        UpdateUI();
        return true; // Tells the pickup it was collected successfully
    }

    private void TryActivateShield()
    {
        // Guard checks
        if (currentShieldCount <= 0)
        {
            Debug.Log("Shield Inventory: Out of shields! Collect one first.");
            return;
        }

        if (playerMove == null) return;

        // Prevent wasting a shield if you are already inside an invincibility window
        if (playerMove.isInvincible)
        {
            Debug.Log("Shield Inventory: Shield is already active right now!");
            return;
        }

        // Spend the item charge
        currentShieldCount--;
        UpdateUI();

        // Fire your existing invincibility routine built into PlayerMove
        playerMove.TriggerRespawnShield();
        Debug.Log("Shield Inventory: Shield deployed! Pressing forward into traffic.");
    }

    /// <summary>
    /// Call this from external collision mechanics if a hazard pops your shield asset early!
    /// </summary>
    public void RemoveShieldChargeExternal()
    {
        if (currentShieldCount > 0)
        {
            currentShieldCount--;
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        if (shieldCountText != null)
        {
            shieldCountText.text = $"Shields: {currentShieldCount}/{maxShieldStacks}";
        }
    }
}
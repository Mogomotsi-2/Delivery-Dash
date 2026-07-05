using UnityEngine;
using System.Collections;

public class PlayerBoostInventory : MonoBehaviour
{
    [Header("Inventory Settings")]
    [SerializeField] private int maxBoostStacks = 2;
    private int currentBoostCount = 0;

    [Header("Performance Speed Settings")]
    [SerializeField] private float speedMultiplier = 1.5f;
    [SerializeField] private float boostDuration = 3f;

    [Header("UI Reference (Optional)")]
    [Tooltip("If you have a UI text element or icons to show boost count, you can update them here.")]
    [SerializeField] private UnityEngine.UI.Text boostCountText;

    private PlayerMove playerMove;
    private Animator playerAnimator;
    private bool isCurrentlyBoosting = false;

    // Public properties to allow pickup checking if needed
    public int CurrentBoostCount => currentBoostCount;
    public int MaxBoostStacks => maxBoostStacks;

    void Awake()
    {
        playerMove = GetComponent<PlayerMove>();
        playerAnimator = GetComponent<Animator>() ?? GetComponentInChildren<Animator>();
    }

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        // Don't allow activation if player is dead
        if (playerMove != null && playerMove.currentState == PlayerMove.PlayerState.Dead) return;

        // Check for activation press (Shift key)
        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            if (playerMove != null && playerMove.currentState == PlayerMove.PlayerState.Driving)
            {
                TryActivateBoost();
            }
        }
    }

    // --- CALLED BY BOOST PICKUP OBJECTS ---
    public bool TryAddBoost()
    {
        if (currentBoostCount >= maxBoostStacks)
        {
            Debug.Log("Boost Inventory: Already at max capacity!");
            return false; // Tells the pickup object NOT to destroy itself yet
        }

        currentBoostCount++;
        Debug.Log($"Boost Inventory: Collected! Total stock: {currentBoostCount}");
        UpdateUI();
        return true; // Tells the pickup it was collected successfully
    }

    private void TryActivateBoost()
    {
        // Guard checks
        if (currentBoostCount <= 0)
        {
            Debug.Log("Boost Inventory: Out of boosts! Collect one first.");
            return;
        }

        if (isCurrentlyBoosting)
        {
            Debug.Log("Boost Inventory: Already boosting right now!");
            return;
        }

        // Spend the item charge
        currentBoostCount--;
        UpdateUI();

        // Fire the performance boost coroutine
        StartCoroutine(ExecuteBoostRoutine());
        Debug.Log("Boost Inventory: Boost activated!");
    }

    private IEnumerator ExecuteBoostRoutine()
    {
        isCurrentlyBoosting = true;

        // Cache original values to safely return to them later
        float originalBikeSpeed = playerMove.BikeSpeed;

        // Apply performance multipliers
        playerMove.BikeSpeed = originalBikeSpeed * speedMultiplier;

        if (playerAnimator != null)
        {
            playerAnimator.SetBool("isBoosting", true);
        }

        // Wait window sequence tracking
        float elapsed = 0f;
        while (elapsed < boostDuration)
        {
            // Instantly break out if player gets knocked out or shifts states while boosting
            if (playerMove == null || playerMove.currentState != PlayerMove.PlayerState.Driving) break;

            elapsed += Time.deltaTime;
            yield return null;
        }

        // --- RESTORATION PIPELINE ---
        if (playerMove != null)
        {
            playerMove.BikeSpeed = originalBikeSpeed;
        }

        if (playerAnimator != null)
        {
            playerAnimator.SetBool("isBoosting", false);
        }

        isCurrentlyBoosting = false;
        Debug.Log("Boost complete. Normal speed tracking recovered.");
    }

    private void UpdateUI()
    {
        if (boostCountText != null)
        {
            boostCountText.text = $"Boosts: {currentBoostCount}/{maxBoostStacks}";
        }
    }
}
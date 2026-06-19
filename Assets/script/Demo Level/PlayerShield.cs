using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PlayerShield : MonoBehaviour
{
    [Header("Inventory & Stacking Settings")]
    [SerializeField] private int maxShieldStacks = 2;
    [SerializeField] private int currentShieldCount = 0;

    [Header("Active Shield Settings")]
    public bool isShieldActive = false;
    public float defaultDuration = 5f;

    [Header("Visual Effect")]
    [SerializeField] private GameObject shieldVisual;

    [Header("UI Image Settings")]
    [Tooltip("Drag your shield UI Image slots here! Element 0 is the first shield icon, Element 1 is the second.")]
    [SerializeField] private Image[] shieldIcons;

    [Tooltip("The sprite used when a shield slot is full/collected.")]
    [SerializeField] private Sprite filledShieldSprite;

    [Tooltip("The sprite used when a shield slot is empty (Optional - leave null to hide empty icons instead).")]
    [SerializeField] private Sprite emptyShieldSprite;

    private Coroutine shieldCoroutine;
    private PlayerMove playerMove;

    void Awake()
    {
        playerMove = GetComponent<PlayerMove>();
    }

    void Start()
    {
        // Shield starts turned off
        if (shieldVisual != null) shieldVisual.SetActive(false);

        UpdateUI();
    }

    void Update()
    {
        // Guard check: Don't allow manual activation if the player is dead
        if (playerMove != null && playerMove.currentState == PlayerMove.PlayerState.Dead) return;

        // Check for manual activation key press
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryActivateShield();
        }
    }

    public void ActivateShield(float duration)
    {
        if (shieldCoroutine != null)
        {
            StopCoroutine(shieldCoroutine);
        }
        shieldCoroutine = StartCoroutine(ShieldTimer(duration));
    }

    // --- CALLED BY SHIELD PICKUP OBJECTS ON THE ROAD ---
    public bool TryAddShieldToInventory()
    {
        if (currentShieldCount >= maxShieldStacks)
        {
            Debug.Log("PlayerShield: Already at max capacity!");
            return false;
        }

        currentShieldCount++;
        Debug.Log($"PlayerShield: Collected! Total stock: {currentShieldCount}");

        // Force the UI system to redraw the slots right now
        UpdateUI();
        return true;
    }

    private void TryActivateShield()
    {
        if (currentShieldCount <= 0)
        {
            Debug.Log("PlayerShield: Out of shields! Collect one first.");
            return;
        }

        if (isShieldActive)
        {
            Debug.Log("PlayerShield: A shield is already active right now!");
            return;
        }

        // Spend a charge
        currentShieldCount--;
        UpdateUI();

        // Fire the visual and functional activation timer
        ActivateShield(defaultDuration);
    }

    private IEnumerator ShieldTimer(float duration)
    {
        isShieldActive = true;
        if (shieldVisual != null) shieldVisual.SetActive(true);

        // Wait for the power-up to run out
        yield return new WaitForSeconds(duration);

        isShieldActive = false;
        if (shieldVisual != null) shieldVisual.SetActive(false);

        UpdateUI();
    }

    // --- FIXED FUNCTION: RESET ALL FLAGS SO IT WORKS AGAIN AFTER SHATTERING ---
    public void DeactivateShieldEarly()
    {
        // Stop the active countdown timer coroutine cleanly
        if (shieldCoroutine != null)
        {
            StopCoroutine(shieldCoroutine);
            shieldCoroutine = null; // Clear the reference out so it doesn't block future activations
        }

        // Instantly shut off tracking parameters and hide the bubble visual
        isShieldActive = false;
        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
        }

        // Force an inventory UI redraw so your screen accurately reflects your changes
        UpdateUI();

        Debug.Log("PlayerShield: Shield shattered by a road hazard! Restored inventory listeners.");
    }

    private void UpdateUI()
    {
        if (shieldIcons == null || shieldIcons.Length == 0) return;

        for (int i = 0; i < shieldIcons.Length; i++)
        {
            if (shieldIcons[i] == null) continue;

            if (i < currentShieldCount)
            {
                // Slot is collected/filled
                shieldIcons[i].gameObject.SetActive(true);
                if (filledShieldSprite != null)
                {
                    shieldIcons[i].sprite = filledShieldSprite;
                }
            }
            else
            {
                // Slot is empty
                if (emptyShieldSprite != null)
                {
                    shieldIcons[i].gameObject.SetActive(true);
                    shieldIcons[i].sprite = emptyShieldSprite;
                }
                else
                {
                    // Default fallback: just turn off the image object layout completely
                    shieldIcons[i].gameObject.SetActive(false);
                }
            }
        }
    }
}
using UnityEngine;
using UnityEngine.UI;

public class CoinManager : MonoBehaviour
{
    [Header("Current Run")]
    public int coinCount; // Coins collected in the current level
    public Text coinText;

    [Header("Permanent Storage")]
    public int totalSavedCoins; // Total coins in the bank
    public Text totalSavedText; // Optional: UI to show your total savings

    AudioManager audioManager;

    private void Awake()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            audioManager = audioObj.GetComponent<AudioManager>();
        }

        // Load the total saved coins from the device when the game starts
        totalSavedCoins = PlayerPrefs.GetInt("SavedCoins", 0);
        UpdateTotalUI();
    }

    void Update()
    {
        if (coinText != null)
        {
            coinText.text = coinCount.ToString();
        }
    }

    public void AddCoin()
    {
        

        if (audioManager != null)
        {
            audioManager.PlaySFX(audioManager.coinCollection);
        }
    }

    // --- SAVING LOGIC ---

    // Call this when the level ends or the player wins
    public void SaveCoinsToBank()
    {
        // 1. Add current run coins to the total
        totalSavedCoins += coinCount;

        // 2. Save the new total to PlayerPrefs
        PlayerPrefs.SetInt("SavedCoins", totalSavedCoins);
        PlayerPrefs.Save(); // Forces the save to disk

        // 3. Reset the current run counter
        coinCount = 0;

        UpdateTotalUI();
        Debug.Log("Coins saved! Total Bank: " + totalSavedCoins);
    }

    void UpdateTotalUI()
    {
        if (totalSavedText != null)
        {
            totalSavedText.text = "Total: " + totalSavedCoins.ToString();
        }
    }

    // Call this if the player buys something in a shop
    public bool SpendCoins(int amount)
    {
        if (totalSavedCoins >= amount)
        {
            totalSavedCoins -= amount;
            PlayerPrefs.SetInt("SavedCoins", totalSavedCoins);
            PlayerPrefs.Save();
            UpdateTotalUI();
            return true;
        }

        Debug.Log("Not enough coins!");
        return false;
    }
}
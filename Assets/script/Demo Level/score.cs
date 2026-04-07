using UnityEngine;
using UnityEngine.UI;

public class score : MonoBehaviour
{
    public Transform player;
    public Text scoreText;

    private float highestX; // Tracks the furthest point reached
    private int currentScore = 0;
    public float distanceStep = 1.0f; 

    void Start()
    {
        if (player != null)
        {
            // Initialize the "record" at the player's starting point
            highestX = player.position.x;
            scoreText.text = "0";
        }
    }

    void Update()
    {
        // Check if the player has moved further than their previous record
        if (player.position.x > highestX + distanceStep)
        {
           
            float distanceGained = player.position.x - highestX;
            int pointsToAdd = Mathf.FloorToInt(distanceGained / distanceStep);

            
            highestX += pointsToAdd * distanceStep;
            currentScore += pointsToAdd;

            scoreText.text = currentScore.ToString();
        }
        
    }
}
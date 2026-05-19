using UnityEngine;
using System.Collections;

public class TaxiSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject taxiPrefab;    // Drag your taxi prefab here
    [SerializeField] private float spawnInterval = 3f;  // Seconds between spawns
    [SerializeField] private bool isSpawning = true;    // Toggle on/off

    [Header("Position Variety")]
    [SerializeField] private float minYOffset = -0.5f;  // Randomize height slightly
    [SerializeField] private float maxYOffset = 0.5f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        // Wait a small moment before first spawn so player can settle
        yield return new WaitForSeconds(5f);

        while (isSpawning)
        {
            SpawnTaxi();

            // Randomize the wait time slightly for a more "natural" traffic feel
            float randomWait = Random.Range(spawnInterval * 0.8f, spawnInterval * 1.2f);
            yield return new WaitForSeconds(randomWait);
        }
    }

    private void SpawnTaxi()
    {
        if (taxiPrefab == null) return;

        // Calculate a slightly randomized spawn position on the Y axis
        float randomY = Random.Range(minYOffset, maxYOffset);
        Vector3 spawnPos = new Vector3(transform.position.x, transform.position.y + randomY, transform.position.z);

        // Instantiate the taxi
        GameObject newTaxi = Instantiate(taxiPrefab, spawnPos, Quaternion.identity);

        // Optional: Ensure the spawned taxi has a unique name in the hierarchy
        newTaxi.name = "Spawned_Taxi";
    }
}
using UnityEngine;

public class TaxiCleanup : MonoBehaviour
{
    [SerializeField] private string taxiTag = "Taxi";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(taxiTag)) return;

        Destroy(other.gameObject);
    }
}
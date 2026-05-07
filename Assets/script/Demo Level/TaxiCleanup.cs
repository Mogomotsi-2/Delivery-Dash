using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class TaxiCleanup : MonoBehaviour
{
    [Header("Cleanup Settings")]
    [SerializeField] private string targetTag = "Taxi";
    [SerializeField] private string targetTag2 = "Phara";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the colliding object is either a Taxi OR a Phara
        if (collision.CompareTag(targetTag) || collision.CompareTag(targetTag2))
        {
          
            Destroy(collision.gameObject);
        }
    }
}
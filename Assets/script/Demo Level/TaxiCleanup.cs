using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class TaxiCleanup : MonoBehaviour
{
    [Header("Cleanup Settings")]
    [SerializeField] private string targetTag = "Taxi";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Only destroy the object if its tag matches "Taxi"
        if (collision.CompareTag(targetTag))
        {
            Destroy(collision.gameObject);
        }
    }
}
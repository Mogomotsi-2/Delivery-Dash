using UnityEngine;
using System.Collections;

public class PlayerShield : MonoBehaviour
{
    [Header("Shield Settings")]
    public bool isShieldActive = false;
    public float defaultDuration = 5f;

    [Header("Visual Effect")]
    [SerializeField] private GameObject shieldVisual; 

    private Coroutine shieldCoroutine;

    void Start()
    {
        // Shield starts turned off
        if (shieldVisual != null) shieldVisual.SetActive(false);
    }

    public void ActivateShield(float duration)
    {
        // If the shield is already up, stop the old timer so they don't fight
        if (shieldCoroutine != null)
        {
            StopCoroutine(shieldCoroutine);
        }

        shieldCoroutine = StartCoroutine(ShieldTimer(duration));
    }

    private IEnumerator ShieldTimer(float duration)
    {
        isShieldActive = true;
        if (shieldVisual != null) shieldVisual.SetActive(true);

       

        // Wait for the power-up to run out
        yield return new WaitForSeconds(duration);

        isShieldActive = false;
        if (shieldVisual != null) shieldVisual.SetActive(false);

       
    }
}
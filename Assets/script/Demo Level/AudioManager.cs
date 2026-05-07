using System.Collections; // Required for Coroutines
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("----- Audio Source -----")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioSource SFXSource;

    [Header("----- Audio Clip -----")]
    public AudioClip background;
    public AudioClip countdown;
    public AudioClip crash;
    public AudioClip jump;
    public AudioClip wind;
    public AudioClip coinCollection;
    public AudioClip taxiHorn;
    public AudioClip fallingDeath;
    public AudioClip lightsOut;

    [Header("----- Fade Settings -----")]
    [SerializeField] private float fadeInDuration = 2.0f; // Time in seconds to reach max volume
    [Range(0f, 1f)]
    [SerializeField] private float targetVolume = 1.0f;    // The volume you want the music to end up at

    private void Start()
    {
        if (background != null && audioSource != null)
        {
            audioSource.clip = background;
            // Start the fade-in coroutine
            StartCoroutine(FadeInBackgroundMusic());
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (SFXSource != null && clip != null)
        {
            SFXSource.PlayOneShot(clip);
        }
    }

    // --- THE FADE-IN COROUTINE ---
    private IEnumerator FadeInBackgroundMusic()
    {
        // 1. Initialize the volume at 0 and start playing
        audioSource.volume = 0f;
        audioSource.Play();

        float currentTime = 0f;

        // 2. Gradually increase the volume over the duration
        while (currentTime < fadeInDuration)
        {
            currentTime += Time.deltaTime;

            // Mathematically interpolate the volume from 0 to targetVolume based on elapsed time
            audioSource.volume = Mathf.Lerp(0f, targetVolume, currentTime / fadeInDuration);

            yield return null; // Wait until the next frame before continuing the loop
        }

        // 3. Ensure we snap precisely to our target volume at the end
        audioSource.volume = targetVolume;
    }
}
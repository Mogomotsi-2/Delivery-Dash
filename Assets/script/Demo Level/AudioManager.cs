using System.Collections;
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
    [SerializeField] private float fadeInDuration = 2.0f; 
    [Range(0f, 1f)]
    [SerializeField] private float targetVolume = 1.0f;    

    private void Start()
    {
        if (background != null && audioSource != null)
        {
            audioSource.clip = background;
           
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

   
    private IEnumerator FadeInBackgroundMusic()
    {
        
        audioSource.volume = 0f;
        audioSource.Play();

        float currentTime = 0f;

        
        while (currentTime < fadeInDuration)
        {
            currentTime += Time.deltaTime;

            
            audioSource.volume = Mathf.Lerp(0f, targetVolume, currentTime / fadeInDuration);

            yield return null; 
        }

        
        audioSource.volume = targetVolume;
    }
}
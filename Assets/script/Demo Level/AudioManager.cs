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

    private void Start()
    {
        audioSource.clip = background;
        audioSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}

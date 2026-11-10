using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public class BurgerAudio : MonoBehaviour
{
    [Header("Audio Clips")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip ketchupSplat;
    [SerializeField] private AudioClip grillSteam;
    [SerializeField] private AudioClip ballLost;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.15f;

    [Range(0f, 1f)]
    [SerializeField] private float ketchupVolume = 0.5f;

    [Range(0f, 1f)]
    [SerializeField] private float steamVolume = 0.35f;

    [Range(0f, 1f)]
    [SerializeField] private float lossVolume = 0.6f;

    private AudioSource effectsSource;
    private AudioSource musicSource;

    private void Awake()
    {
        effectsSource = GetComponent<AudioSource>();
        effectsSource.playOnAwake = false;
        effectsSource.loop = false;
        effectsSource.spatialBlend = 0f;
        effectsSource.volume = 1f;

        GameObject musicObject = new GameObject("MusicSource");
        musicObject.transform.SetParent(transform, false);

        musicSource = musicObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;
    }

    private void OnEnable()
    {
        GameEvents.BrickDestroyed += PlayKetchup;
        GameEvents.BallHitPaddle += PlaySteam;
        GameEvents.BallLost += PlayLoss;

        musicSource.clip = backgroundMusic;
        musicSource.volume = musicVolume;

        if (backgroundMusic != null)
            musicSource.Play();
    }

    private void OnDisable()
    {
        GameEvents.BrickDestroyed -= PlayKetchup;
        GameEvents.BallHitPaddle -= PlaySteam;
        GameEvents.BallLost -= PlayLoss;

        if (musicSource != null)
            musicSource.Stop();

        if (effectsSource != null)
            effectsSource.Stop();
    }

    private void PlayKetchup(ImpactInfo info)
    {
        if (ketchupSplat != null)
            effectsSource.PlayOneShot(ketchupSplat, ketchupVolume);
    }

    private void PlaySteam(ImpactInfo info)
    {
        if (grillSteam != null)
            effectsSource.PlayOneShot(grillSteam, steamVolume);
    }

    private void PlayLoss()
    {
        if (ballLost != null)
            effectsSource.PlayOneShot(ballLost, lossVolume);
    }
}
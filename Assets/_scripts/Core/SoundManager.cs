using System.Collections.Generic;
using UnityEngine;

// Definición de una clase Serializable para almacenar AudioClip y otras propiedades
[System.Serializable]
public class AudioResource
{
    public AudioClip clip;
}

public class SoundManager : MonoBehaviour
{
    // Singleton
    public static SoundManager Instance { get; private set; }

    [Tooltip("El AudioSource prefab que se usará para el pool.")]
    public GameObject audioSourcePrefab;

    [Tooltip("Cantidad inicial de AudioSources en el pool.")]
    public int poolSize = 10;

    // Variables de audio
    [SerializeField] private AudioClip dashSound;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] private AudioClip messageSound, magicSound, pressButton, coinSound, healSound, pickUpWeaponExplosive, clickUISound, throwSound;
    [SerializeField] private AudioClip[] stepsSounds;
    [SerializeField] private AudioClip[] revolverShotSounds;
    [SerializeField] private AudioClip[] rifleShotSounds;
    [SerializeField] private AudioClip[] bulletImpactSounds;
    [SerializeField] private AudioClip[] hitSounds;

    private readonly Queue<AudioSource> audioSourcePool = new Queue<AudioSource>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        InitializePool();
    }

    private void InitializePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            CreateNewAudioSource();
        }
    }

    private AudioSource CreateNewAudioSource()
    {
        GameObject newAudioSourceObj = Instantiate(audioSourcePrefab, transform);
        AudioSource audioSource = newAudioSourceObj.GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSourcePool.Enqueue(audioSource);
        return audioSource;
    }

    private AudioSource GetAudioSourceFromPool()
    {
        if (audioSourcePool.Count > 0)
        {
            return audioSourcePool.Dequeue();
        }
        else
        {
            Debug.Log("Pool vacío, creando nuevo AudioSource.");
            return CreateNewAudioSource();
        }
    }

    private System.Collections.IEnumerator ReturnToPoolAfterDelay(AudioSource audioSource, float delay)
    {
        yield return new WaitForSeconds(delay);
        audioSourcePool.Enqueue(audioSource);
    }

    // Métodos para reproducir sonidos individuales
    public void PlayDashSound() => PlaySFX(dashSound);
    public void PlayCollectSound() => PlaySFX(collectSound);
    public void PlayExplosionSound() => PlaySFX(explosionSound);

    public void PlayShowMessage() => PlaySFX(messageSound);
    public void PlayShowNPC() => PlaySFX(magicSound);
    public void PlayPressButton() => PlaySFX(pressButton);
    public void PlayCoinSound() => PlaySFX(coinSound);
    public void PlayHeal() => PlaySFX(healSound);
    public void PlayPickUpWeaponExplosive() => PlaySFX(pickUpWeaponExplosive);
    public void PlayClickUI() => PlaySFX(clickUISound);
    public void PlayThrow() => PlaySFX(throwSound);


    // Método para reproducir sonidos aleatorios de un array
    public void PlayStepsSound() => PlayRandomSFX(stepsSounds);
    public void PlayRevolverShotSound() => PlayRandomSFX(revolverShotSounds);
    public void PlayRifleShotSound() => PlayRandomSFX(rifleShotSounds);
    public void PlayBulletImpactSound() => PlayRandomSFX(bulletImpactSounds);
    public void PlayHitSound() => PlayRandomSFX(hitSounds);
    

    // Método base para reproducir un AudioClip
    private void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        AudioSource audioSource = GetAudioSourceFromPool();
        audioSource.clip = clip;
        audioSource.Play();
        StartCoroutine(ReturnToPoolAfterDelay(audioSource, clip.length));
    }

    // Método para reproducir un AudioResource aleatorio de un array
    private void PlayRandomSFX(AudioClip[] sounds)
    {
        if (sounds == null || sounds.Length == 0) return;
        int randomIndex = Random.Range(0, sounds.Length);
        PlaySFX(sounds[randomIndex]);
    }
}
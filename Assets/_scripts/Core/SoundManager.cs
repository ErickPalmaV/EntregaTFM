using System.Collections;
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
    public GameObject backGroundPrefab;

    [Tooltip("Cantidad inicial de AudioSources en el pool.")]
    public int poolSize = 10;

    // Variables de audio
    [SerializeField] private AudioClip dashSound;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip combatSong;
    [SerializeField] private AudioClip messageSound, magicSound, pressButton, coinSound, healSound, pickUpWeaponExplosive, clickUISound, throwSound;
    [SerializeField] private AudioClip[] stepsSounds;
    [SerializeField] private AudioClip[] revolverShotSounds;
    [SerializeField] private AudioClip[] rifleShotSounds;
    [SerializeField] private AudioClip[] bulletImpactSounds;
    [SerializeField] private AudioClip[] hitSounds;
    [SerializeField] private AudioClip[] backgrounSongs;
    private readonly Queue<AudioSource> audioSourcePool = new Queue<AudioSource>();
    
    // AudioSource dedicado para la música de fondo
    private AudioSource backgroundAudioSource;
    private Coroutine backgroundMusicCoroutine;
    
   
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializePool();
            InitializeBackgroundMusic();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Iniciar la reproducción de la música de fondo
        PlayRandomBackgroundMusic();
    }

    private void InitializePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            CreateNewAudioSource();
        }
    }
    
    private void InitializeBackgroundMusic()
    {
        if (backGroundPrefab != null)
        {
            GameObject bgmObject = Instantiate(backGroundPrefab, transform);
            backgroundAudioSource = bgmObject.GetComponent<AudioSource>();
        }
        else
        {
            Debug.LogError("BackGroundPrefab no está asignado en el SoundManager.");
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

    private IEnumerator ReturnToPoolAfterDelay(AudioSource audioSource, float delay)
    {
        yield return new WaitForSeconds(delay);
        audioSourcePool.Enqueue(audioSource);
    }
    
    // Inicia la corutina para la música de fondo aleatoria
    public void PlayRandomBackgroundMusic()
    {
        if (backgroundMusicCoroutine != null)
        {
            StopCoroutine(backgroundMusicCoroutine);
        }
        backgroundMusicCoroutine = StartCoroutine(PlayBackgroundMusicRoutine());
    }

    // Corutina que gestiona la reproducción continua de música de fondo
    private IEnumerator PlayBackgroundMusicRoutine()
    {
        while (true)
        {
            if (backgrounSongs != null && backgrounSongs.Length > 0 && !backgroundAudioSource.isPlaying)
            {
                int randomIndex = Random.Range(0, backgrounSongs.Length);
                AudioClip backgroundClip = backgrounSongs[randomIndex];
                backgroundAudioSource.clip = backgroundClip;
                backgroundAudioSource.loop = false;
                backgroundAudioSource.Play();
                // Esperar a que la canción termine antes de pasar a la siguiente
                yield return new WaitForSeconds(backgroundClip.length);
            }
            else
            {
                // Si no hay canciones o ya se está reproduciendo, esperar un poco antes de volver a comprobar
                yield return new WaitForSeconds(1.0f);
            }
        }
    }

    // Método para iniciar la música de combate
    public void PlayCombatSong()
    {
        if (combatSong == null) return;
        
        // Detener la música de fondo normal
        if (backgroundMusicCoroutine != null)
        {
            StopCoroutine(backgroundMusicCoroutine);
        }
        backgroundAudioSource.Stop();
        
        // Reproducir la canción de combate en bucle
        backgroundAudioSource.clip = combatSong;
        backgroundAudioSource.loop = true;
        backgroundAudioSource.Play();
    }

    // Método para detener la música de combate y reanudar la normal
    public void StopCombatSong()
    {
        backgroundAudioSource.Stop();
        // Reanudar la música de fondo aleatoria
        PlayRandomBackgroundMusic();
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
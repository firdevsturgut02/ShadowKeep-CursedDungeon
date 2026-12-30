// Konum: Assets/Scripts/Managers/AudioManager.cs
//
// Hocam, müzik sahne değişince kesilmesin diye Singleton + DontDestroyOnLoad
// kullandım. Ses çalınacak anları GameEvents'ten öğreniyorum; hiçbir script
// AudioManager'ı doğrudan çağırmıyor.

using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;

    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Clips")]
    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip stoneClip;
    [SerializeField] private AudioClip arrowClip;
    [SerializeField] private AudioClip spellClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip loseClip;
    [SerializeField] private AudioClip alertClip;

    // İkinci kopya oluşursa hemen kapatıp siliyorum; kapalı olduğu için
    // olaylara abone olmuyor ve sesler iki kez çalmıyor.
    private void Awake()
    {
        if (instance != null)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        // Kaynaklar atanmadıysa kendim ekliyorum.
        if (musicSource == null) musicSource = gameObject.AddComponent<AudioSource>();
        if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();
    }

    private void Start()
    {
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.Play();
    }

    private void OnEnable()
    {
        GameEvents.OnCrystalCollected += PlayStone;
        GameEvents.OnOrbCollected += PlayStone;
        GameEvents.OnPlayerFired += PlayArrow;
        GameEvents.OnEnemyArrowFired += PlayArrow;
        GameEvents.OnSpellCast += PlaySpell;
        GameEvents.OnGameWon += PlayWin;
        GameEvents.OnPlayerDied += PlayLose;
        GameEvents.OnPlayerDetected += PlayAlert;
    }

    private void OnDisable()
    {
        GameEvents.OnCrystalCollected -= PlayStone;
        GameEvents.OnOrbCollected -= PlayStone;
        GameEvents.OnPlayerFired -= PlayArrow;
        GameEvents.OnEnemyArrowFired -= PlayArrow;
        GameEvents.OnSpellCast -= PlaySpell;
        GameEvents.OnGameWon -= PlayWin;
        GameEvents.OnPlayerDied -= PlayLose;
        GameEvents.OnPlayerDetected -= PlayAlert;
    }

    private void PlayStone(int scoreValue) => Play(stoneClip);
    private void PlayArrow() => Play(arrowClip);
    private void PlaySpell() => Play(spellClip);
    private void PlayWin() => Play(winClip);
    private void PlayLose() => Play(loseClip);
    private void PlayAlert() => Play(alertClip);

    // Atanmamış ses dosyası varsa sessizce geçiyorum.
    private void Play(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip);
    }
}

using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sources")]
    public AudioSource sfxSource;
    public AudioSource bgmSource;

    [Header("SFX")]
    public AudioClip attackSound;
    public AudioClip hitSound;
    public AudioClip buySound;
    public AudioClip deathSound;

    [Header("BGM")]
    public AudioClip exploreBGM;
    public AudioClip battleBGM;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        PlayExploreBGM();
    }

    // --------------------
    // SFX
    // --------------------
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip);
    }

    // --------------------
    // BGM
    // --------------------
    public void PlayExploreBGM()
    {
        PlayBGM(exploreBGM);
    }

    public void PlayBattleBGM()
    {
        PlayBGM(battleBGM);
    }

    private void PlayBGM(AudioClip clip)
    {
        if (clip == null || bgmSource == null) return;

        if (bgmSource.clip == clip) return;

        bgmSource.Stop();
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }
}
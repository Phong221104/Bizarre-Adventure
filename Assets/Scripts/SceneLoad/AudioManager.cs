using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music Clips")]
    [SerializeField] private AudioClip mainMenuMusic;
    [SerializeField] private AudioClip gameplayMusic;

    [Header("SFX Clips")]
    [SerializeField] private AudioClip clickButtonClip;
    [SerializeField] private AudioClip gameOverClip;
    [SerializeField] private AudioClip gameVictoryClip;
    [SerializeField] private AudioClip shootClip;

    [Header("Optional Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string musicVolumeParameter = "MusicVol";
    [SerializeField] private string sfxVolumeParameter = "SFXVol";

    [Header("Default Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float defaultMusicVolume = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float defaultSFXVolume = 1f;

    [Header("Music Transition")]
    [SerializeField] private bool fadeMusicWhenChangingClip = true;
    [SerializeField] private float musicFadeDuration = 0.25f;

    private Coroutine musicTransitionCoroutine;

    private const string MusicVolumeKey = "MusicVolume";
    private const string SFXVolumeKey = "SFXVolume";

    private const string MainMenuSceneName = "Main Menu";

    private const string MusicMutedKey = "MusicMuted";
    private const string SFXMutedKey = "SFXMuted";

    public static bool IsMusicMuted => PlayerPrefs.GetInt(MusicMutedKey, 0) == 1;
    public static bool IsSFXMuted => PlayerPrefs.GetInt(SFXMutedKey, 0) == 1;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ConfigureAudioSources();
        LoadSavedVolumes();
        ApplyMute();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    private void ConfigureAudioSources()
    {
        if (musicSource != null)
        {
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.spatialBlend = 0f;
        }

        if (sfxSource != null)
        {
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    // =========================================================
    // MUSIC
    // =========================================================

    private void PlayMusicForScene(string sceneName)
    {
        if (sceneName == MainMenuSceneName)
        {
            PlayMusic(mainMenuMusic);
            return;
        }

        if (IsGameplayScene(sceneName))
        {
            PlayMusic(gameplayMusic);
        }
    }

    private bool IsGameplayScene(string sceneName)
    {
        return sceneName == "Level 1" ||
               sceneName == "Level 2" ||
               sceneName == "Level 3" ||
               sceneName == "Level 4";
    }

    public void PlayMusic(AudioClip newClip)
    {
        if (musicSource == null || newClip == null)
            return;

        if (musicSource.clip == newClip && musicSource.isPlaying)
            return;

        if (musicTransitionCoroutine != null)
        {
            StopCoroutine(musicTransitionCoroutine);
        }

        if (fadeMusicWhenChangingClip)
        {
            musicTransitionCoroutine =
                StartCoroutine(ChangeMusicWithFade(newClip));
        }
        else
        {
            musicSource.clip = newClip;
            musicSource.volume = GetSavedMusicVolume();
            musicSource.Play();
        }
    }

    public void StopMusic()
    {
        if (musicSource == null)
            return;

        if (musicTransitionCoroutine != null)
        {
            StopCoroutine(musicTransitionCoroutine);
            musicTransitionCoroutine = null;
        }

        musicSource.Stop();
        musicSource.clip = null;
    }

    private IEnumerator ChangeMusicWithFade(AudioClip newClip)
    {
        float startVolume = musicSource.volume;
        float elapsed = 0f;

        while (elapsed < musicFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / musicFadeDuration);
            musicSource.volume = Mathf.Lerp(startVolume, 0f, t);

            yield return null;
        }

        musicSource.Stop();
        musicSource.clip = newClip;
        musicSource.Play();

        elapsed = 0f;
        float targetVolume = GetSavedMusicVolume();

        while (elapsed < musicFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / musicFadeDuration);
            musicSource.volume = Mathf.Lerp(0f, targetVolume, t);

            yield return null;
        }

        musicSource.volume = targetVolume;
        musicTransitionCoroutine = null;
    }

    // =========================================================
    // SFX
    // =========================================================

    public void PlayButtonClick()
    {
        PlaySFX(clickButtonClip);
    }

    public void PlayGameOver()
    {
        PlaySFX(gameOverClip);
    }

    public void PlayGameVictory()
    {
        PlaySFX(gameVictoryClip);
    }

    public void PlayShoot()
    {
        PlaySFX(shootClip);
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null)
            return;

        sfxSource.PlayOneShot(clip);
    }

    // =========================================================
    // VOLUME
    // =========================================================

    public void SetMusicVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat(MusicVolumeKey, volume);
        PlayerPrefs.Save();

        if (musicSource != null)
        {
            musicSource.volume = volume;
        }

        SetMixerVolume(musicVolumeParameter, volume);
    }

    public void SetSFXVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat(SFXVolumeKey, volume);
        PlayerPrefs.Save();

        if (sfxSource != null)
        {
            sfxSource.volume = volume;
        }

        SetMixerVolume(sfxVolumeParameter, volume);
    }

    private void SetMixerVolume(string parameterName, float linearVolume)
    {
        if (audioMixer == null)
            return;

        float decibelVolume;

        if (linearVolume <= 0.0001f)
        {
            decibelVolume = -80f;
        }
        else
        {
            decibelVolume = Mathf.Log10(linearVolume) * 20f;
        }

        audioMixer.SetFloat(parameterName, decibelVolume);
    }

    private void LoadSavedVolumes()
    {
        float musicVolume =
            PlayerPrefs.GetFloat(MusicVolumeKey, defaultMusicVolume);

        float sfxVolume =
            PlayerPrefs.GetFloat(SFXVolumeKey, defaultSFXVolume);

        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
        }

        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }

        SetMixerVolume(musicVolumeParameter, musicVolume);
        SetMixerVolume(sfxVolumeParameter, sfxVolume);
    }

    public void ToggleMusic()
    {
        PlayerPrefs.SetInt(MusicMutedKey, IsMusicMuted ? 0 : 1);
        PlayerPrefs.Save();
        ApplyMute();
    }

    public void ToggleSFX()
    {
        PlayerPrefs.SetInt(SFXMutedKey, IsSFXMuted ? 0 : 1);
        PlayerPrefs.Save();
        ApplyMute();
    }

    private void ApplyMute()
    {
        if (musicSource != null) musicSource.mute = IsMusicMuted;
        if (sfxSource != null) sfxSource.mute = IsSFXMuted;
    }

    private float GetSavedMusicVolume()
    {
        return PlayerPrefs.GetFloat(
            MusicVolumeKey,
            defaultMusicVolume
        );
    }

    public float GetMusicVolume()
    {
        return PlayerPrefs.GetFloat(
            MusicVolumeKey,
            defaultMusicVolume
        );
    }

    public float GetSFXVolume()
    {
        return PlayerPrefs.GetFloat(
            SFXVolumeKey,
            defaultSFXVolume
        );
    }
}
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource machineSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private AudioClip buttonClickClip;
    [SerializeField] private AudioClip leverPullClip;
    [SerializeField] private AudioClip machineRunningClip;
    [SerializeField] private AudioClip rewardClip;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float bgmVolume = 0.5f;

    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float machineVolume = 0.8f;

    private bool bgmEnabled = true;
    private bool sfxEnabled = true;
    private bool machineRunning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        SetupAudioSources();
    }

    private void Start()
    {
        PlayBGM();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void SetupAudioSources()
    {
        if (bgmSource != null)
        {
            bgmSource.clip = bgmClip;
            bgmSource.loop = true;
            bgmSource.volume = bgmVolume;
            bgmSource.playOnAwake = false;
        }

        if (sfxSource != null)
        {
            sfxSource.loop = false;
            sfxSource.volume = sfxVolume;
            sfxSource.playOnAwake = false;
        }

        if (machineSource != null)
        {
            machineSource.clip = machineRunningClip;
            machineSource.loop = true;
            machineSource.volume = machineVolume;
            machineSource.playOnAwake = false;
            machineSource.Stop();
        }

        machineRunning = false;
    }

    public void PlayBGM()
    {
        if (!bgmEnabled || bgmSource == null || bgmClip == null)
            return;

        if (!bgmSource.isPlaying)
            bgmSource.Play();
    }

    public void StopBGM()
    {
        if (bgmSource != null)
            bgmSource.Stop();
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClickClip);
    }

    public void PlayLeverPull()
    {
        PlaySFX(leverPullClip);
    }

    public void PlayReward()
    {
        PlaySFX(rewardClip);
    }

    public void PlayMachineRunning()
    {
        if (machineSource == null || machineRunningClip == null)
            return;

        machineSource.clip = machineRunningClip;
        machineSource.loop = true;
        machineSource.volume = machineVolume;

        if (!machineSource.isPlaying)
            machineSource.Play();

        machineRunning = true;
    }

    public void StopMachineRunning()
    {
        if (machineSource != null)
            machineSource.Stop();

        machineRunning = false;
    }

    public bool IsMachineRunning()
    {
        return machineRunning;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (!sfxEnabled || sfxSource == null || clip == null)
            return;

        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);

        if (bgmSource != null)
            bgmSource.volume = bgmVolume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);

        if (sfxSource != null)
            sfxSource.volume = sfxVolume;
    }

    public void SetMachineVolume(float volume)
    {
        machineVolume = Mathf.Clamp01(volume);

        if (machineSource != null)
            machineSource.volume = machineVolume;
    }

    public void ToggleBGM(bool enabled)
    {
        bgmEnabled = enabled;

        if (enabled)
            PlayBGM();
        else
            StopBGM();
    }

    public void ToggleSFX(bool enabled)
    {
        sfxEnabled = enabled;
    }
}
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private AudioSource sfxSource;
    private AudioClip coinClip;
    private AudioClip jumpClip;
    private AudioClip slideClip;
    private AudioClip powerUpClip;
    private AudioClip crashClip;

    public bool SoundEnabled { get; private set; } = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        SoundEnabled = PlayerPrefs.GetInt("Metro_SoundEnabled", 1) == 1;
        GenerateClips();
    }

    public void SetSoundEnabled(bool enabled)
    {
        SoundEnabled = enabled;
        PlayerPrefs.SetInt("Metro_SoundEnabled", enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void PlayCoin() => PlayClip(coinClip, 0.35f);
    public void PlayJump() => PlayClip(jumpClip, 0.35f);
    public void PlaySlide() => PlayClip(slideClip, 0.3f);
    public void PlayPowerUp() => PlayClip(powerUpClip, 0.45f);
    public void PlayCrash() => PlayClip(crashClip, 0.5f);

    private void PlayClip(AudioClip clip, float volume)
    {
        if (!SoundEnabled || clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, volume);
    }

    private void GenerateClips()
    {
        coinClip = CreateToneClip("SFX_Coin", 0.12f, 880f, 1320f);
        jumpClip = CreateToneClip("SFX_Jump", 0.16f, 280f, 560f);
        slideClip = CreateToneClip("SFX_Slide", 0.18f, 340f, 140f);
        powerUpClip = CreateToneClip("SFX_PowerUp", 0.28f, 520f, 1040f);
        crashClip = CreateNoiseClip("SFX_Crash", 0.25f);
    }

    private AudioClip CreateToneClip(string clipName, float duration, float startFreq, float endFreq)
    {
        int sampleRate = 22050;
        int sampleCount = Mathf.FloorToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];

        float phase = 0f;
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleCount;
            float freq = Mathf.Lerp(startFreq, endFreq, t);
            phase += 2f * Mathf.PI * freq / sampleRate;
            float envelope = 1f - t;
            samples[i] = Mathf.Sin(phase) * envelope * 0.5f;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip CreateNoiseClip(string clipName, float duration)
    {
        int sampleRate = 22050;
        int sampleCount = Mathf.FloorToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleCount;
            float envelope = (1f - t) * (1f - t);
            samples[i] = Random.Range(-1f, 1f) * envelope * 0.6f;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}

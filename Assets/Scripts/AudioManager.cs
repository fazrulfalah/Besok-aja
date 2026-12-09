using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Pasang di satu GameObject kosong bernama "AudioManager".
// AudioSource dibuat otomatis kalau slot-nya dibiarkan kosong.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Source (opsional, dibuat otomatis kalau kosong)")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("BGM yang diputar saat game mulai")]
    [SerializeField] private AudioClip startingBGM;

    [Header("Volume")]
    [Range(0f, 1f)] [SerializeField] private float bgmVolume = 0.5f;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }

        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.volume = bgmVolume;

        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
    }

    private void Start()
    {
        if (startingBGM != null)
        {
            PlayBGM(startingBGM);
        }
    }

    // Bisa dipanggil dari Inspector (UnityEvent) maupun dari script lain.
    public void PlayBGM(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        // Kalau lagu yang sama sedang diputar, biarkan saja
        if (bgmSource.clip == clip && bgmSource.isPlaying)
        {
            return;
        }

        bgmSource.clip = clip;
        bgmSource.volume = bgmVolume;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void SetBGMVolume(float value)
    {
        bgmVolume = Mathf.Clamp01(value);

        if (bgmSource != null)
        {
            bgmSource.volume = bgmVolume;
        }
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
    }

    // Supaya slider Volume di Inspector langsung terdengar saat game berjalan
    private void OnValidate()
    {
        if (bgmSource != null)
        {
            bgmSource.volume = bgmVolume;
        }
    }
}
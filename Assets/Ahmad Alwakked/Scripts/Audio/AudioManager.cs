// Speelt geluidjes en muziek af en onthoudt de instellingen (aan/uit en volume).
using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource sfxSource;
    [SerializeField] AudioSource musicSource;

    bool musicRequested;   // de game wil nu muziek horen (alleen tijdens het spelen)

    public bool MusicOn { get; private set; } = true;
    public bool SoundOn { get; private set; } = true;
    public float MusicVolume { get; private set; } = 1f;
    public float SoundVolume { get; private set; } = 1f;

    // Wordt afgevuurd als een instelling verandert (voor de knoppen en het instellingenmenu).
    public event Action SettingsChanged;

    void Awake()
    {
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        sfxSource.playOnAwake = false;
        musicSource.clip = Synth.Music();
    }

    public void PlaySfx(AudioClip clip)
    {
        if (clip == null || !SoundOn) return;
        sfxSource.PlayOneShot(clip);
    }

    // Een jingle (winnen/verliezen) hoor je ook als alleen de muziek aanstaat.
    public void PlayJingle(AudioClip clip)
    {
        if (clip == null || !(MusicOn || SoundOn)) return;
        sfxSource.PlayOneShot(clip);
    }

    public void StartMusic()
    {
        musicRequested = true;
        musicSource.volume = MusicVolume;
        if (MusicOn && !musicSource.isPlaying) musicSource.Play();
    }

    public void StopMusic()
    {
        musicRequested = false;
        musicSource.Stop();
    }

    public void ToggleMusic()
    {
        MusicOn = !MusicOn;
        if (MusicOn && musicRequested) StartMusic(); else if (!MusicOn) musicSource.Stop();
        SettingsChanged?.Invoke();
    }

    public void ToggleSound()
    {
        SoundOn = !SoundOn;
        SettingsChanged?.Invoke();
    }

    public void SetMusicVolume(float v)
    {
        MusicVolume = v;
        musicSource.volume = v;
    }

    public void SetSoundVolume(float v)
    {
        SoundVolume = v;
        sfxSource.volume = v;
    }
}

using System;
using UnityEngine;

public enum VolumeType
{
    Music,
    Sound
}

public static class VolumeSettings
{
    private const string MusicKey = "MusicVolume";
    private const string SoundKey = "SoundVolume";

    public static event Action Changed;

    public static float Music => PlayerPrefs.GetFloat(MusicKey, 1f);
    public static float Sound => PlayerPrefs.GetFloat(SoundKey, 1f);

    public static float Get(VolumeType type)
    {
        return type == VolumeType.Music ? Music : Sound;
    }

    public static void Set(VolumeType type, float value)
    {
        PlayerPrefs.SetFloat(type == VolumeType.Music ? MusicKey : SoundKey, Mathf.Clamp01(value));
        PlayerPrefs.Save();
        Changed?.Invoke();
    }
}

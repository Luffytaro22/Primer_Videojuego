using System.Collections.Generic;
using UnityEngine;

public enum AudioVolumeChannel
{
    Music,
    SoundEffects
}

public static class AudioVolumeSettings
{
    private const string MusicPreferenceKey = "audio.musicVolume";
    private const string SoundEffectsPreferenceKey = "audio.soundEffectsVolume";
    private const float DefaultVolume = 1f;

    private sealed class RegisteredSource
    {
        public AudioVolumeChannel Channel;
        public float BaseVolume;
    }

    private static readonly Dictionary<AudioSource, RegisteredSource> Sources =
        new Dictionary<AudioSource, RegisteredSource>();

    private static float musicVolume = LoadVolume(MusicPreferenceKey);
    private static float soundEffectsVolume = LoadVolume(SoundEffectsPreferenceKey);

    public static float MusicVolume => musicVolume;
    public static float SoundEffectsVolume => soundEffectsVolume;

    public static void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(MusicPreferenceKey, musicVolume);
        ApplyVolumeToChannel(AudioVolumeChannel.Music);
    }

    public static void SetSoundEffectsVolume(float volume)
    {
        soundEffectsVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(SoundEffectsPreferenceKey, soundEffectsVolume);
        ApplyVolumeToChannel(AudioVolumeChannel.SoundEffects);
    }

    public static void RegisterSource(AudioSource source, AudioVolumeChannel channel)
    {
        if (source == null)
        {
            return;
        }

        if (Sources.TryGetValue(source, out RegisteredSource registeredSource))
        {
            registeredSource.Channel = channel;
            ApplyVolume(source, registeredSource);
            return;
        }

        registeredSource = new RegisteredSource
        {
            Channel = channel,
            BaseVolume = source.volume
        };
        Sources.Add(source, registeredSource);
        ApplyVolume(source, registeredSource);
    }

    public static void UnregisterSource(AudioSource source)
    {
        if (source == null || !Sources.TryGetValue(source, out RegisteredSource registeredSource))
        {
            return;
        }

        source.volume = registeredSource.BaseVolume;
        Sources.Remove(source);
    }

    private static float LoadVolume(string preferenceKey)
    {
        return Mathf.Clamp01(PlayerPrefs.GetFloat(preferenceKey, DefaultVolume));
    }

    private static void ApplyVolumeToChannel(AudioVolumeChannel channel)
    {
        var staleSources = new List<AudioSource>();
        foreach (KeyValuePair<AudioSource, RegisteredSource> entry in Sources)
        {
            if (entry.Key == null)
            {
                staleSources.Add(entry.Key);
            }
            else if (entry.Value.Channel == channel)
            {
                ApplyVolume(entry.Key, entry.Value);
            }
        }

        foreach (AudioSource staleSource in staleSources)
        {
            Sources.Remove(staleSource);
        }
    }

    private static void ApplyVolume(AudioSource source, RegisteredSource registeredSource)
    {
        source.volume = registeredSource.BaseVolume * GetChannelVolume(registeredSource.Channel);
    }

    private static float GetChannelVolume(AudioVolumeChannel channel)
    {
        return channel == AudioVolumeChannel.Music ? musicVolume : soundEffectsVolume;
    }
}

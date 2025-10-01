using UnityEngine.Audio;
using System;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class AudioManagerCS : MonoBehaviour
{
    public static AudioManagerCS instance;
    public Sound[] sounds;

    [Range(0f, 1f)]
    public float masterVolume = 1f;

    private bool musicMuted;
    private bool sfxMuted;

    void Awake()
    {
        // Singleton setup
        if (instance != null)
        {
            DestroyImmediate(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        // Load saved settings
        masterVolume = PlayerPrefs.GetFloat("masterVolume", 1f);
        musicMuted = PlayerPrefs.GetInt("musicVolume", 1) == 0;
        sfxMuted = PlayerPrefs.GetInt("sfxVolume", 1) == 0;

        // Initialize AudioSources
        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume * masterVolume;
            s.source.pitch = s.pitch;
            s.source.loop = s.isLoop;

            // Apply mute state
            if (s.IsTag(Sound.SoundTag.music) && musicMuted) s.Mute(true);
            if (s.IsTag(Sound.SoundTag.sfx) && sfxMuted) s.Mute(true);
        }
    }

    #region Play Controls
    public void Play(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null) return;

        s.source.volume = s.volume * masterVolume;
        s.source.Play();
    }

    public void Stop(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null) return;
        s.source.Stop();
    }

    public void Pause(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null) return;
        s.source.Pause();
    }

    public void UnPause(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null) return;
        s.source.UnPause();
    }

    public void PlayOneShot(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null) return;
        s.source.PlayOneShot(s.clip, s.volume * masterVolume);
    }
    #endregion

    #region Mute / Volume
    public void MuteSFX()
    {
        sfxMuted = !sfxMuted;
        ToggleTag(Sound.SoundTag.sfx, sfxMuted);
        PlayerPrefs.SetInt("sfxVolume", sfxMuted ? 0 : 1);
    }

    public void MuteMusic()
    {
        musicMuted = !musicMuted;
        ToggleTag(Sound.SoundTag.music, musicMuted);
        PlayerPrefs.SetInt("musicVolume", musicMuted ? 0 : 1);
    }

    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        foreach (Sound s in sounds)
        {
            s.source.volume = s.volume * masterVolume;
        }
        PlayerPrefs.SetFloat("masterVolume", masterVolume);
    }

    private List<Sound> GetSoundsOfTag(Sound.SoundTag tag)
    {
        var list = new List<Sound>();
        foreach (Sound s in sounds)
            if (s.IsTag(tag)) list.Add(s);
        return list;
    }

    private void ToggleTag(Sound.SoundTag tag, bool mute)
    {
        foreach (Sound s in GetSoundsOfTag(tag))
            s.Mute(mute);
    }
    #endregion

    #region Fade
    public void FadeOut(string name, float duration)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null || !s.source.isPlaying) return;

        s.source.DOFade(0f, duration).OnComplete(() =>
        {
            s.source.Stop();
            s.source.volume = s.volume * masterVolume; // reset
        });
    }

    public void FadeIn(string name, float duration)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null) return;

        s.source.volume = 0;
        s.source.Play();
        s.source.DOFade(s.volume * masterVolume, duration);
    }
    #endregion
}

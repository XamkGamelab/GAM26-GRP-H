using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO.Compression;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;    // Static instance to easily access the code from anywhere
    public Sound[] musicSounds, sfxSounds, textSounds;
    public AudioSource musicSource, sfxSource, textSource;

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayMusic("BGM");
    }
    public void PlayMusic(string name)
    {
        Sound sound = Array.Find(musicSounds, x => x.name == name);

        if (sound == null)
            Debug.Log("Music not found :/");

        else
        {
            musicSource.clip = sound.clip;
            musicSource.Play();
        }
    }

    public void PlaySFX(string name)
    {
        Sound sound = Array.Find(sfxSounds, x => x.name == name);

        if (sound == null)
        {
            Debug.Log("Sound not found :/");
        }    
        else
        {
            sfxSource.PlayOneShot(sound.clip);
        }
    }

    public void PlayText(string name)
    {
        Sound sound = Array.Find(textSounds, x => x.name == name);

        if (sound == null)
        {
            Debug.Log("Text sound not found :/");
        }    
        else
        {
            textSource.PlayOneShot(sound.clip);
        }
    }
    public void MusicVolume(float volume)
    {
        musicSource.volume = volume;
    }
    public void SFXVolume(float volume)
    {
        sfxSource.volume = volume;
    }
    public void TextVolume(float volume)
    {
        textSource.volume = volume;
    }
    
    /*
    public void ToggleMusic()
    {
        musicSource.mute = !musicSource.mute;
    }
    public void ToggleSFX()
    {
        sfxSource.mute = !sfxSource.mute;
    }
    public void ToggleText()
    {
        textSource.mute = !textSource.mute;
    }
    */


}

// Shoutout to Rehope Games' Unity audio manager tutorial
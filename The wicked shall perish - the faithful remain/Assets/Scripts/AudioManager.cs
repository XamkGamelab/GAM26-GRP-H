using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System;
using System.IO.Compression;

public class AudioManager : MonoBehaviour
{
    [SerializeField] public Slider musicSlider;
    [SerializeField] public Slider sfxSlider;
    [SerializeField] public Slider textSlider;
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
        if (!PlayerPrefs.HasKey("musicVolume") || 
            !PlayerPrefs.HasKey("sfxVolume") ||
            !PlayerPrefs.HasKey("textVolume"))      // If there isn't previous saved values, set volume to default
            {
                PlayerPrefs.SetFloat("musicVolume", musicSlider.value);
                PlayerPrefs.SetFloat("sfxVolume", sfxSlider.value);
                PlayerPrefs.SetFloat("textVolume", textSlider.value);
            }
            else
            {
                Load();
            }
        PlayMusic("BGM");
    }

    public void ChangeVolume()
        {
            AudioListener.volume = musicSlider.value;
            AudioListener.volume = sfxSlider.value;
            AudioListener.volume = textSlider.value;
            Save();
            Debug.Log($"Music volume: {musicSlider.value}, sfx volume: {sfxSlider.value}, text volume: {textSlider.value}");
        }

    private void Load()
    {
        musicSlider.value = PlayerPrefs.GetFloat("musicVolume");
        sfxSlider.value = PlayerPrefs.GetFloat("sfxVolume");
        textSlider.value = PlayerPrefs.GetFloat("textVolume");
    }

    private void Save()
    {
        PlayerPrefs.SetFloat("musicVolume", musicSlider.value);
        PlayerPrefs.SetFloat("sfxVolume", sfxSlider.value);
        PlayerPrefs.SetFloat("textVolume", textSlider.value);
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
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using System.Collections;
using System.Collections.Generic;
using System;
using System.IO.Compression;

public class AudioManager : MonoBehaviour
{
	public static AudioManager Instance;    // Static instance to easily access the code from anywhere
	
	public AudioMixer audioMixer;

	private AudioMixerGroup musicGroup;
    private AudioMixerGroup sfxGroup;
    private AudioMixerGroup textGroup;


	[SerializeField] public Slider masterSlider;
	[SerializeField] public Slider musicSlider;
	[SerializeField] public Slider sfxSlider;
	[SerializeField] public Slider textSlider;
	
	public AudioSource musicSource, sfxSource, textSource;
	// Handles to the AudioMixerGroups

	public Sound[] musicSounds, sfxSounds, textSounds;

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
		/*
		// Find the AudioMixerGroups and set the output of the AudioSources to them
        musicGroup = audioMixer.FindMatchingGroups("BGM")[0];
        musicSource.outputAudioMixerGroup = musicGroup;

        sfxGroup = audioMixer.FindMatchingGroups("SFX")[0];
        sfxSource.outputAudioMixerGroup = sfxGroup;

        textGroup = audioMixer.FindMatchingGroups("Text")[0];
        textSource.outputAudioMixerGroup = textGroup;
		*/
		// do we have saved volume player prefs?
		if(PlayerPrefs.HasKey("MasterVol"))
		{
			// set the mixer volume levels based on the saved player prefs
			audioMixer.SetFloat("MasterVol", PlayerPrefs.GetFloat("MasterVol"));
			audioMixer.SetFloat("MusicVol", PlayerPrefs.GetFloat("MusicVol"));
			audioMixer.SetFloat("SfxVol", PlayerPrefs.GetFloat("SfxVol"));
			audioMixer.SetFloat("TextVol", PlayerPrefs.GetFloat("TextVol"));
			//SetSliders();
			UpdateMasterVolume();
			UpdateMusicVolume();
			UpdateSFXVolume();
			UpdateTextVolume();
		}
		// otherwise just set the sliders
		else
		{
			//SetSliders();
			UpdateMasterVolume();
			UpdateMusicVolume();
			UpdateSFXVolume();
			UpdateTextVolume();
		}
		PlayMusic("BGM");
	}
		// set the slider values to be the saved volume settings
	void SetSliders ()
	{
		masterSlider.value = PlayerPrefs.GetFloat("MasterVol");
		musicSlider.value = PlayerPrefs.GetFloat("MusicVol");
		sfxSlider.value = PlayerPrefs.GetFloat("SfxVol");
		textSlider.value = PlayerPrefs.GetFloat("TextVol");
	}

	// called when we update the master slider
	public void UpdateMasterVolume()
	{
		audioMixer.SetFloat("MasterVol", masterSlider.value);	// set the MasterVolume exposure parameter to be the masterSlider‘s value
		PlayerPrefs.SetFloat("MasterVol", masterSlider.value);	// save it in PlayerPrefs using SetFloat
	}
   // called when we update the music slider
	public void UpdateMusicVolume()
	{
		audioMixer.SetFloat("MusicVol", musicSlider.value);
		PlayerPrefs.SetFloat("MusicVol", musicSlider.value);
	}
	// called when we update the sfx slider
	public void UpdateSFXVolume()
	{
		audioMixer.SetFloat("SfxVol", sfxSlider.value);
		PlayerPrefs.SetFloat("SfxVol", sfxSlider.value);
	}
	// called when we update the text slider
	public void UpdateTextVolume()
	{
		audioMixer.SetFloat("TextVol", textSlider.value);
		PlayerPrefs.SetFloat("TextVol", textSlider.value);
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
}

// Shoutout to https://gamedevacademy.org/unity-audio-settings-tutorial/
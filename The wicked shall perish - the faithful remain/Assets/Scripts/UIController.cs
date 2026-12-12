using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIController : MonoBehaviour
{
    public Slider _musicSlider, _sfxSlider, _textSlider;
    [SerializeField] private TextMeshProUGUI musicTxt;
    [SerializeField] private TextMeshProUGUI sfxTxt;
    [SerializeField] private TextMeshProUGUI textTxt;
/*
    public void ToggleMusic()
    {
        AudioManager.Instance.ToggleMusic();
    }

    public void ToggleSFX()
    {
        AudioManager.Instance.ToggleSFX();
    }
    public void ToggleText()
    {
        AudioManager.Instance.ToggleText();
    }
*/
    public void MusicVolume()
    {
        AudioManager.Instance.MusicVolume(_musicSlider.value);
    }

    public void SFXVolume()
    {
        AudioManager.Instance.SFXVolume(_sfxSlider.value);
    }
    public void TextVolume()
    {
        AudioManager.Instance.TextVolume(_sfxSlider.value);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        musicTxt.SetText(_musicSlider.value.ToString());
        sfxTxt.SetText(_sfxSlider.value.ToString());
        textTxt.SetText(_textSlider.value.ToString());
    }
}

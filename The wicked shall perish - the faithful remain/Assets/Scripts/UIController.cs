using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIController : MonoBehaviour
{
    [Header("Canvases")]
    
    //[SerializeField] private GameObject dialogueManager;
    //[SerializeField] private GameObject gameManager;
    //[SerializeField] private GameObject globalResources;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject gameMenu;
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private GameObject creditsMenu;    


    [Header("Open Buttons")]

    [SerializeField] private Button openGameBtn;    
    [SerializeField] private Button openSettingsBtn;      
    [SerializeField] private Button openCreditsBtn;
    
    //[SerializeField] private Button openSettingsInGameBtn;
    [SerializeField] private Button openMenuInGameBtn;
    [SerializeField] private Button openMenuViaResetBtn;


    [Header("Close Buttons")]

    [SerializeField] private Button closeSettingsBtn;
    //[SerializeField] private Button closeSettingsInGameBtn;
    [SerializeField] private Button closeCreditsBtn;
    [SerializeField] private Button closeGameViaMenuBtn;
    [SerializeField] private Button closeGameViaSettingsBtn;

    //private bool menuOpen = true;
    //private bool gameOpen = false;
    //private bool settingsOpen = false;
    //private bool creditsOpen = false;

#region open buttons
    void Start()
    { 
        openGameBtn.onClick.AddListener(() =>
        {
            //mainMenu.SetActive(false);
            gameMenu.SetActive(true);
            //dialogueManager.SetActive(true);
            //gameManager.SetActive(true);
            //globalResources.SetActive(true);
        });
        openSettingsBtn.onClick.AddListener(() =>
        {
            //mainMenu.SetActive(false);
            settingsMenu.SetActive(true);
        });
        openCreditsBtn.onClick.AddListener(() =>
        {
            //mainMenu.SetActive(false);
            creditsMenu.SetActive(true);
        });       

        /*openSettingsInGameBtn.onClick.AddListener(() =>
        {
            gameMenu.SetActive(false);
            settingsMenu.SetActive(true);
        });*/
        openMenuInGameBtn.onClick.AddListener(() =>
        {
            mainMenu.SetActive(true);
            gameMenu.SetActive(false);
            //dialogueManager.SetActive(false);
            //gameManager.SetActive(false);
            //globalResources.SetActive(false);
        });
        openMenuViaResetBtn.onClick.AddListener(() =>
        {
            mainMenu.SetActive(true);
            gameMenu.SetActive(false);
            //dialogueManager.SetActive(false);
            //gameManager.SetActive(false);
            //globalResources.SetActive(false);
        });
#endregion

#region close buttons

        closeSettingsBtn.onClick.AddListener(() =>
        {
            //mainMenu.SetActive(true);
            settingsMenu.SetActive(false);
        });
        closeCreditsBtn.onClick.AddListener(() =>
        {
            //mainMenu.SetActive(false);
            creditsMenu.SetActive(false);
        });

        /*closeSettingsInGameBtn.onClick.AddListener(() =>
        {
            gameMenu.SetActive(true);
            settingsMenu.SetActive(false);
        });
        // this getting too complicated so you're not getting this quality of life feature for the sake of my mental health lol
        */
        closeGameViaSettingsBtn.onClick.AddListener(() =>
        {
            gameMenu.SetActive(false);
            //settingsMenu.SetActive(true);
        });                
        closeGameViaMenuBtn.onClick.AddListener(() =>
        {
            gameMenu.SetActive(false);
            //mainMenu.SetActive(true);
        });
#endregion        
        /*
        openMenuBtn.onClick.AddListener(ToggleMainMenu);
        openGameBtn.onClick.AddListener(ToggleGameMenu);

        openSettingsBtn.onClick.AddListener(ToggleSettingsMenu);
        openSettingsInGameBtn.onClick.AddListener(ToggleSettingsMenu);
        openCreditsBtn.onClick.AddListener(ToggleCreditsMenu);      

        closeSettingsBtn.onClick.AddListener(ToggleSettingsMenu);
        closeCreditsBtn.onClick.AddListener(ToggleCreditsMenu);
        
        //closeGameMenuBtn.onClick.AddListener(() => gameMenu.SetActive(false));
        //closeGameSettingsBtn.onClick.AddListener(() => gameMenu.SetActive(false));
        */
    }
    /*
    public void ToggleMainMenu()
    {
        if (menuOpen)
        {
            mainMenu.SetActive(false);
            menuOpen = false;
        }
        else
        {
            mainMenu.SetActive(true);
            menuOpen = true;
            if (gameOpen)
            {
                gameOpen = false;
            }
            else
            {
                return;
            }
        }
    }

    public void ToggleSettingsMenu()
    {
        if (settingsOpen)
        {
            settingsMenu.SetActive(false);
            settingsOpen = false;
        }
        else
        {
            settingsMenu.SetActive(true);
            settingsOpen = true;
            if (gameOpen)
            {
                gameOpen = false;
            }
            else
            {
                return;
            }
        }
    }
    
    public void ToggleGameMenu()
    {
        if (gameOpen)
        {
            gameMenu.SetActive(false);
            gameOpen = false;
        }
        else
        {
            gameMenu.SetActive(true);
            gameOpen = true;
            if (menuOpen)
            {
                menuOpen = false;
            }
            else
            {
                return;
            }
        }
    }
    public void ToggleCreditsMenu()
    {
        if (creditsOpen)
        {
            creditsMenu.SetActive(false);
            creditsOpen = false;
        }
        else
        {
            creditsMenu.SetActive(true);
            creditsOpen = true;
            if (menuOpen)
            {
                menuOpen = false;
            }
            else
            {
                menuOpen = true;
            }
        }
    }
*/
/*
    
    private void ToggleCreditsMenu()
        {
            if (creditsOpen)
            {
                creditsMenu.SetActive(false);
                creditsOpen = false;
            }
            else
            {
                creditsMenu.SetActive(true);
                creditsOpen = true;
            }
        }
/*
    /*    
        public Slider _musicSlider, _sfxSlider, _textSlider;
        [SerializeField] private TextMeshProUGUI musicTxt;
        [SerializeField] private TextMeshProUGUI sfxTxt;
        [SerializeField] private TextMeshProUGUI textTxt;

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
        */
}

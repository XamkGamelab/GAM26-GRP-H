using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] string gameSceneName;
    [SerializeField] string settingsSceneName;
    [SerializeField] string menuSceneName;

    public void Play()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void Settings()
    {
        SceneManager.LoadScene(settingsSceneName);
    }
    public void Menu()
    {
        SceneManager.LoadScene(menuSceneName);
    }

    public void Exit()
    {
        Application.Quit();
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
        #endif
    }
}

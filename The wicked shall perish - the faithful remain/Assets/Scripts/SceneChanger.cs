using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] string mainSceneName;
    [SerializeField] string testSceneName;

    public void MainScene()
    {
        SceneManager.LoadScene(mainSceneName);
    }

    public void TestScene()
    {
        SceneManager.LoadScene(testSceneName);
    }

    public void Exit()
    {
        Application.Quit();
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
        #endif
    }
}

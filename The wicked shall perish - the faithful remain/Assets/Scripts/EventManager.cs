using UnityEngine;
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;


[System.Serializable]
public class EventManager 
{
    public int playerID;
    public int sessionID;
    public float timestamp;
    public int experimentID;
    string eventName;

    public const string PlayerPrefsKeyName = "SavedGameData"; 
    

    void Start()
    {
        //GlobalResources.OnCurrencyEarned += HandleCurrencyEarnEvent;
    }
    
    /*struct EventData()
    {
        //????
    }*/
    
    public void SaveToPlayerPrefs()
    {
        string Json = JsonUtility.ToJson(this);

        PlayerPrefs.SetString(PlayerPrefsKeyName, Json);
        PlayerPrefs.Save();
    }
}

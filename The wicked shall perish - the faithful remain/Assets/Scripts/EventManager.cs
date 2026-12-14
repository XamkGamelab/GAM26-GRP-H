using Newtonsoft.Json;
using UnityEngine;
using System;
using System.Collections.Generic;
//using UnityEditor.Overlays;



[System.Serializable]
public class EventManager 
{
    private const string eventDataSaveKey = "eventData";

    public int playerID;
    public int sessionID;
    public float timestamp;
    public int experimentID;
    string eventName;

    
    //EventManager GameManager = new EventManager();
    
    

    void Start()
    {
        GameManager.playerCreated += SaveData;
        GameManager.sessionStarted += SaveData;
        //GameManager.OnUpdateTrackedPlaytime += SaveData;
        Upgrades.OnUpgradePurchased += SaveData;
        //Upgrades.OnFaithUpgradePurchased += SaveData
        //Upgrades.OnFoodUpgradePurchased += SaveData;
        //Upgrades.OnHousingUpgradePurchased += SaveData;
        //Upgrades.OnMilitiaUpgradePurchased += SaveData;
        //Upgrades.OnMoneyUpgradePurchased += SaveData;
        //Upgrades.OnPopulationUpgradePurchased += SaveData;
        GlobalResources.OnCurrencyEarned += SaveData;


        //GlobalResources.OnCurrencyEarned += HandleCurrencyEarnEvent;
    }
    
    private void SaveData(string eventName, Dictionary<string, object> otherVariables = null)
    {
        EventData eventData = new()
        {
            eventName = eventName,
            playerId = GameManager.PlayerId,
            sessionID = GameManager.SessionId,
            timeStamp = DateTime.Now,
            otherVariables = otherVariables

        };
        string dataAsString = JsonConvert.SerializeObject(eventData) + '\n';
        string totalData = PlayerPrefs.GetString(eventDataSaveKey) + dataAsString;
        Debug.Log(totalData);
        PlayerPrefs.SetString(eventDataSaveKey, totalData);
    }
   [Serializable]
    public struct EventData
    {
        public string eventName;
        public string playerId;
        public long sessionID;
        public DateTime timeStamp;
        [SerializeField] public Dictionary<string, object> otherVariables;
    }
    
    
}

using TMPro;
using UnityEngine;
using System;
using System.Collections.Generic;

using UnityEngine.UI;
using System.Reflection.Metadata;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    GlobalResources globalResources;
    public TextMeshProUGUI incomeText;
    [SerializeField] Upgrades[] upgrades;

    public static event Action<string, Dictionary<string, object>> playerCreated;
    public static event Action<string, Dictionary<string, object>> sessionStarted;
    //public static event Action<string, Dictionary<string, object>> OnUpdateTrackedPlaytime;

    public static string PlayerId { get; private set; }
    public static long SessionId { get; private set; }
    private bool playtimeStarted = false;
    private float totalPlaytimeForCurrentPlayer = 0.0f;


    public string playerId = "hfosdfldmfs";
    //float lastFaithValue = 0;


    private void Awake()
    {
        if (instance == null)
        {
            DontDestroyOnLoad(gameObject);
            instance = this;
            
            //Debug.Log("instance");
            

        }else
        {
            Destroy(gameObject);
            Debug.LogWarning("destroyed game manager");
            
        }
    }


    void Start()
    {
        playerId = "hfosdfldmfs";
        SessionId = DateTime.Now.Ticks;
        playtimeStarted = true;
        playerCreated?.Invoke("playerCreatedEvent", null);
        sessionStarted?.Invoke("sessionStartedEvent", null);
    }

    
    void Update()
    {
        if (playtimeStarted)
            totalPlaytimeForCurrentPlayer += Time.deltaTime;
        
        //IdleCalculate();
    }

    public void OApplicationQuit()
    {
        StopAllCoroutines();
    }




    /*void IdleCalculate()
    {
        float sum = 0;
        foreach (var Upgrades in upgrades)
        {
            sum += Upgrades.CalculateFaithPerSecond();
        }
        incomeText.text = lastFaithValue.ToString() + "/S";
        lastFaithValue = sum;
    }*/

    public bool PurchaseActionFaith(float cost)
    {
        if (GlobalResources.faithCount >= cost)
        {
           GlobalResources.faithCount -= cost;
            return true;
        }
        return false;
    }
    public bool PurchaseActionMoney(float cost)
    {
        if (GlobalResources.moneyCount >= cost)
        {
            GlobalResources.moneyCount -= cost;
            return true;
        }
        return false;
    }

   
}

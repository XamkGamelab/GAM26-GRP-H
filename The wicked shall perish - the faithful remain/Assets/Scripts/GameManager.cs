using TMPro;
using UnityEngine;
using System;
using System.Collections.Generic;

using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    GlobalResources globalResources;
    public TextMeshProUGUI incomeText;
    [SerializeField] Upgrades[] upgrades;

    public static event Action<string, Dictionary<string, object>> PlayerCreated;
    public static event Action<string, Dictionary<string, object>> SessionStarted;

    public static string PlayerId { get; private set; }
    public static long SessionId { get; private set; }
    

    //float lastFaithValue = 0;

    void Start()
    {
      SessionId = DateTime.Now.Ticks;  
    }

    
    void Update()
    {
        
        
        //IdleCalculate();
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

using System.Collections;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
//using Mono.Cecil;
using System.Resources;

public class GlobalResources : MonoBehaviour
{
    public static GlobalResources instance;
    //Hidden static float
    public static float faithCount;
    public static float populationCount;
    public static float moneyCount;
    public static float foodCount;
    public static float housingCount;
    public static float militiaCount;
    public static float hereticCount;

    //Visible float
    [Header("Resources")]
    public float InternalFaith;
    public float InternalMoney;
    public float InternalPopulation;
    public float InternalFood;
    public float InternalHousing;
    public float InternalMilitia;
    public float InternalHeretics;


    //Text UI elements
    [Header("UI Elements")]
    public TextMeshProUGUI faithLabel;
    public TextMeshProUGUI populationLabel;
    public TextMeshProUGUI moneyLabel;
    public TextMeshProUGUI foodLabel;
    public TextMeshProUGUI housingLabel;
    public TextMeshProUGUI militiaLabel;
    public TextMeshProUGUI hereticLabel;

    //constant values for formulas
    [Header("Constants")]
    float FaithPerCitizen = 2;
    float MoneyPerCitizen = 2;
    float populationConstant = 2;
    float foodConstant = 1;
    float housingConstant = 1;
    //float militiaConstant = 2;
    float HereticMultiplier = 0.1f;

    //upgrade values and other modifiers
    [Header("Modifiers and upgrades")]
    public int faithUpgradeLevel = 0;
    public int moneyUpgradeLevel = 0;
    public int populationUpgradeLevel = 0;
    public int foodUpgradeLevel = 0;
    public int housingUpgradeLevel = 0;
    public int militiaUpgradeLevel = 0;

    public float GrowthLimiter = 0.5f;

    //buy variables
    [Header("Buy event values")]
    public float missionaryTrip = 1;
    public float buyFood = 1;
    public float buyHousing = 1;
    public float buyMilitia = 1;

    //click variables

    public GameObject faithUpgrades;
    public GameObject moneyUpgrades;
    public GameObject populationUpgrades;
    public GameObject foodUpgrades;
    public GameObject housingUpgrades;
    public GameObject militiaUpgrades;

    //public event Action<float> OnCurrencyEarned;
    public static event Action<string, Dictionary<string, object>> OnCurrencyEarned;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]

    
    static void ResetStatic()
    {
        faithCount = 0;
        populationCount = 0;
        moneyCount = 0;
        foodCount = 0;
        housingCount = 0;
        militiaCount = 0;
        hereticCount = 0;

    }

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
            Debug.LogWarning("destroyed Resource manager");
            
        }
    }

    private void Start()
    {

        faithUpgradeLevel = faithUpgrades.GetComponent<Upgrades>().faithLevel;
        militiaUpgradeLevel = militiaUpgrades.GetComponent<Upgrades>().militiaLevel;
        populationUpgradeLevel = populationUpgrades.GetComponent<Upgrades>().populationLevel;
        foodUpgradeLevel = foodUpgrades.GetComponent<Upgrades>().foodLevel;
        housingUpgradeLevel = housingUpgrades.GetComponent<Upgrades>().housingLevel;

        populationCount = PlayerPrefs.GetFloat("savedPopulation");
        faithCount = PlayerPrefs.GetFloat("savedFaith");
        moneyCount = PlayerPrefs.GetFloat("savedMoney");
        foodCount = PlayerPrefs.GetFloat("savedFood");
        housingCount = PlayerPrefs.GetFloat("savedHousing");
        militiaCount = PlayerPrefs.GetFloat("savedMilitia");
        hereticCount = PlayerPrefs.GetFloat("savedHeretics");

    }

    public void SaveData()
    {
        PlayerPrefs.SetFloat("savedPopulation", GlobalResources.populationCount);
        Debug.Log("savedPopulation" + GlobalResources.populationCount);
        PlayerPrefs.SetFloat("savedFaith", GlobalResources.faithCount);
        PlayerPrefs.SetFloat("savedMoney", GlobalResources.moneyCount);
        PlayerPrefs.SetFloat("savedFood", GlobalResources.foodCount);
        PlayerPrefs.SetFloat("savedHousing", GlobalResources.housingCount);
        PlayerPrefs.SetFloat("savedMilitia", GlobalResources.militiaCount);
        PlayerPrefs.SetFloat("savedHeretics", GlobalResources.hereticCount);
    }

public void ResetData()
    {
        PlayerPrefs.DeleteAll();
    }
    private void Update()
    {
        faithCount = Mathf.Clamp(faithCount, 0, Mathf.Infinity);
        moneyCount = Mathf.Clamp(moneyCount, 0, Mathf.Infinity);
        populationCount = Mathf.Clamp(populationCount, 0, Mathf.Infinity);
        foodCount = Mathf.Clamp(foodCount, 0, Mathf.Infinity);
        housingCount = Mathf.Clamp(housingCount, 0, Mathf.Infinity);
        militiaCount = Mathf.Clamp(militiaCount, 0, Mathf.Infinity);
        hereticCount = Mathf.Clamp(hereticCount, 0, Mathf.Infinity);

        InternalFaith = faithCount;
        InternalMoney = moneyCount;
        InternalPopulation = populationCount;
        InternalFood = foodCount;
        InternalHousing = housingCount;
        InternalMilitia = militiaCount;
        InternalHeretics = hereticCount;

        populationUpgradeLevel = populationUpgrades.GetComponent<Upgrades>().populationLevel;
        faithUpgradeLevel = faithUpgrades.GetComponent<Upgrades>().faithLevel;
        moneyUpgradeLevel = moneyUpgrades.GetComponent<Upgrades>().moneyLevel;
        foodUpgradeLevel = foodUpgrades.GetComponent<Upgrades>().foodLevel;
        housingUpgradeLevel = housingUpgrades.GetComponent<Upgrades>().housingLevel;
        militiaUpgradeLevel = militiaUpgrades.GetComponent<Upgrades>().militiaLevel;


        UpdateUI();


        PopulationGen();
        FaithGen();
        MoneyGen();
        FoodGen();
        HousingGen();
        MilitiaGen();
        HereticGen();

    }



    public void UpdateUI()
    {
        faithLabel.text = "Faith: " + Mathf.Round(faithCount).ToString();//"Faith: " + faithCount;
        moneyLabel.text = "Money: " + Mathf.Round(moneyCount).ToString();//moneyCount;
        populationLabel.text = "Population: " + Mathf.Round(populationCount).ToString(); //populationCount;
        foodLabel.text = "Food: " + Mathf.Round(foodCount).ToString(); //foodCount;
        housingLabel.text = "Housing: " + Mathf.Round(housingCount).ToString(); //housingCount;
        militiaLabel.text = "Militia: " + Mathf.Round(militiaCount).ToString();// militiaCount;
        hereticLabel.text = "Heretics: " + Mathf.Round(hereticCount).ToString(); //hereticCount;

    }

    public void PopulationGen()
    {
        if (populationUpgradeLevel < 1) return;
        populationCount += ((Mathf.Pow(populationConstant, 1 + populationUpgradeLevel)) * GrowthLimiter * ((foodCount + housingCount) / 2)) * Time.deltaTime;// t�h�n mukaan ne upgrade arvot

        Dictionary<string, object> currencyEarnedExtraData = new()
            {
                { "currencyType", "Population" },
                { "currencyAmount", populationCount },
                { "currencySource", "clicked" }
            };
            OnCurrencyEarned?.Invoke("currencyEarnedEvent", currencyEarnedExtraData);
    }
    public void PopulationClick()//The Button
    {
        populationCount += missionaryTrip;
        AudioManager.Instance.PlaySFX("Button");
    }

    public void FaithGen()
    {
        faithCount += ((Mathf.Pow(FaithPerCitizen, 1 + faithUpgradeLevel) * populationCount) * GrowthLimiter) * Time.deltaTime;
        faithCount -= hereticCount * Time.deltaTime;
        
    }

    public void MoneyGen()
    {
        moneyCount += ((Mathf.Pow(MoneyPerCitizen, 1 + moneyUpgradeLevel) * populationCount) * GrowthLimiter) * Time.deltaTime;
    }

    public void FoodGen()
    {
        if (foodUpgradeLevel < 1) return;
        foodCount += (Mathf.Pow(foodConstant, 1 + foodUpgradeLevel) * GrowthLimiter) * Time.deltaTime;
    }

    public void FoodBuy()
    {
        foodCount += buyFood;
    }

    public void HousingGen()
    {
        if (housingUpgradeLevel < 1) return;
        housingCount += ((Mathf.Pow(housingConstant, 1 + housingUpgradeLevel)) * GrowthLimiter) * Time.deltaTime;
    }

    public void HouseBuy()
    {
        housingCount += buyHousing;
    }
    public void MilitiaGen()
    {
        if (militiaUpgradeLevel < 1) return;
        //militiaCount += ((Mathf.Pow(militiaConstant, 1 + militiaUpgradeLevel)) * GrowthLimiter * ((foodCount + housingCount) /6)) * Time.deltaTime;
        //militiaCount += ((Mathf.Pow(militiaConstant, 1 + militiaUpgradeLevel))) * GrowthLimiter * hereticCount * Time.deltaTime;
        militiaCount = hereticCount * (0.1f * militiaUpgradeLevel);
    }

    public void MilitiaBuy()
    {
        militiaCount += buyMilitia;
    }
    public void HereticGen()
    {
        float disciplineChambersUpgrade = 2;
        hereticCount = (populationCount * HereticMultiplier) - (militiaCount * disciplineChambersUpgrade);
    }
}

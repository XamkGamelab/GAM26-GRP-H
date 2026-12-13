using TMPro;
using UnityEngine;
using UnityEngine.Assemblies;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
//using UnityEngine.UIElements;

public class Upgrades : MonoBehaviour
{
    [Header("Components")]
    public TextMeshProUGUI populationPriceText;
    public TextMeshProUGUI faithPriceText;
    public TextMeshProUGUI moneyPriceText;
    public TextMeshProUGUI foodPriceText;
    public TextMeshProUGUI housingPriceText;
    public TextMeshProUGUI militiaPriceText;
    public TextMeshProUGUI incomeInfoText;

    [Header("Generator values")]
    private int populationStartPrice = 10000;
    private int faithStartPrice = 100000;
    private int moneyStartPrice = 100000;
    private int foodStartPrice = 100;
    private int militiaStartPrice = 100;
    private int housingStartPrice = 100;

    private float upgradePriceMultiplier = 1f;
   
    //public float FaithPerUpgrade = 0.1f;

    [Header("Managers")]
    public GameManager gameManager;
    public GlobalResources globalResources;

    public int populationLevel = 0;
    public int faithLevel = 0;
    public int moneyLevel = 0;
    public int foodLevel = 0;
    public int housingLevel = 0;
    public int militiaLevel = 0;

    public Button populationUpgradeButton;
    public Button faithUpgradeButton;
    public Button moneyUpgradeButton;
    public Button foodUpgradeButton;
    public Button housingUpgradeButton;
    public Button militiaUpgradeButton;

    public static event Action<string, Dictionary<string, object>> OnUpgradePurchased;
    public static event Action OnFaithUpgradePurchased;
    public static event Action OnMoneyUpgradePurchased;
    public static event Action OnPopulationUpgradePurchased;
    public static event Action OnFoodUpgradePurchased;
    public static event Action OnHousingUpgradePurchased;
    public static event Action OnMilitiaUpgradePurchased;

    private void Start()
    {
        UpdateUI(0);
        UpdateUI(1);
        UpdateUI(2);
        UpdateUI(3);
        UpdateUI(4);
        UpdateUI(5);
        UpdateButtonUI();
    }

    void Update()
    {

        UpdateButtonUI();

    }

   
    public void ClickFaithUpgrade()
    {
        float faithPrice = CalculateFaithPrice();

        bool purchaseSuccess = gameManager.PurchaseActionFaith(faithPrice);
        if (purchaseSuccess)
        {
            
            faithLevel++;
            UpdateUI(0);
            AudioManager.Instance.PlaySFX("UpgradeFaith");
            Dictionary<string, object> upgradePurchasedExtraData = new()
            {
                { "upgradeType", "Housing Upgrade" },
                { "generatorType", "resources" },
                { "upgradeFoodPrice", faithPrice }
               
            };
            OnUpgradePurchased?.Invoke("upgradePurchasedEvent", upgradePurchasedExtraData);
            OnFaithUpgradePurchased?.Invoke();
        }
    }

    public void ClickMoneyUpgrade()
    {
        float moneyPrice = CalculateMoneyPrice();

        bool purchaseSuccessFaith = gameManager.PurchaseActionFaith(moneyPrice);
        if (purchaseSuccessFaith)
        {
            moneyLevel++;
            UpdateUI(5);
            AudioManager.Instance.PlaySFX("UpgradeMoney");
            Dictionary<string, object> upgradePurchasedExtraData = new()
            {
                { "upgradeType", "Housing Upgrade" },
                { "generatorType", "resources" },
                { "upgradeFoodPrice", moneyPrice }
               
            };
            OnUpgradePurchased?.Invoke("upgradePurchasedEvent", upgradePurchasedExtraData);
            OnMoneyUpgradePurchased?.Invoke();
        }
    }


    public void ClickPopulationUpgrade()
    {
        float populationPrice = CalculatePopulationPrice();

        bool purchaseSuccess = gameManager.PurchaseActionFaith(populationPrice);
        if (purchaseSuccess)
        {
            populationLevel++;
            UpdateUI(1);
           AudioManager.Instance.PlaySFX("UpgradePopulation");
           Dictionary<string, object> upgradePurchasedExtraData = new()
            {
                { "upgradeType", "Housing Upgrade" },
                { "generatorType", "resources" },
                { "upgradeFoodPrice", populationPrice }
               
            };
            OnUpgradePurchased?.Invoke("upgradePurchasedEvent", upgradePurchasedExtraData);
            OnPopulationUpgradePurchased?.Invoke();
        }
    }
    public void ClickMilitiaUpgrade()
    {
        float militiaPrice = CalculateMilitiaPrice();

        bool purchaseSuccess = gameManager.PurchaseActionMoney(militiaPrice);
        bool purchaseSuccessMoney = gameManager.PurchaseActionFaith(militiaPrice);
        if (purchaseSuccess && purchaseSuccessMoney)
        {
            /*if (GlobalResources.militiaCount < 10)
            {
                globalResources.MilitiaBuy();
            }
            else
            {
                militiaLevel++;
            }*/

            militiaLevel++;
            UpdateUI(2);
            AudioManager.Instance.PlaySFX("UpgradeMilitia");
            Dictionary<string, object> upgradePurchasedExtraData = new()
            {
                { "upgradeType", "Militia Upgrade" },
                { "generatorType", "resources" },
                { "upgradeFoodPrice", militiaPrice }
               
            };
            OnUpgradePurchased?.Invoke("upgradePurchasedEvent", upgradePurchasedExtraData);
            OnMilitiaUpgradePurchased?.Invoke();

        }
    }
    public void ClickFoodUpgrade()
    {
        float foodPrice = CalculateFoodPrice();

        bool purchaseSuccess = gameManager.PurchaseActionMoney(foodPrice);
        bool purchaseSuccessMoney = gameManager.PurchaseActionFaith(foodPrice);
        if (purchaseSuccess && purchaseSuccessMoney)
        {
            //foodLevel++;
            if(GlobalResources.foodCount < 10)
            {
                globalResources.FoodBuy();
            }
            else
            {
                foodLevel++;
            }
            
            UpdateUI(3);
           AudioManager.Instance.PlaySFX("UpgradeFood");
           Dictionary<string, object> upgradePurchasedExtraData = new()
            {
                { "upgradeType", "Food Upgrade" },
                { "generatorType", "resources" },
                { "upgradeFoodPrice", foodPrice }
               
            };
            OnUpgradePurchased?.Invoke("upgradePurchasedEvent", upgradePurchasedExtraData);
            OnFoodUpgradePurchased?.Invoke();
        }
    }

    public void ClickHousingUpgrade()
    {
        float housingPrice = CalculateHousingPrice();

        bool purchaseSuccess = gameManager.PurchaseActionMoney(housingPrice);
        bool purchaseSuccessMoney = gameManager.PurchaseActionFaith(housingPrice);
        if (purchaseSuccess && purchaseSuccessMoney)
        {
            if (GlobalResources.housingCount < 10)
            {
                globalResources.HouseBuy();
            }
            else
            {
                housingLevel++;
            }

            UpdateUI(4);
            AudioManager.Instance.PlaySFX("UpgradeHousing");
            Dictionary<string, object> upgradePurchasedExtraData = new()
            {
                { "upgradeType", "Housing Upgrade" },
                { "generatorType", "resources" },
                { "upgradeFoodPrice", housingPrice }
               
            };
            OnUpgradePurchased?.Invoke("upgradePurchasedEvent", upgradePurchasedExtraData);
            OnHousingUpgradePurchased?.Invoke();

        }
    }

    // Calculations for each upgrade prices
    float CalculateFaithPrice()
    {
        float faithPrice = Mathf.Round(Mathf.Pow(faithStartPrice, faithLevel + 1) * upgradePriceMultiplier); 
        return faithPrice;
    }

    float CalculateMoneyPrice()
    {
        float moneyPrice = Mathf.Round(Mathf.Pow(moneyStartPrice, moneyLevel + 1) * upgradePriceMultiplier);
        return moneyPrice;
    }

    float CalculatePopulationPrice()
    {
        float populationPrice = Mathf.Round(Mathf.Pow(populationStartPrice, populationLevel + 1) * upgradePriceMultiplier);
        return populationPrice;
    }

    //Upgrades use money
    float CalculateMilitiaPrice()
    {
        float militiaPrice;
        /*if (GlobalResources.militiaCount < 10)
        {
            militiaPrice = Mathf.Round(militiaStartPrice * (GlobalResources.militiaCount + 1));
        }
        else
        {
            militiaPrice = Mathf.Round(Mathf.Pow((militiaStartPrice), militiaLevel + 1) * upgradePriceMultiplier);
        }*/


        militiaPrice = Mathf.Round(Mathf.Pow((militiaStartPrice), militiaLevel + 1) * upgradePriceMultiplier);
        return militiaPrice;
    }
    float CalculateFoodPrice()
    {
        float foodPrice;
        if (GlobalResources.foodCount < 10)
        {
            foodPrice = Mathf.Round(foodStartPrice * (GlobalResources.foodCount + 1));
        }
        else
        {
            foodPrice = Mathf.Round(Mathf.Pow((foodStartPrice * 100), foodLevel + 1) * upgradePriceMultiplier);
        }

        return foodPrice;
    }
    float CalculateHousingPrice()
    {
        float housingPrice;
        if (GlobalResources.housingCount < 10)
        {
            housingPrice = Mathf.Round(housingStartPrice * (GlobalResources.housingCount + 1));
        }
        else
        {
            housingPrice = Mathf.Round(Mathf.Pow((housingStartPrice * 100), housingLevel + 1) * upgradePriceMultiplier);
        }

        return housingPrice;
    }

    /*public float CalculateFaithPerSecond()
    {
        return FaithPerUpgrade * level;
        
    }*/

    void UpdateButtonUI()
    {
        
        bool canAffordFaith = GlobalResources.faithCount >= CalculateFaithPrice();
        faithUpgradeButton.interactable = canAffordFaith;

        bool canAffordMoney = GlobalResources.faithCount >= CalculateMoneyPrice();
        moneyUpgradeButton.interactable = canAffordMoney;
       
        bool canAffordPopulation = GlobalResources.faithCount >= CalculatePopulationPrice();
        populationUpgradeButton.interactable = canAffordPopulation;

        bool canAffordMilitia = GlobalResources.moneyCount >= CalculateMilitiaPrice();
        militiaUpgradeButton.interactable = canAffordMilitia;

        bool canAffordFood = GlobalResources.moneyCount >= CalculateFoodPrice();
        foodUpgradeButton.interactable = canAffordFood;

        bool canAffordHousing = GlobalResources.moneyCount >= CalculateHousingPrice();
        housingUpgradeButton.interactable = canAffordHousing;
    }
    void UpdateUI(int upgradeID)
    {
        switch (upgradeID)
        {
            case 0:
                faithPriceText.text = "Cost Faith: " + CalculateFaithPrice().ToString();
                incomeInfoText.text = "Level: " + faithLevel.ToString();
                
                break;

            case 1:
                populationPriceText.text = "Cost Faith: " + CalculatePopulationPrice().ToString();
                incomeInfoText.text = "Level: " + populationLevel.ToString();
               
                break;

            case 2:
                militiaPriceText.text = "Cost Faith + Money: " + CalculateMilitiaPrice().ToString();
                incomeInfoText.text = "Level: " + militiaLevel.ToString();
                
                break;

            case 3:
                foodPriceText.text = "Cost Faith + Money: " + CalculateFoodPrice().ToString();
                incomeInfoText.text = "Level: " + foodLevel.ToString();
                
                break;

            case 4:
                housingPriceText.text = "Cost Faith + Money: " + CalculateHousingPrice().ToString();
                incomeInfoText.text = "Level: " + housingLevel.ToString();
               
                break;

            case 5:
                moneyPriceText.text = "Cost Faith: " + CalculateMoneyPrice().ToString();
                incomeInfoText.text = "Level: " + moneyLevel.ToString();
                break;

        }
    }
    
    /*private void UpdateUI()
    {
        /* populationPriceText.text = CalculatePopulationPrice().ToString();
         Debug.Log(populationPriceText.text);
         faithPriceText.text = CalculateFaithPrice().ToString();
         //incomeInfoText.text = level.ToString() + " x " + FaithPerUpgrade + "/S";
       
        
         int faithPrice = CalculateFaithPrice();
         int populationPrice = CalculatePopulationPrice();

         Debug.Log($"Faith: {faithPrice}");
         Debug.Log($"Population: {populationPrice}");

         faithPriceText.text = faithPrice.ToString();
         populationPriceText.text = populationPrice.ToString();
      
    }*/
}

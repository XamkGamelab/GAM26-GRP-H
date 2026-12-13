using System.Collections;
using System.Collections.Generic;
using System.Resources;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
	public static DialogueManager instance;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	public TextMeshProUGUI nameText;
	public TextMeshProUGUI dialogueText;
	public float pauseAmount = 8f;
	public float textDelay = 0.07f;

	//Eri arvot per count if lauseille
	int nextDialogue = 0;//Uusi per if lause 
	int nextFaithDialogue = 0;
	int nextMoneyDialogue = 0;
	int nextFoodDialogue = 0;
	int nextHousingDialogue = 0;
	int nextMilitiaDialogue = 0;
	int nextHereticDialogue = 0;


	float[] dialogueThreshold = { 100f, 1000f, 100000f, 100000000f }; // esimerkkejä, on siis lista asioist, jokasel floatil on oma int eli 100f on 0, 1000f on 1, ja niin edelleen
	float[] dialogueFaithThreshold = { 100f, 1000f, 100000f, 100000000f };
	float[] dialogueMoneyThreshold = { 100f, 1000f, 100000f, 100000000f };
	float[] dialogueFoodThreshold = { 1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f, 9f, 10f, 100f, 1000f, 100000f, 100000000f };
	float[] dialogueHousingThreshold = { 1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f, 9f, 10f, 100f, 1000f, 100000f, 100000000f };
	float[] dialogueMilitiaThreshold = { 1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f, 9f, 10f, 100f, 1000f, 100000f, 100000000f };
	float[] dialogueHereticThreshold = { 1f,  100f, 1000f, 100000f, 100000000f };

	
	//Scriptit
	GlobalResources globalResources;

	//Puhujat
	[Header("Speakers first upgrade")]
	public GameObject townOfficial;
	public GameObject firstHouse;
	public GameObject firstHeretic;
	public GameObject firstMilitia;

	[Header("Speakers buy upgrade")]
	public GameObject newHouse;

	[Header("Speakers increace value")]
	public GameObject hereticIncreace;
	public GameObject foodIncreace;
	public GameObject moneyIncreace;

	[Header("Speakers random event")]
	[SerializeField] GameObject Plague;
	[SerializeField] GameObject Fire;
	[SerializeField] GameObject Flood;
	[SerializeField] GameObject Beast;
	[SerializeField] GameObject Raid;
	[SerializeField] GameObject WhatIsTheCharge;

	[Header("Image random event")]
	public GameObject whatIsTheImage;
	public GameObject beastIMG;
	public GameObject fireAndFlames;
	public GameObject plagueIMG;
	public GameObject raidIMG;
	public GameObject floodWave;


	float initialSpawn = 30f;
	float minSpawnDelay = 20f;
	float maxSpawnDelay = 80f;
	bool dialogueStarted = false;//Onko dialogi jo käynnissä

	private Queue<string> sentences;
	Queue<Dialogue> dialogueQueue = new Queue<Dialogue>();
	bool dialogueRunning = false;
	bool isTyping = false;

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
            Debug.LogWarning("destroyed Dialoque manager");
            
        }
    }

    void Start()
	{
		//Debug.Log(GlobalResources.populationCount);
		Debug.Log(dialogueStarted);
		StartCoroutine(SpawnRandomEvents());
		sentences = new Queue<string>();
		
	}
	
	void Update()
	{
		// Populaation kasvu
		if (GlobalResources.populationCount >= dialogueThreshold[nextDialogue] && !dialogueStarted && nextDialogue < dialogueThreshold.Length)
		{
			dialogueStarted = true;
			TownGrowth(nextDialogue); // sun testi functio
			nextDialogue++;
		}
		//Uskon kasvu
		if (GlobalResources.faithCount >= dialogueFaithThreshold[nextFaithDialogue] && !dialogueStarted && nextFaithDialogue < dialogueFaithThreshold.Length)
		{
			dialogueStarted = true;
			FaithGrowth(nextFaithDialogue);// functio mikä tapahtuu kun tää kutsutaan
			nextFaithDialogue++;
		}
		//Rahan kasvu
		if (GlobalResources.moneyCount >= dialogueMoneyThreshold[nextMoneyDialogue] && !dialogueStarted && nextMoneyDialogue < dialogueMoneyThreshold.Length)
		{
			dialogueStarted = true;
			moneyGrowth(nextMoneyDialogue);// functio mikä tapahtuu kun tää kutsutaan
			nextMoneyDialogue++;
		}
		//Ruoka kasvu
		if (GlobalResources.foodCount >= dialogueFoodThreshold[nextFoodDialogue] && !dialogueStarted && nextFoodDialogue < dialogueFoodThreshold.Length)
		{
			dialogueStarted = true;
			FoodGrowth(nextFoodDialogue);// functio mikä tapahtuu kun tää kutsutaan
			nextFoodDialogue++;
		}
		//Talot kasvaa
		if (GlobalResources.housingCount >= dialogueHousingThreshold[nextHousingDialogue] && !dialogueStarted && nextHousingDialogue < dialogueHousingThreshold.Length)
		{
			dialogueStarted = true;
			HousingGrowth(nextHousingDialogue);// functio mikä tapahtuu kun tää kutsutaan
			nextHousingDialogue++;
		}
		//Militia kasvu
		if (GlobalResources.militiaCount >= dialogueMilitiaThreshold[nextMilitiaDialogue] && !dialogueStarted && nextMilitiaDialogue < dialogueMilitiaThreshold.Length)
		{
			dialogueStarted = true;
			MilitiaGrowth(nextMilitiaDialogue);// functio mikä tapahtuu kun tää kutsutaan
			nextMilitiaDialogue++;
		}
		//Heretic kasvu
		if (GlobalResources.hereticCount >= dialogueHereticThreshold[nextHereticDialogue] && !dialogueStarted && nextHereticDialogue < dialogueHereticThreshold.Length)
		{
			dialogueStarted = true;
			HereticGrowth(nextHereticDialogue);// functio mikä tapahtuu kun tää kutsutaan
			nextHereticDialogue++;
		}

	}
	IEnumerator TriggerPause()//Jos tarvii pistää aikaa väliin
	{
		yield return new WaitForSeconds(pauseAmount);
		whatIsTheImage.SetActive(false);
		beastIMG.SetActive(false);
		raidIMG.SetActive(false);
		plagueIMG.SetActive(false);
		fireAndFlames.SetActive(false);
		floodWave.SetActive(false);
		DisplayNextSentence();
	}

	IEnumerator SpawnRandomEvents()
	{
		yield return new WaitForSeconds(initialSpawn);

		while (true)
		{
			SpawnRandomEvent();

			float delay = Random.Range(minSpawnDelay, maxSpawnDelay);
			yield return new WaitForSeconds(delay);
		}
	}

	//Dialogue management älä koske 

	public void receiveDialogue(Dialogue dialogue)
	{
		dialogueQueue.Enqueue(dialogue);

		if (!dialogueRunning)
		{
			StartDialogue();
		}
	}

	void StartDialogue()
	{
		if (dialogueQueue.Count == 0)
		{
			dialogueRunning = false;
			return;
		}

		dialogueRunning = true;

		Dialogue dialogue = dialogueQueue.Dequeue();

		Debug.Log("Starting dialogue with " + dialogue.name);

		nameText.text = dialogue.name;
		sentences.Clear();

		foreach (string sentence in dialogue.sentences)
		{
			sentences.Enqueue(sentence);
		}

		DisplayNextSentence();
	}

   public void DisplayNextSentence ()
	{
		AudioManager.Instance.PlaySFX("Button");
		if (isTyping) return;
		if (sentences.Count == 0)
		{
			EndDialogue();
			return;
		}
		string sentence = sentences.Dequeue();
		StopCoroutine(nameof(TypeSentence));
	   
		StartCoroutine(TypeSentence(sentence));
	   // dialogueText.text = sentence;
		Debug.Log(sentence);
	}
	IEnumerator TypeSentence(string sentence)//Kirjoittaa kirjaimet per dialogi 
	{
		isTyping = true;
		dialogueText.text = "";
		StartCoroutine(TriggerPause());
		foreach (char letter in sentence.ToCharArray())
		{
			dialogueText.text += letter;
			yield return new WaitForSeconds(textDelay);
			AudioManager.Instance.PlayText("TextSoundPositive");
			yield return null;
		}
		isTyping = false;
	}
	void EndDialogue()
	{
		nameText.text = string.Empty;
		dialogueText.text = string.Empty;

		Debug.Log("End of the conversation.");

		dialogueRunning = false;
		StartDialogue();
	}
	//End of dialogue management

	// functiot millä kutsutaan puhuja aikaisemmin annetuilla arvoilla
	void TownGrowth(int dialogueNumber)
	{
		switch (dialogueNumber) //kyllä switch taas tosi hyvii
		{
			case 0:
				townOfficial.GetComponent<DialogueTrigger>().TriggerDialogue();
				dialogueStarted = false;
				break;
			case 1:
				townOfficial.GetComponent<DialogueTrigger>().TriggerDialogue();//jotain taas sun dialogue 2 toiselle thresholdille
				dialogueStarted = false;
				break;
				// ja niin edelleen
		}
	}
	void FaithGrowth(int dialogueNumber)
	{
		switch (dialogueNumber) 
		{
			case 0:
				//Kutsutaan puhuja gameobject
				dialogueStarted = false;
				break;
			case 1:
				//jotain taas sun dialogue 2 toiselle thresholdille
				dialogueStarted = false;
				break;
				// ja niin edelleen
		}
	}
	void moneyGrowth(int dialogueNumber)
	{
		switch (dialogueNumber) 
		{
			case 0:
				moneyIncreace.GetComponent<DialogueTrigger>().TriggerDialogue();//Kutsutaan puhuja gameobject
				dialogueStarted = false;
				break;
			case 1:
				//jotain taas sun dialogue 2 toiselle thresholdille
				dialogueStarted = false;
				break;
				// ja niin edelleen
		}
	}
	void FoodGrowth(int dialogueNumber)
	{
		switch (dialogueNumber) 
		{
			case 0:
				foodIncreace.GetComponent<DialogueTrigger>().TriggerDialogue();//Kutsutaan puhuja gameobject
				dialogueStarted = false;
				break;
			case 1:
				//jotain taas sun dialogue 2 toiselle thresholdille
				dialogueStarted = false;
				break;
				// ja niin edelleen
		}
	}
	void HousingGrowth(int dialogueNumber)
	{
		switch (dialogueNumber) 
		{
			case 0:
				firstHouse.GetComponent<DialogueTrigger>().TriggerDialogue();//Kutsutaan puhuja gameobject
				dialogueStarted = false;
				break;
			case 1:
				newHouse.GetComponent<DialogueTrigger>().TriggerDialogue();//jotain taas sun dialogue 2 toiselle thresholdille
				dialogueStarted = false;
				break;
			case 2:
				firstHouse.GetComponent<DialogueTrigger>().TriggerDialogue();
				dialogueStarted = false;
				break;
			case 3:
				firstHouse.GetComponent<DialogueTrigger>().TriggerDialogue();
				dialogueStarted = false;
				break;
			case 4:
				newHouse.GetComponent<DialogueTrigger>().TriggerDialogue();
				dialogueStarted = false;
				break;
			case 5:
				firstHouse.GetComponent<DialogueTrigger>().TriggerDialogue();
				dialogueStarted = false;
				break;
			case 6:
				newHouse.GetComponent<DialogueTrigger>().TriggerDialogue();
				dialogueStarted = false;
				break;
			case 7:
				firstHouse.GetComponent<DialogueTrigger>().TriggerDialogue();
				dialogueStarted = false;
				break;
			case 8:
				firstHouse.GetComponent<DialogueTrigger>().TriggerDialogue();
				dialogueStarted = false;
				break;
			case 9:
				newHouse.GetComponent<DialogueTrigger>().TriggerDialogue();
				dialogueStarted = false;
				break;
				// ja niin edelleen
		}
	}
	void MilitiaGrowth(int dialogueNumber)
	{
		switch (dialogueNumber) 
		{
			case 0:
				firstMilitia.GetComponent<DialogueTrigger>().TriggerDialogue();//Kutsutaan puhuja gameobject
				dialogueStarted = false;
				break;
			case 1:
				firstMilitia.GetComponent<DialogueTrigger>().TriggerDialogue();//jotain taas sun dialogue 2 toiselle thresholdille
				dialogueStarted = false;
				break;
			case 2:
				firstMilitia.GetComponent<DialogueTrigger>().TriggerDialogue();//Kutsutaan puhuja gameobject
				dialogueStarted = false;
				break;
				// ja niin edelleen
		}
	}
	void HereticGrowth(int dialogueNumber)
	{
		switch (dialogueNumber) 
		{
			case 0:
				firstHeretic.GetComponent<DialogueTrigger>().TriggerDialogue();//Kutsutaan puhuja gameobject
				dialogueStarted = false;
				break;
			case 1:
				//jotain taas sun dialogue 2 toiselle thresholdille
				dialogueStarted = false;
				break;
				// ja niin edelleen
		}
	}

	void SpawnRandomEvent()
	{
		int randomEvent = Random.Range(0, 11);
		switch (randomEvent)
		{
			//Rutto
			case 0:
			case 1:
				Plague.GetComponent<DialogueTrigger>().TriggerDialogue();//Kutsutaan puhuja gameobject
				AudioManager.Instance.PlaySFX("EventPlague");
				plagueIMG.SetActive(true);
				Debug.Log("Plague");
				
				GlobalResources.populationCount -= Mathf.Round(GlobalResources.populationCount * Random.Range(0.3f, 0.7f));
				TriggerPause();
				break;
				//Rutto
			case 2:
			case 3:
				Fire.GetComponent<DialogueTrigger>().TriggerDialogue();//jotain taas sun dialogue 
				Debug.Log("Fire");
				GlobalResources.housingCount -= Mathf.Round(GlobalResources.housingCount * Random.Range(0.2f, 0.6f));
				GlobalResources.foodCount -= Mathf.Round(GlobalResources.foodCount * Random.Range(0.2f, 0.6f));
				AudioManager.Instance.PlaySFX("EventFire");
				fireAndFlames.SetActive(true);
				TriggerPause();
				break;
				//Tulipalo
			case 4:
			case 5:
				Flood.GetComponent<DialogueTrigger>().TriggerDialogue();
				GlobalResources.housingCount -= Mathf.Round(GlobalResources.housingCount * Random.Range(0.2f, 0.6f));
				GlobalResources.foodCount -= Mathf.Round(GlobalResources.foodCount * Random.Range(0.2f, 0.6f));
				Debug.Log("Flood");
				AudioManager.Instance.PlaySFX("EventFlood");
				floodWave.SetActive(true);
				TriggerPause();
				break;
				//Tulva
			case 6:
			case 7:
				Beast.GetComponent<DialogueTrigger>().TriggerDialogue();
				GlobalResources.populationCount -= Mathf.Round(GlobalResources.populationCount * Random.Range(0.1f, 0.3f));
				Debug.Log("Beast");
				AudioManager.Instance.PlaySFX("EventBeast");
				beastIMG.SetActive(true);
				TriggerPause();
				break;
				// Peto on irti
			case 8:
			case 9:
				Raid.GetComponent<DialogueTrigger>().TriggerDialogue();
				AudioManager.Instance.PlaySFX("EventRaid");
				raidIMG.SetActive(true);
				GlobalResources.moneyCount -= Mathf.Round(GlobalResources.moneyCount * Random.Range(0.1f, 0.8f));
				TriggerPause();
				Debug.Log("Raid!");
				break;
				// Can't have shit in Detroit
				
			case 10:
				WhatIsTheCharge.GetComponent<DialogueTrigger>().TriggerDialogue();
				AudioManager.Instance.PlaySFX("EventCharge");
				whatIsTheImage.SetActive(true);
				TriggerPause();
				
				GlobalResources.faithCount -= Mathf.Round(GlobalResources.faithCount * Random.Range(0.1f, 0.8f));
				Debug.Log("What is the ...");
				break;
				// Succulent Chinese meal

				// ja niin edelleen
		}
	}
}



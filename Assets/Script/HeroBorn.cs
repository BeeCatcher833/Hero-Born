using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using System.Collections.Generic;

public class HeroBorn : MonoBehaviour
{
    private int CurrentAge = 30;
    public int YearsToAdd = 1; 
    public int CurrentGold = 50;

    public bool PureOfHeart = true;
    public bool HasSecretIncantation = false;
    public string RareItem = "Relic Stone";

    public string CharacterAction= "Attack";
    public int PlayerLives = 3;

    public Transform CamTransform;
    public GameObject DirectionLight;
    public Transform LightTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ComputeAge();

        Debug.Log("Choose a character ->");
        int CharacterLevel = 35;
        int NextSkillLevel = GenerateCharacter("Spike", CharacterLevel);
        Debug.Log("Next skill level -> " + NextSkillLevel);

        Thievery();

        OpenTreasureChamber();

        PrintCharacterAction();

        Dictionary<string, int> iteminventory = new Dictionary<string, int>()
        {
            {"Potion", 5 },
            {"Antidote", 7 },
            {"Aspirin", 1 }
        };
        Debug.LogFormat("Items: {0}", iteminventory.Count);

        HealthStatus();

        Character hero = new Character();
        hero.PrintStatsInfo();
        Character heroine = new Character("Agatha");
        heroine.PrintStatsInfo();

        Weapon huntingBow = new Weapon("Hunting Bow", 105);
        huntingBow.PrintWeaponStats();

        Paladin knight = new Paladin("Sir Arthur", huntingBow);
        knight.PrintStatsInfo();

        CamTransform = this.GetComponent<Transform>();
        Debug.Log(CamTransform.localPosition);

        //DirectionLight = GameObject.Find("Directional Light");
        LightTransform = DirectionLight.GetComponent<Transform>();
        Debug.Log(LightTransform.localPosition);
    }

void ComputeAge()
    {
        Debug.Log(CurrentAge + YearsToAdd);
    }

    public int GenerateCharacter(string name, int level)
    {
        Debug.LogFormat("Character: {0} - Level: {1}", name, level);
        return level += 5;
    }

    public void Thievery()
    {
        if (CurrentGold > 50)
        {
            Debug.Log("You're rolling in it!");
        }
        else if (CurrentGold < 15)
        {
            Debug.Log("Not a lot to steal...");
        }
        else
        {
            Debug.Log("looks like your purse is in the sweet spot");
        }
    }

    public void OpenTreasureChamber()
    {
        if(PureOfHeart && RareItem == "Relic Stone")
        {
            if(!HasSecretIncantation)
            {
                Debug.Log("You have the spirit, but not the knowledge.");
            }
            else
            {
                Debug.Log("The treasure is yours, worthy hero!");
            }
        }
        else
        {
            Debug.Log("Come back when you have what it takes.");
        }
    }

    public void PrintCharacterAction()
    {
        switch(CharacterAction)
        {
            case "Heal":
                Debug.Log("Potion sent.");
                break;
            case "Attack":
                Debug.Log("To arms!");
                    break;
            default:
                Debug.Log("Shields up.");
                break;
        }
    }

    public void FindPartyMember()
    {
        List<string> QuestPartyMembers = new List<string>()
        {
            "Grim the Barbarian",
            "Merlin the Wise",
            "Sterling the Knight"
        };
        QuestPartyMembers.Add("Craven the Necromancer");
        Debug.LogFormat("Party Members: {0}", QuestPartyMembers.Count);
        
        int listLength = QuestPartyMembers.Count;
        foreach (string partyMember in QuestPartyMembers)
        {
            Debug.LogFormat("{0} - Here!", partyMember);
        }
    }

    public void HealthStatus()
    {
        while(PlayerLives > 0)
        {
            Debug.Log("Still alive!");
            PlayerLives--;
        }
        Debug.Log("Player KO'd...");
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}

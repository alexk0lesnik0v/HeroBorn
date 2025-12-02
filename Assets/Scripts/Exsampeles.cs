using UnityEngine;

public class Exsampeles : MonoBehaviour
{

    public bool pureOfHeart = true;
    public bool hasSecretIncantation = false;
    public string rareItem = "Relic Stone";


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {







        /* Dictionary<string, int> favoriteAnimeCharacters = new Dictionary<string, int>() 
         {
             { "Makima", 1 },
             { "Gojo Satoru", 2 },
             {"Berserk", 3 },
             {"Levi", 4 },
             {"Salor Moon", 5 }
         };


         foreach (KeyValuePair<string, int> kvp in favoriteAnimeCharacters)
         {

                 Debug.LogFormat("Hi, {0}! You are my number {1}!!!", kvp.Key, kvp.Value);




         }


         */





























        /*
                int playerLives = 3;

                while(playerLives > 0)
                {
                    Debug.Log("Still alive!");
                    playerLives--;
                }

                Debug.Log("Player KO'd...");
                */

        /* int cash = 6;
        Dictionary<string, int> itemInventory = new Dictionary<string, int>()
        {
            {"Potion", 5},
            {"Antidote", 7},
            {"Aspirin", 1}
        };

        foreach(KeyValuePair<string, int> kvp in itemInventory)
        {
            //Debug.LogFormat("Item: {0} - {1}g", kvp.Key, kvp.Value);

            if (kvp.Value <= cash)
            {
                Debug.LogFormat("You can by this {0}!", kvp.Key);
            }
            else Debug.LogFormat("You dont have cash for this {0}!", kvp.Key);
        }
       */
        /*
        Debug.LogFormat("Items: {0}", itemInventory.Count);

        int numberOfPotions = itemInventory["Potion"];

        itemInventory["Potion"] = 10;

        itemInventory.Add("Throwing Khife", 3);

        Debug.LogFormat("Items: {0}", itemInventory.Count);

        itemInventory["Bandage"] = 5;

        Debug.LogFormat("Items: {0}", itemInventory.Count);

        if (itemInventory.ContainsKey("Aspirin"))
        {
            itemInventory["Aspirin"] = 5;
        }

        itemInventory.Remove("Antidote");

        Debug.LogFormat("Items: {0}", itemInventory.Count);
      */


        /* List<string> questPartyMembers = new List<string>()
         {"Grim the Barbarian", "Merlin the Wise", "Sterling the Knight"};

         foreach (string partyMembers in questPartyMembers)
         {
             Debug.LogFormat("{0} - Here!", partyMembers);
         }
        */
        /*for (int i = 0; i < questPartyMembers.Count; i++)
        {
            Debug.LogFormat("Index: {0} - {1}", i, questPartyMembers[i]);

            if (questPartyMembers[i] == "Merlin the Wise")
            {
                Debug.Log("Glad you're here Merlin!");
            }
            else Debug.Log("No");
        }
        */
        /* Debug.LogFormat("Party members: {0}", questPartyMembers.Count);

         questPartyMembers.Add("Craven the Necromancer");

         Debug.LogFormat("Party members: {0}", questPartyMembers.Count);

         questPartyMembers.Insert(1, "Tanis the Thief");

         Debug.LogFormat("Party members: {0}", questPartyMembers.Count);

         questPartyMembers.RemoveAt(0);

         Debug.LogFormat("Party members: {0}", questPartyMembers.Count);
         */

        /* int diceRoll = 7;

         switch(diceRoll)
         {
             case 7:
             case 15:
                 Debug.Log("Mediocre damage, not bad.");
                 break;
             case 20:
                 Debug.Log("Critical hit, the creature goes down!");
                 break;
                 default:
                 Debug.Log("You completely missed and fell on your face.");
                 break;
         }

         */


        /*  string characterAction = "Attack";

          switch(characterAction)
          {
              case "Heal":
                  Debug.Log("Potion sent.");
                      break;
              case "Attack":
                  Debug.Log("To arms!");
                      break;
              default:
                  Debug.Log("Shild up.");
                      break;

          }
        */




        //OpenTreasureChamber();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void OpenTreasureChamber()
    {
        if (pureOfHeart && rareItem == "Relic Stone")
        {
            if (!hasSecretIncantation)
            {
                Debug.Log("You have the spirit, but not the knowledge.");
            }
            else
            {
                Debug.Log("The treasdure is yours, worthy hero!");
            }

        }
        else
        {
            Debug.Log("Come back when you have what it takes.");
        }
    }
}

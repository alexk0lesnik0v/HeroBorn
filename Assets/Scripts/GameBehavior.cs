using UnityEngine;
using UnityEngine.SceneManagement;
using CustomExtensions;
using System.Collections.Generic;

public class GameBehavior : MonoBehaviour, IManager
{
    private string _state;

    public Stack<string> lootStack = new Stack<string>();

    public delegate void DebugDelegate(string newText);

    public DebugDelegate debug = Print;


    public string State
    {
        get { return _state; }
        set { _state = value; }
    }
    
    public bool showWinScreen = false;
    
    public string labelText = "Collect all 4 items and win your freedom!";
    public int maxItems = 4;

    public bool showLossScreen = false;

    private int _itemsCollected = 0;

    void Start()
    {
        Initialize();

        InventoryList<string> inventoryList = new InventoryList<string>();

        inventoryList.SetItem("Potion");
        Debug.Log(inventoryList.item);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Initialize()
    {
        _state = "Manager initialized...";

        _state.FancyDebug();

        debug(_state);

        // Debug.Log(_state);

        LogWithDelegate(debug);

        GameObject player = GameObject.Find("Player");

        PlayerBehavior playerBehavior = player.GetComponent<PlayerBehavior>();

        playerBehavior.playerJump += HandlePlayerJump;

        lootStack.Push("Sword of Doom");
        lootStack.Push("HP+");
        lootStack.Push("Golden Key");
        lootStack.Push("Winget Boot");
        lootStack.Push("Mythril Bracers");
    }

    public void HandlePlayerJump()
    {
        debug("Player has jumped...");
    }

    public static void Print(string newText)
    {
        Debug.Log(newText);
    }

    public void LogWithDelegate(DebugDelegate del)
    {
        del("Delegatingthe debug task...");
    }

    public void PrintLootReport()
    {
        
        var currentItem = lootStack.Pop();

        var nextItem = lootStack.Peek();

        Debug.LogFormat("You got a {0}! You've got a good chance of finding a {1} next!", currentItem, nextItem);
        
        Debug.LogFormat("There are {0} random loot items waiting for you!", lootStack.Count);
    }

    public int Items
    {
        get { return _itemsCollected; }
        set
        {
            _itemsCollected = value;

            if (_itemsCollected >= maxItems)
            {
                labelText = "You've found all the items!";
                showWinScreen = true;
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                labelText = "Item found, only " + (maxItems - _itemsCollected) + " more to go!";
            }
        }
    }

    private int _playerHP = 3;
    public int HP
    {
        get { return _playerHP; }
        set
        {
            _playerHP = value;
            Debug.LogFormat("Lives: {0}", _playerHP);

            if (_playerHP <= 0)
            {
                labelText = "You want another life with that?";
                showLossScreen = true;
                Time.timeScale = 0;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                labelText = "Ouch... that's got hurt!";
            }
        }
    }

    


  /*  void RestartLevel()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1.0f;
    }
  */

    private void OnGUI()
    {
        GUI.Box(new Rect(20, 20, 150, 25),
            "Player Health: " + _playerHP);

        GUI.Box(new Rect(20, 50, 150, 25),
            "Items collcted: " + _itemsCollected);

        GUI.Label(new Rect(Screen.width /  2 - 100, Screen.height - 50, 300, 50), labelText);

        if (showWinScreen)
        { 
        if (GUI.Button(new Rect(Screen.width/2 - 100,
            Screen.height/2 - 50, 200, 100), "YOU WON!"))
            {
               // SceneManager.LoadScene(0);

               // Time.timeScale = 1.0f;

                //RestartLevel();

                Utilities.RestartLevel(1);
            }
        }

        if (showLossScreen)
        {
            if (GUI.Button(new Rect(Screen.width / 2 - 100,
                Screen.height /  2 - 50, 200, 100), "You lose... "))
            {
                /*SceneManager.LoadScene(0);
                Time.timeScale = 1.0f;
                */

                //RestartLevel();
                try
                {
                    Utilities.RestartLevel(-1);
                    debug("Level restarted successfully...");
                }
                catch (System.AggregateException e)
                {
                    Utilities.RestartLevel(1);
                    debug("Reverting to scene 0: " + e.ToString());
                }
                finally
                {
                    debug("Restart handled...");
                }
            }
        }
    }
}

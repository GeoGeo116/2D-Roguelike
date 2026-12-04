using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System.Reflection.Emit;
using UnityPipeline.Microsoft.CodeAnalysis.CSharp.Syntax;

public enum RoomType
{
    Combat,
    CombatEnd,
    Rest,
    Shop,
    Boss
}

public class RouteManager : MonoBehaviour
{
    //Room Prefabs
    [SerializeField] private GameObject combatPrefab;
    [SerializeField] private GameObject combatEndPrefab;
    [SerializeField] private GameObject restPrefab;
    [SerializeField] private GameObject shopPrefab;
    [SerializeField] private GameObject bossPrefab;

    //Room setyp
    [SerializeField] private Transform roomContent;
    [SerializeField] private int bossLevel = 10;

    //UI for choosing next room 
    [SerializeField] private GameObject choicePanel;
    [SerializeField] private Button[] choiceButtons; //(doesnt have to be more than 1)

    //To pass into rooms
    [SerializeField] private TMP_Text textPrompt;
    [SerializeField] private GameObject shopMenu;

    //Player for posiiton
    [SerializeField] private Transform player;

    private int currentLevel = 1;
    private RoomType currentRoomType;
    private List<RoomType> currentChoices = new();  //Choice(s) for next level

    void Start()
    {
        choicePanel.SetActive(false);
        LoadRoom(RoomType.Shop);
    }

    /// <summary>
    /// Called on room clear
    /// If on last level, show victory
    /// If on second-to-last level, proceed to boss level
    /// Else, randomise next choice(s)
    /// </summary>
    public void RoomCleared()
    {
        if (currentLevel >= bossLevel)
        {
            //TODO: show victory screen
            return;
        }

        if (currentLevel == bossLevel - 1)
        {
            currentLevel++;
            LoadRoom(RoomType.Boss); //Force boss on last level
            return;
        }
        ShowChoices();
    }

    private void ShowChoices()
    {
        Time.timeScale = 0; //pause
        currentChoices.Clear();
        int count = Random.Range(1,3); //1 or 2 choices
        RoomType roomToAvoid = currentRoomType == RoomType.CombatEnd
            ? RoomType.Combat
            : currentRoomType;
        
        while(currentChoices.Count < count)
        {
            RoomType choice = PickRoomType();
            if (choice != roomToAvoid && !currentChoices.Contains(choice))
                currentChoices.Add(choice);
        }
        choicePanel.SetActive(true); //Display the choice panel

        for(int i=0; i<choiceButtons.Length; i++)
        {
           Button button = choiceButtons[i];
           bool hasChoice = i< currentChoices.Count;

           button.gameObject.SetActive(hasChoice);
           if(!hasChoice) continue;

            RoomType choice = currentChoices[i];
            TMP_Text buttonText = button.GetComponentInChildren<TMP_Text>();

            buttonText.text = choice.ToString();
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => LoadRoom(choice));
        }
    }

    
    /// <summary>
    /// "Rolls" for the room type that is displayed on the button(s)
    /// </summary>
    /// <returns>Returns the room type chosen</returns>
    private RoomType PickRoomType()
    {
        if(currentLevel==bossLevel-1){
            return RoomType.Boss;
        }
        int rand = Random.Range(1,4);
        switch (rand)
        {
            case 1:
                return RoomType.Combat;
            case 2:
                return RoomType.Rest;
            case 3:
                return RoomType.Shop;
            default:
                Debug.LogError("Random out of range, got "+rand);
                return RoomType.Combat;
        }
    }

    /// <summary>
    /// Destroys the previous room and loads the new room into the Room Content object
    /// Loaded into RoomContent so it can be destroyed easier
    /// </summary>
    /// <param name="type">The room type, combat, shop, etc.</param>
    public void LoadRoom(RoomType type, bool advanceLevel = true)
    {
        GameObject roomPrefab;
        switch (type)
        {
            case RoomType.Combat:
                roomPrefab = combatPrefab;
                break;
            case RoomType.CombatEnd:
                roomPrefab = combatEndPrefab;
                break;
            case RoomType.Rest:
                roomPrefab = restPrefab;
                break;
            case RoomType.Shop:
                roomPrefab = shopPrefab;
                break;
            case RoomType.Boss:
                roomPrefab = bossPrefab;
                break;
            default:
                roomPrefab = combatPrefab;
                Debug.Log("Error, type is "+type);
                break;
        }

        if (roomPrefab == null)
        {
            Debug.LogError("No room prefab is assigned for " + type + ".", this);
            return;
        }

        choicePanel.SetActive(false);
        if (advanceLevel)
            currentLevel++;

        for(int i=roomContent.childCount-1; i>=0; i--) //remove all room content
        {
            Destroy(roomContent.GetChild(i).gameObject);
        }

        GameObject room = Instantiate(roomPrefab, roomContent); //Creates the room inside the roomContent object
        currentRoomType = type;

        Transform spawnPoint = room.transform.Find("PlayerSpawnPoint");
        if (spawnPoint != null)
        {
            player.position = spawnPoint.position;
        }
        if(type == RoomType.Combat)
        {
            player.GetComponent<PlayerManager>().hasCollectedTreasure = false;
            CombatController controller = room.GetComponentInChildren<CombatController>();
            if (controller == null)
                Debug.LogError("The combat room prefab needs a CombatController in its hierarchy.", room);
            else
                controller.routeManager = this;
        }
        if(type == RoomType.Shop)
        {
            ShopInteraction interaction = room.GetComponentInChildren<ShopInteraction>();
            interaction.Initialize(textPrompt, shopMenu);
            shopMenu.GetComponentInParent<ShopManager>().populateShop();
        }
        if(type == RoomType.Rest)
        {
            player.GetComponent<PlayerManager>().hasDefBoosted = false;
        }
        Time.timeScale = 1; //resume
    }
}

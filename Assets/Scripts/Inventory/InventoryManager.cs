using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.UI;

//Used to manage the players inventory
public class InventoryManager : MonoBehaviour, IItemSlotOwner
{
    public GameObject inventoryMenu;
    private bool activated; //Whether or not menu is activated
    private int inUse; //Keep track of how many slots have been used
    private int maxSlots = 15;

    [SerializeField] private PlayerManager player; //A ref to the player for stat changes
    [SerializeField] private Sprite emptySprite; //UIMask for empty slots

    public ItemSlot armourSlot; //Can only be used for armour
    //Stats
    [SerializeField] private TMP_Text healthStat;
    [SerializeField] private TMP_Text defenceStat;
    [SerializeField] private TMP_Text speedStat;
    [SerializeField] private TMP_Text coinsStat;
    [SerializeField] private TMP_Text mainHealth; //Reference to the HP on the main UI

    public List<ItemSlot> itemSlots; //keep track of the items held

    //References to Inventory Description side (update them)
    [SerializeField] private Image detailsImage;
    [SerializeField] private TMP_Text detailsName;
    [SerializeField] private TMP_Text detailsDescription;


    void Update()
    {
        updateMainHealth();
        if (Input.GetButtonDown("Inventory") && activated)
        {
            Time.timeScale = 1; //Unpauses the game when exit inventory
            inventoryMenu.SetActive(false);
            activated =  false;
        }
        else if (Input.GetButtonDown("Inventory") && !activated)
        {
            refreshStats();
            //Time.timeScale = 0; //Pauses the game when in the inventory
            inventoryMenu.SetActive(true);
            activated = true;
        }
    }

    /// <summary>
    /// Attempts to add the add the item to the inventory
    /// </summary>
    /// <param name="itemData">The item data, containing name, icon and description</param>
    /// <returns></returns>
    public bool TryAddItem(ItemData itemData)
    {
        if(inUse==maxSlots) return false; //Dont add if inventory is full
        for (int i = 0; i < itemSlots.Count; i++)
        {
            if (!itemSlots[i].isFilled)
            {
                itemSlots[i].AddItem(itemData); //Add the item to the slot
                inUse++;
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Deselects all of the slots
    /// Removes the border and the "selected" attribute
    /// </summary>
    public void DeselectAllSlots()
    {
        foreach (ItemSlot slot in itemSlots)
        {
            slot.selectedBorder.SetActive(false);
            slot.selected = false;
        }
        ClearItemDetails(); //Clears the details section
    }

    /// <summary>
    /// Shows the details of a specific item in the details panel
    /// </summary>
    /// <param name="slot">The slot containing the item to display</param>
    public void ShowItemDetails(ItemSlot slot)
    {
        detailsImage.sprite = slot.itemData.icon;
        detailsName.text = slot.itemData.itemName;
        detailsDescription.text = slot.itemData.description;
    }

    /// <summary>
    /// Used to wipe the details (right) section of the inventory panel
    /// </summary>
    public void ClearItemDetails()
    {
        detailsImage.sprite = emptySprite;
        detailsName.text = string.Empty;
        detailsDescription.text = string.Empty;
    }

    /// <summary>
    /// Attempts to use the selected item to change the players' stats
    /// If the item is armour, equip it to the armour slot and swap with original
    /// </summary>
    public void UseSelected()
    {
        ItemSlot selectedSlot = itemSlots.Find(slot => slot.selected);
        if(selectedSlot==null || selectedSlot.itemData==null) return;

        //If an armour piece
        if(selectedSlot.itemData.category == ItemCategory.Armour)
        {
           EquipArmour(selectedSlot);
           return; //so rest of code doesnt run
        }

        if(!player.ApplyItem(selectedSlot.itemData)) return; //If the player cant apply the item
        selectedSlot.ClearItem();
        inUse--;
        ClearItemDetails();
        refreshStats();
    }

    /// <summary>
    /// Discards the current selected item from the players inventory
    /// </summary>
    public void TossSelected()
    {
        ItemSlot selectedSlot = itemSlots.Find(slot => slot.selected);
        if(selectedSlot==null) return; //if no selected
        selectedSlot.ClearItem();
        inUse--;
        ClearItemDetails();
    }

    /// <summary>
    /// Equips the currently selected armour piece
    /// Swaps with the piece the player is wearing if applicable
    /// </summary>
    /// <param name="selected">The slot that is currently selected in the inventory</param>
    public void EquipArmour(ItemSlot selected)
    {
        ItemData oldArmour = armourSlot.itemData;
        ItemData newArmour = selected.itemData;

        armourSlot.AddItem(newArmour);

        if (oldArmour == null)
        {
            selected.ClearItem(); //just clear selected and decrease in use
            inUse--;    
        }
        else
        {
            selected.AddItem(oldArmour); //swap new with old
        }
        float oldDefence = 0;
        if(oldArmour!=null) oldDefence+=oldArmour.amount;
        player.defence += newArmour.amount - oldDefence;
        DeselectAllSlots();
        refreshStats();
    }

    /// <summary>
    /// Refreshes the health, defence and speed stats displayed in the inventory window
    /// </summary>
    public void refreshStats()
    {
        healthStat.text = "HP: \n"+player.health+"/"+player.maxHealth;
        defenceStat.text = "Def: \n"+player.defence;
        speedStat.text = "Spd: \n"+player.speed; 
        coinsStat.text = "Coins: \n"+player.coins; 
        mainHealth.text = "HP: "+player.health+"/"+player.maxHealth;
    }

    //Updates the main UI health
    private void updateMainHealth()
    {
        if(player.health/player.maxHealth <= 0.2) //If health less than 20% set to red else white
        {
            mainHealth.color = new Color(255,0,0);
        }
        else
        {
            mainHealth.color = new Color(255,255,255);
        }
    }

    public bool isInventoryFull()
    {
        return inUse>=maxSlots;
    }
}

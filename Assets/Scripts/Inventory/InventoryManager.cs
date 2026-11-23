using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

//Used to manage the players inventory
public class InventoryManager : MonoBehaviour
{
    public GameObject inventoryMenu;
    public List<ItemSlot> itemSlots; //keep track of the items held
    private bool activated; //Whether or not menu is activated
    private int inUse; //Keep track of how many slots have been used
    private int maxSlots = 15;

    //Inventory Description side (update them)
    [SerializeField] private Image detailsImage;
    [SerializeField] private TMP_Text detailsName;
    [SerializeField] private TMP_Text detailsDescription;


    void Update()
    {
        if (Input.GetButtonDown("Inventory") && activated)
        {
            Time.timeScale = 1; //Unpauses the game when exit inventory
            inventoryMenu.SetActive(false);
            activated =  false;
        }
        else if (Input.GetButtonDown("Inventory") && !activated)
        {
            Time.timeScale = 0; //Pauses the game when in the inventory
            inventoryMenu.SetActive(true);
            activated = true;
        }
    }

    /// <summary>
    /// Attempts to add the add the item to the inventory
    /// </summary>
    /// <param name="itemName">The name of the item to add</param>
    /// <param name="sprite">The sprite (image) of the item</param>
    /// <param name="itemDescription">The description of the item</param>
    /// <returns></returns>
    public bool TryAddItem(string itemName, Sprite sprite, string itemDescription)
    {
        if(inUse==maxSlots) return false; //Dont add if inventory is full
        for (int i = 0; i < itemSlots.Count; i++)
        {
            if (!itemSlots[i].isFilled)
            {
                itemSlots[i].AddItem(itemName, sprite, itemDescription); //Add the item to the slot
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
        detailsImage.sprite = slot.itemSprite;
        detailsName.text = slot.itemName;
        detailsDescription.text = slot.itemDescription;
    }

    /// <summary>
    /// Used to wipe the details (right) section of the inventory panel
    /// </summary>
    public void ClearItemDetails()
    {
        detailsImage.sprite = null;
        detailsName.text = string.Empty;
        detailsDescription.text = string.Empty;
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
}

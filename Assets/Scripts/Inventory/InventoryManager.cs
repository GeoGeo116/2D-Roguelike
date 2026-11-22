using System;
using System.Collections.Generic;
using UnityEngine;

//Used to manage the players inventory
public class InventoryManager : MonoBehaviour
{
    public GameObject inventoryMenu;
    public List<ItemSlot> itemSlots; //keep track of the items held
    private bool activated; //Whether or not menu is activated
    private int maxSlots = 20;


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

    public bool TryAddItem(string itemName, Sprite sprite)
    {
        if(itemSlots.Count==maxSlots) return false; //Dont add if inventory is full
        for (int i = 0; i < itemSlots.Count; i++)
        {
            if (!itemSlots[i].isFilled)
            {
                itemSlots[i].AddItem(itemName, sprite); //Add the item to the slot
                return true;
            }
        }
        return false;
    }
}

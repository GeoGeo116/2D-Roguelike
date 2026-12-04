using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour, IItemSlotOwner
{
    public GameObject shopMenu; //To enable and disable
    private bool activated; 
    
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private PlayerManager player;

    //References to Shop Description side (update them)
    [SerializeField] private Image detailsImage;
    [SerializeField] private TMP_Text detailsName;
    [SerializeField] private TMP_Text detailsDescription;
    [SerializeField] private TMP_Text detailsCost;
    [SerializeField] private Button detailsBuyButton;
    [SerializeField] private TMP_Text coins;

    public List<ItemSlot> shopSlots; //keep track of the items displayed in the shop
    public List<ItemData> allItems; //To choose randomly what items to use

    void Awake()
    {
        coins.text = "Coins: "+player.coins;
    }

    public void populateShop()
    {
        foreach (ItemSlot slot in shopSlots)
        {
            if(slot==null)continue;
            int randomIndex = Random.Range(0, allItems.Count);
            slot.AddItem(allItems[randomIndex]);
        }
    }

    /// <summary>
    /// Deselects all of the slots
    /// Removes the border and the "selected" attribute
    /// </summary>
    public void DeselectAllSlots()
    {
        foreach (ItemSlot slot in shopSlots)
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
        detailsCost.text = "Cost: "+slot.itemData.cost;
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

    public void tryBuyItem()
    {
        ItemSlot selectedSlot = shopSlots.Find(slot => slot.selected);
        ItemData item = selectedSlot.itemData;

        if(selectedSlot==null || selectedSlot.itemData==null) return;
        if(!player.spendCoins(item.cost)) return;

        if (!inventoryManager.TryAddItem(item))
        {
            player.addCoins(item.cost);
            return;
        }
        selectedSlot.ClearItem();
        coins.text = "Coins: "+player.coins;
    }
}

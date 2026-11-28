using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//Initially a blank slot in the inventory UI
//Slot is updated to a weapon when obtained
public class ItemSlot : MonoBehaviour, IPointerClickHandler //Used to detect clicks (for selecting item)
{
    public ItemData itemData;
    public bool isFilled; //To check whether the slot is in use

    [SerializeField] private Image itemImage;
    [SerializeField] private Sprite emptySprite; //Use UImask for empty sprite image

    //Used to display border if currently selected
    public GameObject selectedBorder;
    public bool selected; 

    private InventoryManager inventoryManager;

    void Start()
    {
        inventoryManager = GameObject.Find("Inventory Panel").GetComponent<InventoryManager>();
    }

    /// <summary>
    /// Adds an item to the inventory (slot)
    /// </summary>
    /// <param name="itemData">The item data, containing name, icon and description</param>
    public void AddItem(ItemData itemData)
    {
        this.itemData = itemData;
        isFilled = true; //Slot has been set
        itemImage.sprite = itemData.icon; //Update the item slots image
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Left)
        {
            OnLeftClick();
        }
    }

    /// <summary>
    /// On click of a slot, select the slot if not already selected
    /// Or deselect if already selected
    /// </summary>
    public void OnLeftClick()
    {
        if(!isFilled) return; //To prevent clicking empty slots
        bool wasSelected = selected; //to remember if it was selected before deselecting all
        inventoryManager.DeselectAllSlots();
        if (wasSelected) return;

        selectedBorder.SetActive(true);
        selected = true;
        inventoryManager.ShowItemDetails(this); //Updates the description side
    }
    
    /// <summary>
    /// Called on item toss to remove the item from the players inventory
    /// </summary>
    public void ClearItem()
    {
        itemData = null;
        isFilled = false;
        selected = false;
        selectedBorder.SetActive(false);
        itemImage.sprite = emptySprite;
    }
}

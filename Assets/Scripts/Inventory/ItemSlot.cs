using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//Initially a blank slot in the inventory UI
//Slot is updated to a weapon when obtained
public class ItemSlot : MonoBehaviour, IPointerClickHandler //Used to detect clicks (for selecting item)
{
    public string itemName;
    public Sprite itemSprite;
    public string itemDescription;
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
    /// <param name="itemName">The name of the item to add</param>
    /// <param name="sprite">The sprite (image) of the item to add</param>
    /// <param name="itemDescription">The description of the item to add</param>
    public void AddItem(string itemName, Sprite sprite, string itemDescription)
    {
        this.itemName = itemName;
        this.itemSprite = sprite;
        this.itemDescription = itemDescription;
        isFilled = true; //Slot has been set
        itemImage.sprite = sprite; //Update the item slots image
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
        itemName = null;
        itemSprite = emptySprite;
        itemDescription = null;
        isFilled = false;
        selected = false;
        selectedBorder.SetActive(false);
        itemImage.sprite = emptySprite;
    }
}

using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public interface IItemSlotOwner
{
    void DeselectAllSlots();
    void ShowItemDetails(ItemSlot slot);
}

//Initially a blank slot in the UI
//Slot is updated to a weapon when obtained
public class ItemSlot : MonoBehaviour, IPointerClickHandler //Used to detect clicks (for selecting item)
{
    public ItemData itemData;
    public bool isFilled; //To check whether the slot is in use
    public bool noSelect; //To prevent slots from being clicked

    [SerializeField] private Image itemImage;
    [SerializeField] private Sprite emptySprite;//Use UImask for empty sprite image

    //Used to display border if currently selected
    public GameObject selectedBorder;
    public bool selected; 

    [SerializeField] private GameObject ownerObject;
    private IItemSlotOwner owner;

    void Awake()
    {
        if (ownerObject == null)
    {
        Debug.LogError($"{name} has no owner object assigned.", this);
        return;
    }
    owner = ownerObject.GetComponent<IItemSlotOwner>();
    if (owner == null)
        Debug.LogError($"{ownerObject.name} has no component implementing IItemSlotOwner.", ownerObject);
    }

    /// <summary>
    /// Adds an item to the item slot (slot)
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
        Debug.Log((isFilled, noSelect, owner));
        if(!isFilled || noSelect || owner==null) return; //To prevent clicking empty slots or armour slot
        bool wasSelected = selected; //to remember if it was selected before deselecting all
        owner.DeselectAllSlots();
        if (wasSelected) return;

        selectedBorder.SetActive(true);
        selected = true;
        owner.ShowItemDetails(this); //Updates the description side
    }
    
    /// <summary>
    /// Called on item toss to remove the item from the item slot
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

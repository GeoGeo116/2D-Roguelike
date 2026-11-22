using UnityEngine;
using UnityEngine.UI;

//Initially a blank slot in the inventory UI
//Slot is updated to a weapon when obtained
public class ItemSlot : MonoBehaviour
{
    public string itemName;
    public Sprite itemSprite;
    public bool isFilled; //To check whether the slot is in use

    [SerializeField] private Image itemImage;

    public void AddItem(string itemName, Sprite sprite)
    {
        this.itemName = itemName;
        this.itemSprite = sprite;
        isFilled = true; //Slot has been set
        itemImage.sprite = sprite; //Update the item slots image
    }
}

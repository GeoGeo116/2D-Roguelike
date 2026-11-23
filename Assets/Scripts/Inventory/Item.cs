using UnityEngine;
using UnityEngine.UIElements;

//Attached to the item, handles collisions and holds reference to
//its item data
public class Item : MonoBehaviour
{
    [SerializeField] string itemName;  //The items name
    [SerializeField] Sprite sprite; //A reference to the items image
    [TextArea][SerializeField] string itemDescription;
    private InventoryManager inventoryManager;

    void Start()
    {
        inventoryManager = GameObject.Find("Inventory Panel").GetComponent<InventoryManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            //Adds the item to the players inventory when "picked up"
            if(inventoryManager.TryAddItem(itemName, sprite, itemDescription))
            {
                Destroy(gameObject); //Only destroy on successful pickup
            }
        }
    }

}

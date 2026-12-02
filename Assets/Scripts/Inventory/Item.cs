using UnityEngine;
using UnityEngine.UIElements;

//Attached to the item, handles collisions and holds reference to
//its item data
public class Item : MonoBehaviour
{
    [SerializeField] private ItemData itemData;
    private InventoryManager inventoryManager;

    void Start()
    {
        inventoryManager = GameObject.Find("Inventory Panel").GetComponent<InventoryManager>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            //Adds the item to the players inventory when "picked up"
            if(inventoryManager.TryAddItem(itemData))
            {
                Destroy(gameObject); //Only destroy on successful pickup
            }
        }
    }

}

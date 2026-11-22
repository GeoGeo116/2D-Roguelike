using UnityEngine;
using UnityEngine.UIElements;

//Attached to the item, handles collisions and holds reference to
//its item data
public class Item : MonoBehaviour
{
    [SerializeField] string itemName;  //The items name
    [SerializeField] Sprite sprite; //A reference to the items image
    private InventoryManager inventoryManager;

    void Start()
    {
        //"InChildren" just in case i move this script to another object
        inventoryManager = GameObject.Find("Inventory Panel").GetComponentInChildren<InventoryManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Debug.Log("Collision detected");
            //Adds the item to the players inventory when "picked up"
            if(inventoryManager.TryAddItem(itemName, sprite))
            {
                Destroy(gameObject); //Only destroy on successful pickup
            }
            
        }
    }

}

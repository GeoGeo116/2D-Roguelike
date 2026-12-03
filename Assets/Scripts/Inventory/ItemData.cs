using UnityEngine;

public enum ItemCategory{Food, Armour, Scroll, Totem}; //What item type it is
public enum Stat {Defence, Speed, Health, MaxHealth}; //Which stat it affects

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]

///Used to create item data scripts
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    [TextArea] public string description;
    public int cost;

    public ItemCategory category;
    public Stat stat; //Scrollsl only
    public float amount; //How much to change by 
    [Min(0)] public float duration; //How long affect lasts (scrolls)
}

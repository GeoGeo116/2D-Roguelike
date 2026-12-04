using System;
using System.Collections;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    //Player attributes
    public float health;
    public float maxHealth;
    public float defence; //Multiplicative, e.g. 50 defence reduces health by 50%
    public float speed;
    public int attackDamage;
    public string weaponType; //Can be sword, gun, axe...
    public int coins; //Currency for shop

    public bool hasDefBoosted; //For defence boost in rest room
    public bool hasCollectedTreasure; //for combat room

    [SerializeField] private RouteManager routeManager; //Reference to the route manager
    [SerializeField] private AudioClip treasurePickupSound;
    private bool isDead;

    //Stats initially set depending on weapon type
    void Start()
    {
        health = 100;
        maxHealth = 100;
        coins = 100;
        switch (weaponType)
        {
            case "sword":
                speed = 4;
                defence = 25;
                attackDamage = 34;
                break;
            case "gun":
                speed = 5;
                defence = 10;
                attackDamage = 20;
                break;
            case "axe":
                speed = 3;
                defence = 50;
                attackDamage = 50;
                break;
            default:
                defence = 0;
                attackDamage = 34;
                break;
        }
    }

    /// <summary>
    /// Used to apply effects, buffs or other changes to the player.
    /// Can buff or nerf certain attributes either permenantly or temporarily
    /// </summary>
    /// <param name="itemData">The data of the item the player is trying to use</param>
    /// <returns>Returns true if the player can use it, false if thye cannot</returns>
    public bool ApplyItem(ItemData itemData)
    {
        
        if (itemData == null)
        {
            return false; //Maybe display no item selected in desc side
        }

        switch (itemData.category)
        {
            case ItemCategory.Food:
                if(health>=maxHealth)  return false;
                health = Mathf.Min(maxHealth, health+itemData.amount); //Heals to new or max HP, not over
                return true;
            case ItemCategory.Scroll:
                if(itemData.duration > 0) //If not temporary
                {
                    StartCoroutine(ApplyTempStat(itemData.stat, itemData.amount, itemData.duration));
                    return true;
                }
                else
                {
                    return ChangeStat(itemData.stat, itemData.amount);
                }
            default:
                return false;
        }
    }

    /// <summary>
    /// Updates a specific stat for the player (for scroll use)
    /// This change is permenant
    /// </summary>
    /// <param name="stat">The target stat/attribute (e.g. health etc.)</param>
    /// <param name="amount">How much to change the stat by</param>
    /// <returns>Whether or not the effect can be applied</returns>
    private bool ChangeStat(Stat stat, float amount)
    {
        switch (stat)
        {
            case Stat.Defence:
                defence += amount;
                return true;
            case Stat.Health:
                if(health>=maxHealth)  return false;
                health = Mathf.Clamp(health+amount, 0, maxHealth); //So it doesnt go below 0 (temp effects)
                return true;
            case Stat.MaxHealth:
                maxHealth = Mathf.Max(1, maxHealth+amount); //So it doesnt go below 1 (temp)
                health = Mathf.Min(health,maxHealth);
                return true;
            case Stat.Speed:
                speed+=amount;
                return true;
            default:
                return false;
        }
    }

    /// <summary>
    /// Applies a temporary change to the player, most commonly from scrolls
    /// </summary>
    /// <param name="stat">The stat/attribute to change</param>
    /// <param name="amount">How much to change the stat by</param>
    /// <param name="duration">How long the stat change lasts for (in seconds)</param>
    /// <returns></returns>
    private IEnumerator ApplyTempStat(Stat stat, float amount, float duration)
    {
        ChangeStat(stat, amount);
        yield return new WaitForSeconds(duration); //Waits for <duration> seconds before removing (using coroutines)
        ChangeStat(stat, -amount);
    }

    public void addCoins(int amount)
    {
        coins += amount;
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || isDead || health <= 0f) return;

        float damageReduction = Mathf.Clamp(defence, 0f, 75f) / 100f;
        float previousHealth = health;
        float damageTaken = amount * (1f - damageReduction);
        health = Mathf.Max(0f, health - damageTaken);
        ShowDamagePopup(transform.position, previousHealth - health, true);

        if (health <= 0f)
        {
            isDead = true;
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }
    }

    public void ShowDamagePopup(Vector3 position, float damage, bool playerWasHit)
    {
        StartCoroutine(DamagePopup.Display(position, damage, playerWasHit));
    }

    /// <summary>
    /// Attempts to spend <amount> number of coins
    /// </summary>
    /// <param name="amount">The amount of coins trying to be spent, typically the cost of an item</param>
    /// <returns>Returns true if the purchase can be made, false if not</returns>
    public bool spendCoins(int amount)
    {
        if (amount > coins)
        {
            return false;
        }
        coins -= amount;
        return true;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Exit")
        {
            routeManager.RoomCleared();
        }
        if(collision.tag == "HealthBoost")
        {
            health = maxHealth;
        }
        if(collision.tag == "DefBoost" && !hasDefBoosted)
        {
            defence += 5;
            hasDefBoosted = true;
        }
        if(collision.tag == "Treasure" && !hasCollectedTreasure)
        {
            coins += 100;
            hasCollectedTreasure = true;
            AudioSource.PlayClipAtPoint(treasurePickupSound, transform.position, 1f);    
        }
    }

}

public static class DamagePopup
{
    public static IEnumerator Display(Vector3 position, float damage, bool playerWasHit)
    {
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;
        if (font == null)
        {
            Debug.LogError("Damage popups require a default TextMesh Pro font asset.");
            yield break;
        }

        GameObject popupObject = new GameObject("Damage Popup");
        popupObject.transform.position = position + Vector3.up * 0.7f;

        TextMeshPro text = popupObject.AddComponent<TextMeshPro>();
        text.font = font;
        text.fontSize = 12f;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.text = damage.ToString("0.#");
        text.color = playerWasHit ? new Color(1f, 0.2f, 0.2f) : new Color(1f, 0.85f, 0.2f);

        MeshRenderer renderer = popupObject.GetComponent<MeshRenderer>();
        if (renderer != null)
            renderer.sortingOrder = 100;

        const float duration = 0.8f;
        float elapsed = 0f;
        Color startingColor = text.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            popupObject.transform.position += Vector3.up * (0.6f * Time.deltaTime);

            Color color = startingColor;
            color.a = 1f - Mathf.Clamp01(elapsed / duration);
            text.color = color;

            yield return null;
        }

        if (popupObject != null)
            UnityEngine.Object.Destroy(popupObject);
    }
}

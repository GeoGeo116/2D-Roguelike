using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    //Player attributes
    public float health;
    public float maxHealth;
    public float defence;
    public float speed;
    public float range; 
    public string weaponType; //Can be sword, gun, axe...

    //Stats initially set depending on weapon type
    void Start()
    {
        health = 100;
        switch (weaponType)
        {
            case "sword":
                speed = 2;
                range = 2; //Calibrate later
                defence = 25;
                break;
            case "gun":
                speed = 2.5f;
                range = 10;
                defence = 10;
                break;
            case "axe":
                speed = 1.5f;
                range = 1;
                defence = 50;
                break;
            default:
                defence = 0;
                break;
        }
    }

    void Update()
    {
        
    }

    
}

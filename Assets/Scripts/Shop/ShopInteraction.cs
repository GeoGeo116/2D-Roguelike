using UnityEngine;
using TMPro;

public class ShopInteraction : MonoBehaviour
{
    [SerializeField] private TMP_Text textPrompt;
    [SerializeField] private GameObject shopMenu;
    private bool playerNearby;
    private bool shopOpen;

    void Start()
    {
        textPrompt.gameObject.SetActive(false);
        shopMenu.SetActive(false);
    }

    void Update()
    {
        if(!playerNearby) return;

        if (Input.GetButtonDown("Interact"))
        {
            shopOpen = !shopOpen;
            shopMenu.SetActive(shopOpen);

            if(!shopOpen) textPrompt.text = "Press F to open shop";
            else textPrompt.text = "";
        }
    }

    public void Initialize(TMP_Text prompt, GameObject menu)
    {
        textPrompt = prompt;
        shopMenu = menu;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNearby = true;

        if (!shopOpen)
        {
            textPrompt.text = "Press F to open shop";
            textPrompt.gameObject.SetActive(true);
        }
    }


    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNearby = false;
        shopOpen = false;
        shopMenu.SetActive(false);
        textPrompt.gameObject.SetActive(false);
    }
}

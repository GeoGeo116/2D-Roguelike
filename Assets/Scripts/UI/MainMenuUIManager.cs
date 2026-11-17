using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUIManager : MonoBehaviour
{
    public void OnPlayPress() //Play game from main menu
    {
        SceneManager.LoadScene("level01");
    }

    public void OnCreditsPress() //Show credits from main menu
    {
        
    }

    public void OnSettingsPress() //Show settings from main menu
    {
        
    }

    public void OnGameExitPress() //Quit game from menu
    {
        Application.Quit();
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{

    public GameObject pauseUI;
    public GameObject inventoryUI;
    public void OnGameRestartPress()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnGameResumePress() //Resume game from menu
    {
        Time.timeScale = 1; //Resume game
        pauseUI.SetActive(false);
    }

    public void OnGameExitPress() //Quit game from menu
    {
        Application.Quit();
    }

    public void OnEnterPausePress() //Enter pause menu via pause button
    {
        Time.timeScale = 0; //pause game
        pauseUI.SetActive(true);
    }

}
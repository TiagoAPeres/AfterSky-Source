using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameMenu : MonoBehaviour
{

    void Update()
    {
        
    }

    public void LoadMainMenu()
    {
        //Time.timeScale = 0f;
        Debug.Log("Loading menu");
        SceneManager.LoadScene("Main Menu");
    }

    public void QuittingGame()
    {
        Debug.Log("Quitting game");
        Application.Quit();
    }
}

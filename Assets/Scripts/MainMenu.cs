using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public AudioSource trackSound, clickSound;
    public GameObject mainMenu, startScreen;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            startScreen.SetActive(false);
            mainMenu.SetActive(true);
        }
    }

    public void StartGame()
    {
        clickSound.Play();
        trackSound.Stop();
        

        //Invoke("LoadMaingame", 1);
        LoadMaingame();

    }

    public void LoadMaingame()
    {
        Debug.Log("Loading game");
        SceneManager.LoadScene("Main Game");
        Time.timeScale = 1f;
        Cursor.visible = false;
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game");
        Application.Quit();
    }
}

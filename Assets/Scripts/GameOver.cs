using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameOver : MonoBehaviour
{
    
    public string menuSceneName = "MainMenu";
    public SceneFader sceneFader;
   

    public void RetryGame()
    {
       // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        sceneFader.FadeTo(SceneManager.GetActiveScene().name);
    }


    public void MainMenu()
    {
       // SceneManager.LoadScene("MainMenu");
        sceneFader.FadeTo(menuSceneName);
        Debug.Log("Go to Main Menu");
    }
}

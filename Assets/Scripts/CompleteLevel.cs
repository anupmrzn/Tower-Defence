using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CompleteLevel : MonoBehaviour
{
     public string menuSceneName = "MainMenu";
    public string nextLevel = "Level02";
    public int levelToUnlocked = 2;
    public SceneFader sceneFader;


    public void ContinueGame()
    {
        PlayerPrefs.SetInt("levelReached", levelToUnlocked);
        sceneFader.FadeTo(nextLevel);      
    }


    public void MainMenu()
    {
       // SceneManager.LoadScene("MainMenu");
        sceneFader.FadeTo(menuSceneName);
        Debug.Log("Go to Main Menu");
    }
}

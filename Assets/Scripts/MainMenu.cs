using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    public string levelToLoad = "MainLevel";
    public SceneFader sceneFader;
    // Start is called before the first frame update
    void Start()
    {
       // sceneFader = GameObject.Find("SceneFader").GetComponent<SceneFader>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayGame()
    {
        Debug.Log("Play Game!!!");
        //SceneManager.LoadScene(levelToLoad);
        //FindObjectOfType<SceneFader>().FadeTo(levelToLoad);
        sceneFader.FadeTo(levelToLoad);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game!!!");
        Application.Quit();
    }
}

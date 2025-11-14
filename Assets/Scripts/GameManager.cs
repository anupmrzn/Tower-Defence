using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static bool isGameOver;
    public GameObject gamOverUI;
    public GameObject completeLevelUI;
    private void Start()
    {
        isGameOver = false;
    }
    // Update is called once per frame
    void Update()
    {
        if (isGameOver)
            return;
        
        if(PlayerStats.lives <= 0)
        {
            GameOver();
           
        }
    }

    private void GameOver()
    {
        isGameOver = true;
        Debug.Log("Game Over!!!");
        gamOverUI.SetActive(true);
       // StartCoroutine(LoadScene(2f));

    }

    IEnumerator LoadScene(float time)
    {
        StartCoroutine(TurretBuildManager.instance.MessageToShow("GAME OVER!!"));
        Debug.Log("Game Over!!!");
        yield return new WaitForSeconds(time);
       // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


    public void WinLevel()
    {
        //Debug.Log("Level Won");
        isGameOver = true;
        completeLevelUI.SetActive(true);
    }
}

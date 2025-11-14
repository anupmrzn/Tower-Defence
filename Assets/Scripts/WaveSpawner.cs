using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class WaveSpawner : MonoBehaviour
{
    public static int enemiesAlive = 0;

    public Wave[] waves;
    public Transform spawnPoint;


    public float timeBetweenWavesSpawned = 5f;// time interval to spawn enemy waves..
    private float countdown = 2f;//time taken to spawn 1st wave..
    private int waveIndex = 0; //count of enemy to spawn..
    public TextMeshProUGUI waveCounterText;


    public GameManager gameManager;

    private void Update()
    {
        if (enemiesAlive > 0)
        {
            return;
        }

        if (waveIndex == waves.Length)
        {
            gameManager.WinLevel();
            this.enabled = false;
        }

        if (countdown <= 0f)
        {
            StartCoroutine(SpawnWaves());
            countdown = timeBetweenWavesSpawned; // we dont want to our countdown to be at 0 so once the count down reaces 0 the again updated to timeBetweenWavesSpawned..
            return;
        }

        //we want some kind of way to decrease the countdown time by 1 every second and we want to do this every frame..
        countdown -= Time.deltaTime;

        countdown = Mathf.Clamp(countdown, 0f, Mathf.Infinity);

        waveCounterText.GetComponent<TextMeshProUGUI>().text = "InComing Waves In: " + string.Format("{0:00.00}", countdown); //Math.Round(countdown).ToString(); //math.floor or round simply cut of the decimal
    }

    //we made this function ienumerator in order to fix enemy overlapping
    //with each other while spawning..so that enemy gets instantiat sequential order..
    IEnumerator SpawnWaves()
    {
        PlayerStats.rounds++;
        Debug.Log("number of Rounds: " + PlayerStats.rounds);

        Wave wave = waves[waveIndex];

        enemiesAlive = wave.count;

        Debug.Log("Wave Incomming");
        for (int i = 0; i < wave.count; i++)
        {
            SpawnEnemy(wave.enemy);
            yield return new WaitForSeconds(1 / wave.rate);
        }
        waveIndex++; // if waveIndex ++ first then it should start from 0 else it must be 1..

        
    }

    //from here we spawn enemies..
    private void SpawnEnemy(GameObject enemy)
    {
        Instantiate(enemy, spawnPoint.position, spawnPoint.rotation);       
    }
}

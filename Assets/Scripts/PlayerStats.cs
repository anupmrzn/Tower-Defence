using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static int money;
    public int startMoney = 400;

    public static int lives;
    public int startLive = 20;

    public static int rounds;
   // public int startRounds = 0;
    private void Start()
    {
        money = startMoney;
        lives = startLive;

        rounds = 0;
    }
}

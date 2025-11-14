using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TurretBluePrint 
{
    [Header("Build the Turret")]
    public GameObject prefab;
    public int cost;

    [Header("Updrade the Turret")]
    public GameObject upgradedPrefab;
    public int upgradeCost;
    
    [Header("Sell the Turret")]
    public int sellAmount;

    public int GetSellAmount()
    {
        return cost / 2;
    }
}

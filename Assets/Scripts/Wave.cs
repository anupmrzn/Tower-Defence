using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Wave 
{
    public GameObject enemy;// enemy prefab
    public int count; //amount of enemies to spawn..
    public float rate; // gap between enemy spawned..
}

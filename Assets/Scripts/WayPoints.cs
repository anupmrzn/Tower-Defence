using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WayPoints : MonoBehaviour
{
    public static Transform[] wayPoints;

    private void Awake()
    {
        //here we find all the different object i.e child of the waypoints object..which is parent..
        //and load them in the wayPoints array..
        wayPoints = new Transform[transform.childCount];

        for (int i = 0; i < wayPoints.Length; i++)
        {
            //here we get child of index i..here we are iterrating to every child of the wayPoints object..
           wayPoints[i] = transform.GetChild(i);//pushing the waypoints to the array of the ith slot..
        }
    }
   
}

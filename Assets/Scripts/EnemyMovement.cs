using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemyMovement : MonoBehaviour
{
    private Enemy enemy;

    [Header("wayPoints")]
    private Transform target;// this is waypoint target..
    private int wavePointIndex = 0;

    // Start is called before the first frame update
    void Start()
    {
        enemy = GetComponent<Enemy>();
        target = WayPoints.wayPoints[0];
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = target.position - transform.position;
        //translate basically means to moves the transform in the direction and distance of the translation..translation is given by the vector..
        transform.Translate(direction.normalized * enemy.speed * Time.deltaTime);//to make sure this is always gona have same length and fixed speed..so the on;y thing controlling our speed is only our speed..(Time.deltaTime is for frame rate independent..runs same in every device)
        if (Vector3.Distance(transform.position, target.position) <= 0.4f)//check distance of transform and target position..
        {
            GetNextWayPoint();
        }

        //resets enemy speed once it is not targeted by the laser beam..
        enemy.speed = enemy.startSpeed;

    }


    private void GetNextWayPoint()
    {
        //to check if player reaches the last way point..
        if (wavePointIndex >= WayPoints.wayPoints.Length - 1)
        {
            EndPath();
            return;
        }
        wavePointIndex++;
        target = WayPoints.wayPoints[wavePointIndex];
    }

    public void EndPath()
    {
        PlayerStats.lives--;
        WaveSpawner.enemiesAlive--;
        Destroy(gameObject);
        Debug.Log("You Lose!!!");
    }
}

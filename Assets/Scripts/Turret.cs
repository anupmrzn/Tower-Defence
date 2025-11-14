using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour
{
    //here basically 2 part process..
    //1st one is finding the target and it should be within the range and it should be the nearest target..
    //2nd part is rotating to aim that target..
    [Header("Enemy")]
    private Transform target;
    public string enemytag = "Enemy";
    private Enemy targetEnemy;

    [Header("Attributes To Rotate Our Turret")]
    public Transform partToRotate;
    public float turnSpeed = 10f;

    [Header("Attributes To Shoot")]
    public float range = 15f;

    [Header("Bullet")]
    public GameObject bulletPrefabs;
    public Transform firePoint;
    public float fireRate = 1f;
    private float fireCountDown = 0f;

    [Header("Use laser")]
    public bool useLaser = false;
    public LineRenderer lineRenderer;
    public ParticleSystem impactEffect;
    public Light impactLight;
    public int damageOverTime = 30; //whatever this is set to is the amount of damage that the enemy will receive every second hit by our laser..

    public float slowAmount = 0.5f;
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("UpdateTarget", 0f, 0.5f);

    }

    //its gona find the closet one and check is the closet one is within the range and check if there is target is not..
    void UpdateTarget()
    {
        GameObject[] enimes = GameObject.FindGameObjectsWithTag(enemytag);

        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;
        foreach (GameObject enemy in enimes)
        {
            float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);//its gona return the distance in unity unites to be store in this float variable..
            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null && shortestDistance <= range)//that means that we found the enemy ie closest target..
        {
            target = nearestEnemy.transform;
            targetEnemy = nearestEnemy.GetComponent<Enemy>();
        }
        else
        {
            //loose connection to target is it get out of the range..
            target = null;
        }

    }


    // Update is called once per frame
    void Update()
    {
        if (target == null)
        {
            if(useLaser)
            {
                if(lineRenderer.enabled)
                {
                    lineRenderer.enabled = false;
                    impactEffect.Stop();
                    impactLight.enabled = false;
                }
            }
            return;
        }

        //Target lock On
        LockOnTarget();

        if (useLaser)
        {
            Laser();
        }

        else
        {
            if (fireCountDown <= 0)
            {
                Shoot();
                fireCountDown = 1f / fireRate;
            }

            fireCountDown -= Time.deltaTime;
        }



    }

    private void LockOnTarget()
    {
        Vector3 direction = target.position - transform.position;//distace ie target position - turret position..by wich we get distance between turret and enemy..
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        Vector3 actualRotaion = Quaternion.Lerp(partToRotate.rotation, lookRotation, Time.deltaTime * turnSpeed).eulerAngles;
        partToRotate.rotation = Quaternion.Euler(0f, actualRotaion.y, 0f);
    }

    private void Laser()
    {
        targetEnemy.TakeDamage(damageOverTime * Time.deltaTime);

        //slows down enemy...
        targetEnemy.Slow(slowAmount);

        if (!lineRenderer.enabled)
        {
            lineRenderer.enabled = true;
            impactEffect.Play();
            impactLight.enabled = true;
        }
        lineRenderer.SetPosition(0, firePoint.position);
        lineRenderer.SetPosition(1, target.position);

        Vector3 direction = firePoint.position - target.position;

        impactEffect.transform.rotation = Quaternion.LookRotation(direction);

        impactEffect.transform.position = target.position + direction.normalized;
    }



    private void Shoot()
    {
        Debug.Log("Shoot!!!!!!!");

        GameObject bullet_GO = Instantiate(bulletPrefabs, firePoint.position, firePoint.rotation);
        Bullet bullet = bullet_GO.GetComponent<Bullet>(); //check bullet script in bullet gameObject..

        if (bullet != null)
        {
            bullet.Chasetarget(target);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}

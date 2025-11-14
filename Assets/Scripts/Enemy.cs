using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Data")]
    public float startSpeed = 10f;
    [HideInInspector] public float speed;
    public float startHealth = 100;
    private float health;
    public int enemyWorth = 50;
    public GameObject enemyDeathEffect;

    [Header("Enemy HealthBar")]
    public Image healthBar;

    private bool isDead = false;
    private void Start()
    {
        speed = startSpeed;
        health = startHealth;
       
    }


    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount;

        healthBar.fillAmount = health / startHealth;

        if (health <= 0 && !isDead)
        {
            Die();
        }
    }

    public void Slow(float slowAmt)
    {
        speed = startSpeed * (1f - slowAmt);
    }

    void Die()
    {
        isDead = true;
        PlayerStats.money += enemyWorth;

        GameObject edeathEffect = Instantiate(enemyDeathEffect, transform.position, Quaternion.identity);
        Destroy(edeathEffect.gameObject, 5f);

        WaveSpawner.enemiesAlive--;

        Destroy(gameObject);
    }



}

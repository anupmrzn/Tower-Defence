using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Transform target;
    public float speed = 80f;
    public int damage;
    public float explosionRadius = 0f;
    public GameObject impactEffect;
    public void Chasetarget(Transform _target)
    {
        target = _target;
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return; // the reason to return here is that destroy might sometime takes time a bit before it happens or to process..therefore we dont want to continue down in our code while it is doing that..
        }

        Vector3 direction = target.position - transform.position;
        float distanceThisFrame = speed * Time.deltaTime;

        //check if the length of our direction vector is less or equal to distanceThisFrame ie the distance that we are going to move this frame that if we hit something..
        if (direction.magnitude <= distanceThisFrame) // we do this because this is basically the current distance to our target..
        {
            HitTarget();
            return;
        }

        transform.Translate(direction.normalized * distanceThisFrame, Space.World);//we make normalize to make sure that however close we are  to the object doesnt have effect that how fast  we are moving we want to move in a constant speed..
        transform.LookAt(target);
    }

    private void HitTarget()
    {
        Debug.Log("HIT!!!!");
        GameObject impactEffect_GO = Instantiate(impactEffect, transform.position, transform.rotation);
        Destroy(impactEffect_GO, 5f);

        if (explosionRadius > 0f)
        {
            Explode();
        }
        else
        {
            Damage(target);
        }

        //Destroy(target.gameObject);
        Destroy(gameObject);
    }

    private void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);

        foreach (Collider collider in colliders)
        {
            if (collider.tag == "Enemy")
            {
                Damage(collider.transform);
            }
        }
    }

    void Damage(Transform enemyGO)
    {
        Enemy enemy = enemyGO.GetComponent<Enemy>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }
        //Destroy(enemyGO.gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}

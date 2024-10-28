using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [HideInInspector]
    public EnemyRanged rangedAttackRef;

    private Rigidbody rb;



    private void Awake()
    {
        //Add a rigidBody component (removes having to do this for all projectiles)
        rb = gameObject.AddComponent<Rigidbody>();
        rb.useGravity = false;

        // Set the collision detection mode to continuous to make sure no tunneling occurs
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    private void Start()
    {
        // Have to set velocity in start because gun may not be defined when awake is called
        rb.velocity = rangedAttackRef.projectileSpeed * transform.forward;
    }

    private void EntityCheck(Collision other)
    {
        if(other.gameObject.TryGetComponent(out Entity entity))
        {
            if(rangedAttackRef.hitEffect)
            {
                GameObject hitEffect = Instantiate(rangedAttackRef.hitEffect, transform.position, transform.rotation);
            }
            
            entity.health.TakeDamage(rangedAttackRef.damage);
        }
    }

    private void OnCollisionEnter(Collision other) 
    {
        //TODO Quick fix for projectile hitting player
        if(!other.collider.CompareTag("Enemy"))
        {
            EntityCheck(other);
            Destroy(transform.root.gameObject);
        }
    }
}

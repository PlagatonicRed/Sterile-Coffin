using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [HideInInspector]
    public ProjectileGun gun;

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
        rb.velocity = gun.projectileSpeed * transform.forward;
    }

    private void EntityCheck(Collision other)
    {
        if(other.gameObject.TryGetComponent(out Entity entity))
        {
            if(gun.hitEffect)
            {
                GameObject hitEffect = Instantiate(gun.hitEffect, transform.position, transform.rotation);
            }
            entity.health.TakeDamage(gun.damage);
        }
    }

    private void OnCollisionEnter(Collision other) 
    {
        //TODO Quick fix for projectile hitting player
        if(!other.collider.CompareTag("Player"))
        {
            EntityCheck(other);
            Destroy(transform.root.gameObject);
        }
    }
}

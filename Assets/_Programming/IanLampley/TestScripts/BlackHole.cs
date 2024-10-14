using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackHole : Projectile
{
    public float gPull = 1;
    private void Update()
    {
        PlayerMovement playerMovement = FindObjectOfType<PlayerMovement>();

        Enemy[] enemies = FindObjectsOfType<Enemy>();


        
        Vector3 direction = transform.position - playerMovement.transform.position;

        float distance = direction.magnitude;

        //playerMovement.ApplyExternalForce(9.81f * gPull * Time.deltaTime * direction.normalized/(distance*distance));

        foreach(Enemy enemy in enemies)
        {
            direction = transform.position - enemy.transform.position;
            distance = direction.magnitude;

            enemy.GetComponent<Rigidbody>().AddForce(9.81f * (gPull/10)* direction.normalized/(distance*distance));
        }
    }
}

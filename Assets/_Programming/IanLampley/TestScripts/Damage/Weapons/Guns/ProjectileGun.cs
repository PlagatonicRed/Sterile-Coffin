using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/*
* This class defines a projectile based gun
*
*/
public class ProjectileGun : Gun
{

    [SerializeField]
    private GameObject projectilePrefab;

    protected override void Fire()
    {
        Quaternion direction = Quaternion.LookRotation(GetFireDirection());

        GameObject tempLaser = Instantiate(projectilePrefab, fireLocationTransform.position, direction);
    }
}

using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/*
* This class defines a projectile based gun
*
*/
public class ProjectileGun : Gun
{

    [SerializeField]
    private GameObject projectilePrefab;

    [SerializeField]
    public float projectileSpeed;

    protected override bool Fire()
    {
        if(fireRateTimer > 0)
        {
            return false;
        }


        Quaternion direction = Quaternion.LookRotation(GetFireDirection());

        GameObject projectileInstance = Instantiate(projectilePrefab, fireLocationTransform.position, direction);
        projectileInstance.GetComponentInChildren<Projectile>().gun = this;

        return true;
    }
}

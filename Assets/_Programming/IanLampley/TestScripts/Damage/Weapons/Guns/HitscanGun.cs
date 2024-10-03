using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/*
* This class defines a hitscan based weapon
*
*/
public class HitscanGun : Gun
{

    protected override void Fire()
    {
        Vector3 direction = GetFireDirection();

        Physics.Raycast(fireLocationTransform.position, direction, out RaycastHit destHit);

        // Returns true if a component of type T is found and instantiates a variable of the type
        // else returns false
        if(destHit.transform.gameObject.TryGetComponent(out Entity entity))
        {
            entity.health.TakeDamage(damage);
        }
        else
        {
            Debug.Log("No enemy hit");
        }

        //TODO Handle on hit after health and damage is fully implemented
    }
}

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

    protected override bool Fire()
    {
        Vector3 direction = GetFireDirection();


        // Returns true if a component of type T is found and instantiates a variable of the type
        if (Physics.Raycast(fireLocationTransform.position, direction, out RaycastHit destHit))
        {
            if(destHit.transform.gameObject.TryGetComponent(out Entity entity))
            {
                entity.health.TakeDamage(damage);
            }
        }

        return true;        
    }
}

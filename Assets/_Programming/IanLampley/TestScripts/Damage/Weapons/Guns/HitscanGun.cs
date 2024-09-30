using System.Collections;
using System.Collections.Generic;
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

        //TODO Handle on hit after health and damage is fully implemented
    }
}

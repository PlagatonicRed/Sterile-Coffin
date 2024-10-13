using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/*
* This class defines a beam gun
*
*/
public class BeamGun : Gun
{

    [SerializeField]
    private GameObject beamPrefab;

    //! Temp implememntation until beam class is finished
    protected override void Fire()
    {
        Quaternion direction = Quaternion.LookRotation(GetFireDirection());

        GameObject tempLaser = Instantiate(beamPrefab, fireLocationTransform.position, direction);
    }
}

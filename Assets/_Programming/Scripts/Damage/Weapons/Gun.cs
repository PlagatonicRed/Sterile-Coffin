using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/*
* This class the base behavior for gun weapons
*
*/
public abstract class Gun : Weapon
{

    [SerializeField]
    protected Transform fireLocationTransform;

    [SerializeField]
    protected float range;

    [SerializeField]
    protected float fireRate;

    protected abstract void Fire();
    
    protected Vector3 GetFireDirection()
    {
        // Fire A raycast from towards the camera forward vector
        if(Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit destHit, Mathf.Infinity, ~(1 <<LayerMask.NameToLayer("Player"))))
        {
            Vector3 direction = (destHit.point - fireLocationTransform.position).normalized;
            
            Debug.DrawRay(fireLocationTransform.position, destHit.point - fireLocationTransform.position, Color.red, 0.1f);
            return direction;
        }
        //if nothing is hit return a zero vector
        return Camera.main.transform.forward;
    }

    public override void Use()
    {
        Fire();
        if(AudioManager.instance)
        {
            AudioManager.instance.PlaySound(audioSource, "Gunshot_1");
        }
    }

    public override void StopUse()
    {

    }


}

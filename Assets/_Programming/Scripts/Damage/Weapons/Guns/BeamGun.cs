using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
/*
* This class defines a beam gun
*
*/
public class BeamGun : Gun
{

    [SerializeField]
    private Beam beam;

    protected LineRenderer lineRenderer;

    private bool isFiring = false;

    protected virtual void Start()
    {

        lineRenderer = GetComponent<LineRenderer>();
        if(lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }
        lineRenderer.positionCount = 2;
    }

    private void Update()
    {
        if(isFiring)
        {
            ContinuousFire();
        }
    }

    //! Temp implememntation until beam class is finished
    protected override void Fire()
    {
        isFiring = true;
        lineRenderer.enabled = true;
    }

    private void ContinuousFire()
    {
        
        Vector3 direction = GetFireDirection();

        if(Physics.Raycast(fireLocationTransform.position, direction, out RaycastHit destHit))
        {
            lineRenderer.SetPosition(0, fireLocationTransform.position);
            lineRenderer.SetPosition(1, destHit.point);

        }
        else
        {            
            lineRenderer.SetPosition(0, fireLocationTransform.position);
            lineRenderer.SetPosition(1, direction*range);

        }

    }

    public override void StopUse()
    {
        
        isFiring = false;
        lineRenderer.enabled = false;

    }
}

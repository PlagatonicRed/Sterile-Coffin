using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;
/*
* This class defines a beam gun
*
*/
public class BeamGun : Gun
{

    [SerializeField]
    private float beamRadius = 1;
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
    protected override bool Fire()
    {
        isFiring = true;
        lineRenderer.enabled = true;
        return true;
    }
    public void FireBeam(Vector3 start, Vector3 end)
    {
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);

        RaycastHit[] hits = Physics.SphereCastAll(start, beamRadius, end-start, Vector3.Distance(start, end));
        
        foreach(RaycastHit hit in hits)
        {
            if(hit.collider.TryGetComponent(out Enemy enemy))
            {
                enemy.health.TakeDamage(damage*Time.deltaTime);
            }
        }
    }

    private void ContinuousFire()
    {
        Vector3 direction = GetFireDirection();

        Vector3 hit = direction*range;

        if(Physics.Raycast(fireLocationTransform.position, direction, out RaycastHit destHit,  Mathf.Infinity, ~(1 <<LayerMask.NameToLayer("Player"))))
        {
            hit = destHit.point;
            Debug.Log(destHit.collider.gameObject);
        }
        FireBeam(fireLocationTransform.position, hit);

    }

    public override void StopUse()
    {
        
        isFiring = false;
        lineRenderer.enabled = false;

    }
}

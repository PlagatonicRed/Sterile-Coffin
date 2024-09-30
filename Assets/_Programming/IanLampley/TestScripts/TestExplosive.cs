using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestExplosive : MonoBehaviour
{
    [SerializeField]
    private PlayerMovement playerMovement;

    
    [SerializeField]
    private float radius;

    [SerializeField]
    private float force;


    private void Start()
    {
        if(!playerMovement )
        {
            playerMovement = FindAnyObjectByType<PlayerMovement>();
        }
        Detonate();
    }

    private void Detonate()
    {
        Vector3 direction = playerMovement.transform.position-transform.position;
        float distance = direction.magnitude;
        direction = direction.normalized;
        if(distance < radius)
        {
            playerMovement.ApplyExternalForce(direction*force);
        }
        else
        {
            return;
        }
    }
}

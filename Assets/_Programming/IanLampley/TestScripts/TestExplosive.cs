using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestExplosive : MonoBehaviour
{
    [SerializeField]
    private PlayerController playerController;

    
    [SerializeField]
    private float radius;

    [SerializeField]
    private float force;


    private void Start()
    {
        if(!playerController )
        {
            playerController = FindAnyObjectByType<PlayerController>();
        }
        Detonate();
    }

    private void Detonate()
    {
        Vector3 direction = playerController.transform.position-transform.position;
        float distance = direction.magnitude;
        direction = direction.normalized;
        if(distance < radius)
        {
            playerController.ApplyExternalForce(direction*force);
        }
        else
        {
            return;
        }
    }
}

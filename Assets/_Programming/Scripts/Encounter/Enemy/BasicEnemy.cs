using System;

using UnityEngine;
using UnityEngine.AI;

public class BasicEnemy : MonoBehaviour
{
    private NavMeshAgent agent;
    
    private Transform target;

    public float detectionRange;

    private bool attacking = false;
    
    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (attacking)
        {
            agent.SetDestination(target.position);
        }
        else
        {
            return;
        }
        
    }
}
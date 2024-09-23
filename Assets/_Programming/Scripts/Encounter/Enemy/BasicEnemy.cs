using System;

using UnityEngine;
using UnityEngine.AI;

public class BasicEnemy : MonoBehaviour
{
    private enum State
    {
        Idle,
        Attacking
    }
    
    private NavMeshAgent agent;
    
    private Transform target;

    public float detectionRange;
    
    [SerializeField]
    private State currentState = State.Idle;
    
    
    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        switch (currentState)
        {
            case State.Idle:
                return;
            
            case State.Attacking:
                agent.SetDestination(target.position);
                break;
        }
    }
}
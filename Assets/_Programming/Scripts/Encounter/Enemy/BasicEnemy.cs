using System;
using System.Collections;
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
        StartCoroutine(Die());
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

    IEnumerator Die()
    {
        yield return new WaitForSeconds(5f);
        
        Destroy(gameObject);
    }
}
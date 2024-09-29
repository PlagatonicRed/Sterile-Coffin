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
    
    public Transform target;
    
    private NavMeshAgent agent;
    
    
    public EncounterEnemySpawnPoint _spawnPoint;
    
    public float detectionRange;
    
    [SerializeField]
    private State currentState = State.Idle;
    
    
    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        target = GameObject.FindGameObjectWithTag("Player").transform;
        StartCoroutine(Die());
    }

    private void Update()
    {
        switch (currentState)
        {
            case State.Idle:
                break;
            
            case State.Attacking:
                agent.SetDestination(target.position);
                break;
        }
    }
    
    private IEnumerator Die()
    {
        yield return new WaitForSeconds(5f);
        
        _spawnPoint.DecreaseEnemyCount();
        
        Destroy(gameObject);
    }
    
    
}
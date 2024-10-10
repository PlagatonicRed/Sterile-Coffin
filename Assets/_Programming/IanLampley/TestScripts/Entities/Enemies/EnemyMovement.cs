using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


public class EnemyMovement : MonoBehaviour
{

    public EncounterEnemySpawnPoint _spawnPoint;
    
    private NavMeshAgent agent;
    
    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.enabled = false;
        Invoke("EnableNavMeshAgent", .025f);
    }

    private void EnableNavMeshAgent()
    {
        agent.enabled = true;
    }

    public void MoveTowards(Transform destination)
    {
        agent.SetDestination(destination.position);
    }

    public void MoveTowards(Vector3 destination)
    {
        agent.SetDestination(destination);
    }

    public void MoveParallel(Vector3 direction)
    {

    }

    public void MovePerpendicular(Vector3 direction)
    {

    }
    
}

using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;


public class EnemyMovement : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 1;

    [SerializeField]
    private float stopDistance = 1;

    [SerializeField]
    private float acceleration = 1;    
    private NavMeshAgent agent;
    
    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.enabled = false;
        Invoke("EnableNavMeshAgent", .025f);
        Invoke(nameof(ChangeAgentValues), 0.1f);
    }

    private void ChangeAgentValues()
    {
        agent.speed = moveSpeed;
        agent.stoppingDistance = stopDistance;
        agent.acceleration = acceleration;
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

    public void MoveParallel(Transform destination)
    {
        Vector3 targetMoveDirection = destination.gameObject.GetComponent<PlayerMovement>().GetMoveDirection();
        agent.SetDestination(transform.position+targetMoveDirection);
        
    }

    public void MovePerpendicular(Transform destination)
    {
        int x = Random.Range(0,2);
        if(x == 0)
        {
            x = -1;
        }
        Vector3 seperationVector = destination.position-transform.position;
        seperationVector.y = 0;
        agent.SetDestination(transform.position + Vector3.Cross(x*Vector3.up, seperationVector));
    }
    
}

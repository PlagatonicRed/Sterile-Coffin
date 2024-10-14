using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyController : MonoBehaviour
{

    [SerializeField]
    private EnemyAttack[] Attacks;

    [SerializeField]
    private EnemyMovement movement;

    [SerializeField]
    private float attackRange = 2;

    [SerializeField]
    private float attackCooldown = 1;

    private float cooldownTimer = 0;

    private Transform player;

    private enum State {Chasing, Attacking, Fleeing, Idle}
    
    private State currentState = State.Chasing;

    // Start is called before the first frame update
    void Start()
    {
        
        if(Attacks.Length == 0)
        {
            Attacks = GetComponents<EnemyAttack>();

        }        
        if(movement == null)
        {
            if(!TryGetComponent(out movement))
            {
                Debug.LogError("There is no movement script attached to the enemy controller", this);
            }
        }
        player = FindObjectOfType<PlayerController>().transform;
    }

    // Update is called once per frame
    void Update()
    {
        if(cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }
        HandleBehavior();
    }

    void HandleBehavior()
    {
        if(player == null)
        {
            return;
        }
        switch(currentState)
        {
            case State.Chasing:
                if(Vector3.Distance(transform.position, player.position) <= attackRange)
                {
                    SwitchState(State.Attacking);
                }
                movement.MovePerpendicular(player);
                break;

            case State.Attacking:

                if(Vector3.Distance(transform.position, player.position) > attackRange)
                {
                    SwitchState(State.Chasing);
                }
                else if(cooldownTimer <= 0)
                {
                    DoAttack(0);
                }
                break;

            case State.Idle:
                DoAttack(0);
                break;
        }
    }


    private void DoAttack(int index)
    {
        Attacks[index].Attack();
        SwitchState(State.Attacking);

        cooldownTimer = attackCooldown;
    }


    private void SwitchState(State state)
    {
        currentState = state;
    }

}

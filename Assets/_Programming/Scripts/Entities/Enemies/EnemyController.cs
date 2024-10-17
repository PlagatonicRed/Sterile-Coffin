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

    [SerializeField, Range(0, 100)]
    private int agressiveness = 1;

    [SerializeField, Range(0, 100)]
    private int passiveness = 1;

    [SerializeField, Range(0, 5)]
    private float updateTime = 1; 

    [SerializeField]
    private float attackCooldown = 1;

    private float cooldownTimer = 0;

    private Transform player;

    private enum State {Chasing, Attacking, Fleeing, Idle}
    
    private State currentState = State.Chasing;

    private float movementCooldownTimer = 0;

    private int moveType;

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
        if(movementCooldownTimer > 0)
        {
            movementCooldownTimer -= Time.deltaTime;
        }
        else
        {
            movementCooldownTimer = updateTime;
            moveType = Random.Range(-passiveness, agressiveness+1);
        }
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

                if(moveType < 0)
                {
                    movement.MoveTowards(-player.position);
                }
                else if(moveType > 0)
                {
                    movement.MoveTowards(player.position);
                }
                else
                {
                    movement.MovePerpendicular(player);
                }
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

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
    private Animator animator;

    [SerializeField]
    private float attackCooldown = 1;

    private float attackCooldownTimer = 0;

    private Transform player;

    private enum State {Chasing, Attacking, Fleeing}
    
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
        foreach(EnemyAttack attack in Attacks)
        {
            attack.range = attackRange;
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
        if(attackCooldownTimer > 0)
        {
            attackCooldownTimer -= Time.deltaTime;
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
                animator.SetBool("Run", true);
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
                else if(attackCooldownTimer <= 0)
                {
                    DoAttack(0);
                }
                break;
        }
    }


    private void DoAttack(int index)
    {
        animator.SetBool("Attack", true);
        Attacks[index].Attack();
        SwitchState(State.Attacking);

        attackCooldownTimer = attackCooldown;
    }


    private void SwitchState(State state)
    {
        currentState = state;
    }

}

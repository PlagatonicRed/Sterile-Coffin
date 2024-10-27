using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyAttack : MonoBehaviour
{

    [SerializeField]
    public float damage = 1;

    [HideInInspector]
    public float range = 10;
    
    [SerializeField]
    public float duration = 1;

    [SerializeField]
    protected float attackDelay = 0;

    [SerializeField]
    public GameObject hitEffect;

    abstract public void Attack();
}

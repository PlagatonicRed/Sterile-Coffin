using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRanged : EnemyAttack
{

    [SerializeField]
    GameObject attackPrefab;

    private Transform player;
    void Start()
    {
        player = FindObjectOfType<Player>().transform;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void Attack()
    {
        throw new System.NotImplementedException();
    }

    private void SpawnAttack()
    {
        //False
    }
}

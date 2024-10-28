using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRanged : EnemyAttack
{

    [SerializeField]
    GameObject enemyProjectilePrefab;

    [SerializeField]
    private Transform fireTransform;

    [SerializeField]
    public float projectileSpeed = 1;

    private PlayerMovement player;
    void Start()
    {
        player = FindObjectOfType<PlayerMovement>();
        
    }

    // Update is called once per frame
    void Update()
    {
                Debug.DrawRay(player.transform.position, player.GetMoveDirection()*10f, Color.red, 1f);

    }

    public override void Attack()
    {
        Quaternion direction = Quaternion.LookRotation(GetFireDirection());
        GameObject projectileInstance = Instantiate(enemyProjectilePrefab, fireTransform.position, direction);
        projectileInstance.GetComponentInChildren<EnemyProjectile>().rangedAttackRef = this;
    }

    private void SpawnAttack()
    {
        //False
    }


    private Vector3 GetFireDirection()
    {

        return Camera.main.transform.position+player.GetMoveDirection()-fireTransform.position;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRanged : EnemyAttack
{

    [SerializeField]
    GameObject enemyProjectilePrefab;

    [SerializeField]
    public float projectileSpeed = 1;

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
        Quaternion direction = Quaternion.LookRotation(GetFireDirection());
        GameObject projectileInstance = Instantiate(enemyProjectilePrefab, transform.position, direction);
        projectileInstance.GetComponentInChildren<EnemyProjectile>().rangedAttackRef = this;
    }

    private void SpawnAttack()
    {
        //False
    }


    private Vector3 GetFireDirection()
    {
                // Fire A raycast from towards the camera forward vector
        if(Physics.Raycast(transform.position, player.position, out RaycastHit destHit, Mathf.Infinity))
        {
            Vector3 direction = (destHit.point - transform.position).normalized;

            Debug.Log(destHit, destHit.collider.gameObject);
            
            Debug.DrawRay(transform.position, destHit.point - transform.position, Color.red, 1f);
            return direction;
        }
        //if nothing is hit return a zero vector
        return transform.forward;
    }
}

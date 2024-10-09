using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{

    [SerializeField]
    private List<EnemyAttack> Attacks;

    [SerializeField]
    private EnemyMovement movement;

    private Transform player;

    // Start is called before the first frame update
    void Start()
    {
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
        movement.MoveTowards(player);
    }


    private void DoAttack(int index)
    {
        Attacks[index].Attack();
    }
}

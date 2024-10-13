using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
* This class defines the base enemy behavior that all enemies will share
*
*/
public class Enemy : Entity
{

    [SerializeField]
    private float moveSpeed;

    [SerializeField]
    public override void OnDeath()
    {
        FindObjectOfType<EncounterSystem>().currentEncounter.DecrementEnemy();
        Destroy(gameObject);

    }
}

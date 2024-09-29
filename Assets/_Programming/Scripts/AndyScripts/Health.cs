using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{

    [Header("Health options (max health, health regen)")]

    [Tooltip("The max health of the object")]
    public float maxHealth = 10.0f;

    [Tooltip("Regeneration rate")]
    public float regenRate = 0f;

    [Tooltip("Time to wait without taking damage before health starts regenerating")]
    public float regenWaitMax = 3f;

    public float curHealth;
    private float regenTimeWaiting = 0f;

    // Start is called before the first frame update
    void Start()
    {
        curHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (curHealth <= 0)
        {
            Destroy(this.gameObject);
        }

        if (curHealth < maxHealth)
        {
            if (regenTimeWaiting < regenWaitMax)
            {
                regenTimeWaiting += Time.deltaTime;
            }
            else
            {
                curHealth += Time.deltaTime * regenRate;
            }
        }
    }
}

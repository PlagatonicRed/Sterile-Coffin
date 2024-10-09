using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{

    [Header("Health options (max health, health regen)")]

        [SerializeField,Tooltip("The max health of the object")]
        private float maxHealth = 10.0f;

        [SerializeField,Tooltip("Regeneration rate")]
        private float regenRate = 0f;

        [SerializeField,Tooltip("Time to wait without taking damage before health starts regenerating")]
        private float regenWait = 3f;


        private float curHealth;

        private float regenTimer = 0f;

        [HideInInspector]
        public Entity entityRef;

        

    // Start is called before the first frame update
    void Start()
    {
        curHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        RegenHealth();
    }


#region Health management
    public void TakeDamage(float damage)
    {
        curHealth -= damage;
        regenTimer = regenWait;
        DeathCheck();

    }

    public void GainHealth(float health)
    {
        curHealth += health;
        curHealth = curHealth%maxHealth;
    }

    public void Die()
    {
        entityRef.OnDeath();
        Destroy(entityRef.gameObject);

    }

    private void DeathCheck()
    {
        if(curHealth < 0)
        {
            Die();
        }
    }

    private void RegenHealth()
    {
        if(regenTimer <= 0)
        {
            GainHealth(regenRate);
        }
        else
        {
            regenTimer-= Time.deltaTime;
        }
    }

#endregion

}

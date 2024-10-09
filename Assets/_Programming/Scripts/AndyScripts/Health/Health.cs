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

        [SerializeField, Tooltip("The player's health bar")]
        public HealthBar healthBar;

        private float curHealth;

        private float regenTimer = 0f;

        [HideInInspector]
        public Entity entityRef;

<<<<<<< Updated upstream:Assets/_Programming/Scripts/AndyScripts/Health.cs
        
=======
>>>>>>> Stashed changes:Assets/_Programming/Scripts/AndyScripts/Health/Health.cs

    // Start is called before the first frame update
    void Start()
    {
        curHealth = maxHealth;
        if (this.gameObject.tag == "Player")
        {
            healthBar.setMaxHealth(maxHealth);
        }
    }

    // Update is called once per frame
    void Update()
    {
        RegenHealth();
        if (this.gameObject.tag == "Player")
        {
            healthBar.setHealth(curHealth);
        }
    }


#region Health management
    public void TakeDamage(float damage)
    {
        curHealth -= damage;
        regenTimer = 0f;
        DeathCheck();

    }

    public void GainHealth(float health)
    {
        curHealth += health;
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
        if (curHealth < maxHealth)
        {
            if (regenTimer <= regenWait)
            {
                GainHealth(regenRate * Time.deltaTime);
            }
            else
            {
                regenTimer += Time.deltaTime;
            }
        }
    }

#endregion

}

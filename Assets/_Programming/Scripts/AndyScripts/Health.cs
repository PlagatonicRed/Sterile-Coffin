using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{

    [Header("Health options (max health, health regen)")]

        [SerializeField,Tooltip("The max health of the object")]
        private float maxHealth = 0.5f;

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

    // Start is called before the first frame update
    void Start()
    {
        setSliderMax();
        RefillHealth();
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
        regenTimer = 0f;

        UpdateUI();

        Animator animator = GetComponentInChildren<Animator>();
        if(animator)
        {
            animator.SetBool("Hit", true);
        }
        DeathCheck();
    }

    public void GainHealth(float health)
    {
        curHealth += health;
        Mathf.Clamp(curHealth, 0, maxHealth);
        UpdateUI();
    }

    public void GainMaxHealth()
    {
        curHealth = maxHealth;
        UpdateUI();
    }

    public void Die()
    {
        entityRef.OnDeath();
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
            if (regenTimer >= regenWait)
            {
                GainHealth(regenRate * Time.deltaTime);
            }
            else
            {
                regenTimer += Time.deltaTime;
            }
        }
        else
        {
            regenTimer = 0f;
        }
    }

    public void RefillHealth()
    {
        GainMaxHealth();
    }

    private void UpdateUI()
    {
        if (healthBar)
        {
            healthBar.GetComponent<Slider>().value = curHealth;
        }
    }

    #endregion

#region Health bar management

    void setSliderMax()
    {
        if (healthBar)
        {
            healthBar.GetComponent<Slider>().maxValue = maxHealth;
        }
    }

#endregion
}

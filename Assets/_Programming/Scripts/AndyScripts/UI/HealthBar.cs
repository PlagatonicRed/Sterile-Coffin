using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public GameObject healthBar;

    public GameObject player;

    private Slider slider;

    public void setMaxHealth(float maxHealth)
    {
        slider = healthBar.GetComponent<Slider>();
        slider.maxValue = maxHealth;
        slider.value = maxHealth;
    }

    public void setHealth(float health)
    {
        slider.value = health;
    }
}

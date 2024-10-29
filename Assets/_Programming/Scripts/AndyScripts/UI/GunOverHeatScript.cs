using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GunOverHeatScript : MonoBehaviour
{
    public GameObject heatBar;

    public List<GameObject> gunList;

    private Slider slider;

    private GameObject currentGun;

    public void Start()
    {
        currentGun = getCurrentGun();
        slider = heatBar.GetComponent<Slider>();
        slider.maxValue = 1;
        slider.value = 1;
    }

    public void Update()
    {
        currentGun = getCurrentGun();
        if (currentGun)
        {
            slider.value = 1 - currentGun.GetComponent<Gun>().getHeat();
        }
    }

    public GameObject getCurrentGun()
    {
        for (int i = 0; i < 4; i++)
        {
            if (gunList[i].activeInHierarchy)
            {
                return gunList[i];
            }
        }
        return null;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GunOverHeatScript : MonoBehaviour
{
    public GameObject heatBar;

    private Slider slider;

    private Weapon currentGun;

    [SerializeField]
    private UIShake overHeatScript;

    [SerializeField]
    protected Image fill;

    [SerializeField]
    protected Gradient fillGradient;

    [SerializeField]
    protected float barFillSpeed = 1;

    public void Start()
    {
        slider = heatBar.GetComponent<Slider>();
        slider.maxValue = 1;
        slider.value = 1;
    }

    public void Update()
    {
        Debug.Log(barFillSpeed);
        currentGun = WeaponSwap.instance.equippedWeapon;
        if (currentGun as Gun)
        {
            SetBarColor();
            slider.value = Mathf.Lerp(slider.value, (currentGun as Gun).getHeat(), Time.deltaTime * barFillSpeed);
            overHeatScript.SetShakeValue(slider.value);
        }
    }


    public virtual void SetBarColor()
    {
        fill.color = fillGradient.Evaluate(slider.value/slider.maxValue);
    }
}

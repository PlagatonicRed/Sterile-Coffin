using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponSwapUI : MonoBehaviour
{

    [SerializeField]
    private Image image;
    // Start is called before the first frame update
    void Start()
    {
        image = GetComponent<Image>();
        setCurrentWeapon();
    }

    // Update is called once per frame
    void Update()
    {
        setCurrentWeapon();
    }

    void setCurrentWeapon()
    {
        if (WeaponSwap.instance.equippedWeapon)
        {
            image.sprite = WeaponSwap.instance.equippedWeapon.GetUISprite();
        }
    }
}

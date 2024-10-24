using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponSwapUI : MonoBehaviour
{
    public GameObject player;

    private Weapon equippedWeapon;

    [Header("Images for each gun")]

    public Sprite defaultPic;

    public Sprite hitScanPic;

    public Sprite projectilePic;

    // Start is called before the first frame update
    void Start()
    {
        setCurrentWeapon();
    }

    // Update is called once per frame
    void Update()
    {
        setCurrentWeapon();
    }

    void setCurrentWeapon()
    {
        if (player)
        {
            equippedWeapon = player.GetComponent<WeaponSwap>().equippedWeapon;

            if (equippedWeapon == player.GetComponent<WeaponSwap>().weapons[0])
            {
                GetComponent<Image>().sprite = hitScanPic;
            }
            else if (equippedWeapon == player.GetComponent<WeaponSwap>().weapons[1])
            {
                GetComponent<Image>().sprite = projectilePic;
            }
            else
            {
                GetComponent<Image>().sprite = defaultPic;
            }
        }
    }
}

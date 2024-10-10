using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
* This class defines the base weapon behavior that all weapons will share
*
*/
public abstract class Weapon : MonoBehaviour
{


    [SerializeField]
    public float damage = 0;

    [SerializeField]
    public Sprite UISprite;
    public void Equip()
    {
        //! Temp logic for equipping weapon
        gameObject.SetActive(true);

        gameObject.SetActive(false);
        //Logic for equip goes here
    }

    public void Unequip()
    {
        //! Temp logic for unequipping weapon
        gameObject.SetActive(false);
        //Logic for unequip goes here
    }

    abstract public void Use();
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    [SerializeField]
    private Weapon weapon;

    private void OnTriggerEnter(Collider other) 
    {
        if(other.gameObject.CompareTag("Player"))
        {
            WeaponSwap.instance.AddWeapon(weapon);
            Destroy(gameObject);
        }
    }
}

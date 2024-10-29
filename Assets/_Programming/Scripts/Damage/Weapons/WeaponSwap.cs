using System.Collections;
using System.Collections.Generic;
using Unity.Profiling;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponSwap : MonoBehaviour
{
    [SerializeField]
    public List<Weapon> weapons;

    [HideInInspector]
    public Weapon equippedWeapon;
    private int equippedWeaponIndex;

    static public WeaponSwap instance;
    private void Awake()
    {
        if(instance == null)
        {
            instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        if(weapons.Count == 0)
        {
            GameObject gameObject = new GameObject();
            ProjectileGun instance = gameObject.AddComponent<ProjectileGun>();

            Debug.LogWarning("Zero weapons attached to weapon swap script, default projectile gun instantiated in place", this);
            weapons.Add(instance);
        }
    }

    private void Start()
    {
        if (equippedWeapon == null)
        {
            equippedWeapon = weapons[0];
        }

    }
    

    public void SwapWeapon(int index)
    {

        if(index < weapons.Count)
        {
            UnequipWeapon(equippedWeapon);

            equippedWeapon = weapons[index];

            equippedWeaponIndex = index;

            EquipWeapon(equippedWeapon);

        }


    }

    public void CycleWeaponRight()
    {
        UnequipWeapon(equippedWeapon);

        equippedWeaponIndex++;
        if(equippedWeaponIndex == weapons.Count)
        {
            equippedWeaponIndex = 0;
        }
        equippedWeapon = weapons[equippedWeaponIndex];

        EquipWeapon(equippedWeapon);
    }

    public void CycleWeaponLeft()
    {
        UnequipWeapon(equippedWeapon);

        equippedWeaponIndex--;
        if(equippedWeaponIndex < 0)
        {
            equippedWeaponIndex = weapons.Count-1;
        }
        equippedWeapon = weapons[equippedWeaponIndex];

        EquipWeapon(equippedWeapon);
    }

    private void EquipWeapon(Weapon weapon)
    {
        weapon.gameObject.SetActive(true);
        //weapon.Equip();
    }

    private void UnequipWeapon(Weapon weapon)
    {
        weapon.gameObject.SetActive(false);
        //weapon.Unequip();
    }

    public Weapon GetEquippedWeapon()
    {
        return equippedWeapon; 
    }

    public void AddWeapon(Weapon weapon)
    {
        weapons.Add(weapon);
    }
}

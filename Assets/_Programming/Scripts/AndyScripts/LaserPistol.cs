using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserPistol : MonoBehaviour
{
    [Header("The cooldown, charge, and bullet speed settings")]

    [Tooltip("The charge of the pistol (how many shots it can fire)")]
    public float pistolCharge = 6.0f;

    [Tooltip("The delay between shots")]
    public float shotDelay = 0.5f;

    [Tooltip("The time it takes for the pistol to start recharging")]
    public float startRechargeWait = 2.0f;

    [Tooltip("The rate at which the pistol recharges")]
    public float rechargeRate = 2.0f;

    [Tooltip("The laser blast object to spawn")]
    public GameObject laser;

    [Tooltip("The player camera to shoot from")]
    public GameObject firePlace;

    
    private bool onDelay = false;
    private bool hasCharge = true;

    private float chargeAmount = 6.0f;
    private float rechargeStartWaitingTime = 0.0f;
    private float delayTime = 0.0f;

    private Quaternion rotateLaser = Quaternion.Euler(90, 0, 0);


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (chargeAmount <= 0)
        {
            hasCharge = false;
        }
        else
        {
            hasCharge = true;
        }


        if (!onDelay && hasCharge)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Shoot();

                chargeAmount -= 1;
                delayTime = 0.0f;
                rechargeStartWaitingTime = 0.0f;

                onDelay = true;
            }
            else if (chargeAmount < pistolCharge)
            {
                chargeAmount += Time.deltaTime;
            }
        }
        else
        {
            if (onDelay)
            {
                delayTime += Time.deltaTime;

                if (delayTime >= shotDelay)
                {
                    onDelay = false;
                }
            }

            if (startRechargeWait > rechargeStartWaitingTime)
            {
                rechargeStartWaitingTime += Time.deltaTime;
            }
            else if (chargeAmount < pistolCharge)
            {
                chargeAmount += Time.deltaTime * rechargeRate;
            }
        }
    }

    void Shoot()
    {
        RaycastHit Hit;
        Quaternion fireR = Quaternion.LookRotation(transform.forward);

        if (Physics.Raycast(transform.position, fireR * -Vector3.forward, out Hit, Mathf.Infinity))
        {
            GameObject tempLaser = Instantiate(laser, transform.position, fireR * Quaternion.Euler(90f,0f,0f));
            tempLaser.GetComponent<LaserBlast>().hitPoint = Hit.point;
        }
    }
}

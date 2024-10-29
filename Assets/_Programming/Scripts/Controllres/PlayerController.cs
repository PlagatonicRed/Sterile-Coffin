using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    
    private PlayerInput playerInput;
    private InputAction jumpAction;
    private InputAction moveAction;
    private InputAction dashAction;
    private InputAction SwapWeaponAction;
    private InputAction CycleWeaponAction;
    private InputAction FireAction;

    [SerializeField]
    private PlayerMovement playerMovement;

    [SerializeField]
    private WeaponSwap weaponSwap;

    private CameraLean cameraLean;

    private void Awake()
    {
        if(!playerMovement )
        {
            playerMovement = FindAnyObjectByType<PlayerMovement>();
        }

        if(!weaponSwap)
        {
            weaponSwap = FindAnyObjectByType<WeaponSwap>();
        }

        if(!cameraLean)
        {
            cameraLean = FindAnyObjectByType<CameraLean>();
        }

        Cursor.lockState = CursorLockMode.Locked;
        playerInput = GetComponent<PlayerInput>();
        jumpAction = playerInput.actions["Jump"];
        moveAction = playerInput.actions["Movement"];
        dashAction = playerInput.actions["Dash"];
        SwapWeaponAction = playerInput.actions["SwapWeapons"];
        CycleWeaponAction = playerInput.actions["CycleWeapons"];
        FireAction = playerInput.actions["Fire"];

    
    }

    private void OnEnable()
    {
        CycleWeaponAction.performed += OnCycleWeapons;
        SwapWeaponAction.performed += OnSwapWeapon;
        FireAction.performed += OnFireWeapon;
        FireAction.canceled += OnStopFireWeapon;
    }

    private void OnDisable()
    {
        CycleWeaponAction.performed -= OnCycleWeapons;
        SwapWeaponAction.performed -= OnSwapWeapon;
    }

    private void Update()
    {
        ProcessMoveInput();
    }

#region Movement Inputs

    private void ProcessMoveInput()
    {
        WASD();
        Dash();
        Jump();
        Physics();
    }

    //Apply custom physics calculations to player 
    private void Physics()
    {
        playerMovement.ApplyForces();
    }
    
    private void WASD()
    {
        float moveX = moveAction.ReadValue<Vector2>().x;

        playerMovement.WASDMovement(moveX, moveAction.ReadValue<Vector2>().y);
        if(!Mathf.Approximately(moveX, 0))
        {
            cameraLean.LeanCamera(-transform.InverseTransformDirection(playerMovement.GetMoveDirection()).normalized.x);
        }
        else 
        {
            cameraLean.LeanCamera(0);
        }
    }

    private void Dash()
    {
        if(dashAction.triggered)
        {
            playerMovement.Dash(moveAction.ReadValue<Vector2>().x, moveAction.ReadValue<Vector2>().y);
        }
    }

    private void Jump()
    {
        if(jumpAction.triggered)
        {
            playerMovement.Jump();
        }    
    }

#endregion

#region Weapon Inputs

    private void OnCycleWeapons(InputAction.CallbackContext context)
    {
        if (context.control.name == "e")
        {
            weaponSwap.CycleWeaponRight();
        }   
        else if (context.control.name == "q")
        {
            weaponSwap.CycleWeaponLeft();
        }        
    }

    private void OnSwapWeapon(InputAction.CallbackContext context)
    {
        switch (context.control.name)
        {
            case "1":
                // Logic for weapon 1
                weaponSwap.SwapWeapon(0);
                break;
            case "2":
                // Logic for weapon 2
                weaponSwap.SwapWeapon(1);
                break;
            case "3":
                // Logic for weapon 3
                weaponSwap.SwapWeapon(2);
                break;   
            case "4":
                // logic for weapon 4
                weaponSwap.SwapWeapon(3);
                break;
        }
    }

    private void OnFireWeapon(InputAction.CallbackContext context)
    {
        weaponSwap.GetEquippedWeapon().Use();
    }

    private void OnStopFireWeapon(InputAction.CallbackContext context)
    {
        weaponSwap.GetEquippedWeapon().StopUse();
    }
#endregion

}

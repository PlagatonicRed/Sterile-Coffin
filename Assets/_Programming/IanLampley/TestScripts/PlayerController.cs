using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    
    private PlayerInput playerInput;
    private InputAction jumpAction;
    private InputAction moveAction;
    private InputAction dashAction;

    [SerializeField]
    private PlayerMovement playerMovement;

    private void Awake()
    {
        if(!playerMovement )
        {
            playerMovement = FindAnyObjectByType<PlayerMovement>();
        }
        Cursor.lockState = CursorLockMode.Locked;
        playerInput = GetComponent<PlayerInput>();
        jumpAction = playerInput.actions["Jump"];
        moveAction = playerInput.actions["Movement"];
        dashAction = playerInput.actions["Dash"];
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
        playerMovement.WASDMovement(moveAction.ReadValue<Vector2>().x, moveAction.ReadValue<Vector2>().y);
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

#endregion

}

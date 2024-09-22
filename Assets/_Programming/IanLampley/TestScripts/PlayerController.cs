using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    
    private PlayerInput playerInput;
    private InputAction jumpAction;
    private InputAction moveAction;

    [Header("PlayerStats")]

        [SerializeField]
        private float moveSpeed = 1;
    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        jumpAction = playerInput.actions["Jump"];
        moveAction = playerInput.actions["Movement"];
        jumpAction.ReadValue<float>();

    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GetComponent<Rigidbody>().velocity = new Vector3(moveAction.ReadValue<Vector2>().x*moveSpeed, 0, moveAction.ReadValue<Vector2>().y*moveSpeed);
    }
}

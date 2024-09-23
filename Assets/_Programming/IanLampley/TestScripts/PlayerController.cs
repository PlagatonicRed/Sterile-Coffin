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

    [Header("Player Info")]

        [SerializeField]
        private float gravityMult = 1;

        [SerializeField]
        private float mass = 1;

        [SerializeField]
        private float frictionConst = 0.8f;
    
        //contains the velocity from forces on the player
        private Vector3 velocity;

        private Vector3 moveVector;

        private float gravity = -9.81f;
        
    [Header("PlayerStats")]

        [SerializeField]
        private float moveSpeed = 1;

        [SerializeField]
        private float jumpHeight = 5;

        [SerializeField]
        private float dashPower = 5;

        [SerializeField]
        private float dashCooldown = 1;

        private float dashTimer = 0;
    [Header("Player References")]

        [SerializeField]
        private GameObject grenadePrefab;

        [SerializeField]
        private CharacterController charController;

        [SerializeField]
        private Transform groundCheck;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        playerInput = GetComponent<PlayerInput>();
        jumpAction = playerInput.actions["Jump"];
        moveAction = playerInput.actions["Movement"];
        dashAction = playerInput.actions["Dash"];
    }
    // Start is called before the first frame update
    void Start()
    {
        if(!charController)
        {
            charController = GetComponent<CharacterController>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        ApplyForces();
        TestThrowGrenade();
        Debug.Log(velocity);
    }


#region Movement

    void HandleMovement()
    {
        WASDMovement();
        Jump();
        Dash();
    }
    void WASDMovement()
    {
        
        moveVector = new Vector3(moveAction.ReadValue<Vector2>().x, 0, moveAction.ReadValue<Vector2>().y);

        moveVector = transform.TransformDirection(moveVector);

        if(moveVector.magnitude == 0)
        {
            return;
        }
        else if(Mathf.Abs(transform.TransformDirection(velocity).x) < moveSpeed && Mathf.Abs(moveVector.x) > 0)
        {
            velocity.x = moveVector.x*moveSpeed;
        }
        if(Mathf.Abs(transform.TransformDirection(velocity).z) < moveSpeed && Mathf.Abs(moveVector.z) > 0)
        {
            velocity.z = moveVector.z*moveSpeed;
        }

        //charController.Move(moveVector.normalized*Time.deltaTime*moveSpeed);
    }

    void Jump()
    {
        if(jumpAction.triggered && IsGrounded())
        {
            float jumpVelocity = Mathf.Sqrt(jumpHeight* -2f * gravity);
            velocity.y = jumpVelocity;
        }
    }

    void Dash()
    {
        if(dashAction.triggered && dashTimer <= 0)
        {
            Vector3 dashVector = new Vector3(moveAction.ReadValue<Vector2>().x, 0, moveAction.ReadValue<Vector2>().y);

            dashVector = transform.TransformDirection(dashVector);
        
            ApplyExternalForce(dashVector.normalized*dashPower);
            dashTimer = dashCooldown;
        }
        else if (dashTimer > 0)
        {
            dashTimer -= Time.deltaTime;
        }
    }

#endregion

#region Forces
    void Gravity()
    {
        // Apply gravity continuously while airborne
        if (!IsGrounded())
        {
            velocity.y += gravity * gravityMult * Time.deltaTime;
        }
        else if (velocity.y < 0)
        {
            // Reset velocity when grounded to prevent accumulation of downward force
            velocity.y = -2f;
        }
    }

    void Friction()
    {
        //TODO Need further testing to see if this causes issues
        if(IsGrounded())
        {
            float fFriction = frictionConst * gravity* gravityMult * -1;
            Vector3 direction = velocity.normalized;
            velocity -= direction * Time.deltaTime * fFriction;
        }
    }

    void ApplyForces()
    {
        Gravity();
        Friction();
        MoveChangeForce();
        charController.Move(velocity*Time.deltaTime);
    }

    public void ApplyExternalForce(Vector3 force)
    {
        // use impulse: del V = Force/mass (for instantanious force transfer)
        velocity += force/mass;

    }


    //* Probably need to rework this function later
    private void MoveChangeForce()
    {
        Vector3 horizontalV = new Vector3 (velocity.x, 0, velocity.z);
        // if the player isn't moving do nothing
        if (moveVector.magnitude == 0)
        {
            return;
        }
        // Handle how player inputs slow down the player when being acted upon by a force
        else if(horizontalV.magnitude > 1f)
        {
            Vector2 playerPlane = new Vector2(moveVector.x, moveVector.z);
            Vector2 velocityPlane = new Vector2 (velocity.x, velocity.z);
            
            float allignment = Vector2.Dot(playerPlane, velocityPlane);
            Vector2 vDif = Vector2.Dot(playerPlane, -velocityPlane) / Vector2.Dot(-velocityPlane, -velocityPlane) * -velocityPlane;

            if(allignment < 0)
            {
                velocity += new Vector3 (vDif.x, 0, vDif.y) *Time.deltaTime * moveSpeed;
            }
        }



    }
#endregion


    bool IsGrounded()
    {
        return Physics.Raycast(groundCheck.position, Vector3.down, 0.1f);
    }

    private void TestThrowGrenade()
    {
        if(Input.GetMouseButtonDown(1))
        {
            RaycastHit hit; 
            if(Physics.Raycast(GetComponentInChildren<Camera>().gameObject.transform.position, GetComponentInChildren<Camera>().gameObject.transform.forward, out hit, 100f))
            {
                Debug.DrawLine(GetComponentInChildren<Camera>().gameObject.transform.position, hit.point, Color.yellow, 2f);
                Instantiate(grenadePrefab, hit.point, Quaternion.identity);
            }          
        }
    }
}

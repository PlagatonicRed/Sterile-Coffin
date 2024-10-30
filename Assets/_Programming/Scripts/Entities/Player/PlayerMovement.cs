using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Player Info")]

        [SerializeField]
        private float gravityMult = 1;

        [SerializeField]
        private float mass = 1;

        [SerializeField]
        private float frictionConst = 0.8f;

        [SerializeField]
        private float dragCoefficient;
    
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
        private float dashTime = 0.5f;

        [SerializeField]
        private float dashCooldown = 1;

        private float dashTimer = 0;

        private float dashCooldownTimer = 0;

    [Header("Player References")]

        [SerializeField]
        private GameObject grenadePrefab;

        [SerializeField]
        private CharacterController charController;

        [SerializeField]
        private Transform groundCheck;

        [SerializeField]
        private AudioSource audioSource;

    // Start is called before the first frame update
    void Start()
    {
        if(!charController)
        {
            charController = GetComponent<CharacterController>();
        }
        if(!audioSource)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        DashCoolDown();
        HandleFootsteps();
    }

    public float getDashCooldown()
    {
        return dashCooldownTimer;
    }

#region Movement

    public void WASDMovement(float x, float z)
    {
        if(dashTime > 0)
        {
            moveVector = new Vector3(x, 0, z);

            moveVector = transform.TransformDirection(moveVector);

            moveVector = moveVector.normalized;
            
            Vector3 xMoveVector = new Vector3 (moveVector.x,0,0);
            Vector3 zMoveVector = new Vector3 (0, 0, moveVector.z);
            if(moveVector.magnitude == 0)
            {
                return;
            }
            if(velocity.z <= moveSpeed)
            {
                charController.Move(zMoveVector*Time.deltaTime*moveSpeed);

            }
            if(velocity.x <= moveSpeed)
            {
                charController.Move(xMoveVector*Time.deltaTime*moveSpeed);
            }
        }


    }

    public void Jump()
    {
        if(IsGrounded())
        {
            float jumpVelocity = Mathf.Sqrt(jumpHeight* -2f * gravity);
            velocity.y = jumpVelocity;
        }
    }

    public void Dash(float x, float z)
    {

        if(dashCooldownTimer <= 0)
        {
            PlayAudio("Dash");
            Vector3 dashVector = new Vector3(x, 0, z);

            dashVector = GetMoveDirection();
        
            velocity = dashVector.normalized*dashPower;
            dashCooldownTimer = dashCooldown;
            dashTimer = dashTime;
            velocity.y = 0;
        }

    }

    void DashCoolDown()
    {
        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
        }
        if(dashTimer > 0)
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

    Vector3 CalculateDrag()
    {
        if(velocity.magnitude < 1)
        {
            return Vector3.zero;
        }
        if(velocity.y > Mathf.Sqrt(jumpHeight* -2f * gravity)+1)
        {
            float fDrag = 0.5f * 1.225f * dragCoefficient * Mathf.Pow(velocity.magnitude,2);
            return -velocity.normalized * fDrag;
        }
        else
        {
            Vector3 horizontalV = new Vector3 (velocity.x, 0, velocity.z);

            float fDrag = 0.5f * 1.225f * dragCoefficient * Mathf.Pow(horizontalV.magnitude,2);
            return -horizontalV.normalized * fDrag;            
        }
    }

    void Drag()
    {
        ApplyExternalForce(CalculateDrag()*Time.deltaTime);
    }

    public void ApplyForces()
    {
        if(dashTimer <= 0)
        {
            Gravity();
            Friction();
            Drag();
        }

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

    public Vector3 GetMoveDirection()
    {
        if(moveVector != Vector3.zero)
        {
            return moveVector;
        }
        if(velocity != Vector3.zero)
        {
            if(IsGrounded())
            {
                return new Vector3 (velocity.x,0, velocity.z);
            }
            return velocity;
        }
        return Vector3.forward;
    }

    public Vector3 GetVelocity() {return velocity;}

    public bool IsGrounded()
    {
        return Physics.Raycast(groundCheck.position, Vector3.down, 0.3f);
    }

    // private void TestThrowGrenade()
    // {
    //     if(Input.GetMouseButtonDown(1))
    //     {
    //         RaycastHit hit; 
    //         if(Physics.Raycast(GetComponentInChildren<Camera>().gameObject.transform.position, GetComponentInChildren<Camera>().gameObject.transform.forward, out hit, 100f, ~(1 <<LayerMask.NameToLayer("Player"))))
    //         {
    //             Debug.DrawLine(GetComponentInChildren<Camera>().gameObject.transform.position, hit.point, Color.yellow, 2f);
    //             Instantiate(grenadePrefab, hit.point, Quaternion.identity);
    //         }          
    //     }
    // }

    private void PlayAudio(string sound)
    {
        if(!audioSource.enabled)
        {
            audioSource.enabled = true;
        }
        audioSource.pitch = 1;
        if(AudioManager.instance)
        {
            AudioManager.instance.PlaySound(audioSource, sound);
        }
    }

    private void HandleFootsteps()
    {
        if(charController.isGrounded && moveVector.magnitude != 0)
        {
            if(!audioSource.enabled)
            {
                audioSource.enabled = true;
            }
            
            if(audioSource.isPlaying)
            {
                return;
            }
            float x = Random.Range(1f,1.5f);
            
            audioSource.pitch = x;
            PlayAudio("Footstep_1");
        }

        else if(audioSource.clip && audioSource.clip.name == "FootSteps1")
        {
            audioSource.enabled = false;
        }


    }
}

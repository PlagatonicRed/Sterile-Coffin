using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{

    private PlayerInput playerInput;
    private InputAction lookAction;

    [SerializeField]
    private Transform playerTransform;


    [SerializeField]
    private int sensitivity = 500;
    private float xRot;
    private float yRot;

    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        lookAction = playerInput.actions["Look"];
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        float mouseX = Input.GetAxis("Mouse X") * Time.deltaTime *sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * Time.deltaTime *sensitivity;

        Debug.Log(mouseY);
        Debug.Log(mouseX);
        yRot += mouseX;
        xRot -= mouseY;
    
        xRot = Mathf.Clamp(xRot, -90f, 90f);

        playerTransform.rotation = Quaternion.Euler(0, yRot, 0);

        transform.rotation = Quaternion.Euler(xRot,yRot,0);

    }





}

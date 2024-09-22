using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{

    private PlayerInput playerInput;
    private InputAction lookAction;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        lookAction = playerInput.actions["Look"];

    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(lookAction.ReadValue<Vector2>());
        Camera.main.transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x - lookAction.ReadValue<Vector2>().y, transform.eulerAngles.y + lookAction.ReadValue<Vector2>().x, transform.rotation.eulerAngles.z);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserBlast : MonoBehaviour
{

    [Header("Laser Blast Settings")]

    [Tooltip("The speed of the laser blast")]
    public float laserSpeed = 5.0f;

    [Tooltip("The maximum time the laser will stay alive")]
    public float maxTimeAlive = 30.0f;

    private float timeAlive = 0.0f;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timeAlive > maxTimeAlive)
        {
            Destroy(this);
        }

        timeAlive += Time.deltaTime;
        transform.position += (Quaternion.Euler(90,0,0) * transform.rotation) * new Vector3(0.1f,0.1f,0.1f) * laserSpeed;
    }
}

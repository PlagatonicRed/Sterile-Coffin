using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserBlast : MonoBehaviour
{

    [Header("Laser Blast Settings")]

    [Tooltip("The speed of the laser blast")]
    public float laserSpeed = 10000f;

    [Tooltip("The maximum time the laser will stay alive")]
    public float maxTimeAlive = 10.0f;

    private float timeAlive = 0.0f;

    public Vector3 hitPoint;


    // Start is called before the first frame update
    void Start()
    {
        this.GetComponent<Rigidbody>().AddForce((hitPoint - this.transform.position).normalized * laserSpeed);
        Debug.Log(hitPoint);
    }

    // Update is called once per frame
    void Update()
    {
        if (timeAlive > maxTimeAlive)
        {
            Destroy(this.gameObject);
        }
        timeAlive += Time.deltaTime;
    }
}

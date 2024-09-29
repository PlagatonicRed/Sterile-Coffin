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

    [Tooltip("The damage the laser deals")]
    public float laserDamage = 5.0f;

    [Tooltip("The effect to play when an enemy is hit")]
    public GameObject enemyHitEffect;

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

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            collision.gameObject.GetComponent<Health>().curHealth -= laserDamage;
            GameObject enemyHitEffect_ = Instantiate(enemyHitEffect, transform.position, transform.rotation * Quaternion.Euler(0f,-180f,0f));
            Destroy(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
}

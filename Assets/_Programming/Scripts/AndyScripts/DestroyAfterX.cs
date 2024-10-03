using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyAfterX : MonoBehaviour
{
    // Start is called before the first frame update

    [Header("Settings for time to stay alive")]

    [Tooltip("The max time the object will stay alive")]
    public float timeAlive = 0.5f;

    private float curTimeAlive = 0f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timeAlive > curTimeAlive)
        {
            curTimeAlive += Time.deltaTime;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
}

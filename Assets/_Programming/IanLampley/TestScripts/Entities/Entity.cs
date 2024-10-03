using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
*   This is the base class for all things that can die
*
*/
public abstract class Entity : MonoBehaviour
{

    [SerializeField]
    public Health health;

    void Awake()
    {
        if(health == null)
        {
            GameObject gameObject = new GameObject();
            Health instance = gameObject.AddComponent<Health>();
            Debug.LogWarning("No health script passed to entity, default health instantiated", this);
            health = instance;
        }

        health.entityRef = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    abstract public void OnDeath();
}

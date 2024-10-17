using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DespawnModel : MonoBehaviour
{

    public GameObject thing;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bool state = thing.gameObject.activeSelf;
            state = !state;
            gameObject.SetActive(state);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EncounterSystem : MonoBehaviour
{
    public static EncounterSystem instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    [SerializeField]
    private Encounter[] encounters;

    [SerializeField, HideInInspector]
    private int totalEncounters = 0;

    [HideInInspector]
    public Encounter currentEncounter;

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.L))
        {
            encounters[0].StartEncounter();
        }
    }

    [HideInInspector]
    public List<GameObject> children = new();

    public void IncrementTotalEncounters()
    {
        totalEncounters++;
    }
    public void DecrementTotalEncounters()
    {
        totalEncounters--;
    }
    public int GetTotalEncounters()
    {
        return totalEncounters;
    }
}

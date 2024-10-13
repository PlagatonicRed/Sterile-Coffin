using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EncounterSystem : MonoBehaviour
{
    
    [SerializeField]
    private Encounter[] encounters;

    [SerializeField, HideInInspector]
    private int totalEncounters = 0;

    [HideInInspector]
    public Encounter currentEncounter;

    private int currentWave = 0;

    private int currentWaveEnemies = 0;

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.L))
        {
            encounters[0].StartEncounter();
        }
        if(currentEncounter)
        {
            Debug.Log("in Encounter");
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

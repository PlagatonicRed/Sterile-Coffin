using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
///* The name is temp until structure is fully implemented
/// </summary>
public class Encounter : MonoBehaviour
{
    
    [SerializeField]
    private Wave[] waves;

    [SerializeField]
    private GameObject[] barriers;

    [SerializeField]
    public Collider encounterTrigger;

    [HideInInspector]
    static Transform EnemyHolder;

    public static int currentWave = 0;

    public static int currentEncounterEnemies = 0;


    [HideInInspector]
    public List<GameObject> children = new();

    public EncounterSystem encounterSysRef;

    [SerializeField, HideInInspector]
    private int totalWaves = 0;



    private void Awake()
    {
        if(EnemyHolder == null)
        {
            EnemyHolder = new GameObject("EnemyHolder").transform;
        }

        if(encounterTrigger == null)
        {
            //Debug.LogError("This encounter has no trigger set", this);
        }

        if(encounterTrigger == null)
        {
            encounterTrigger = gameObject.AddComponent<Collider>();
            encounterTrigger.isTrigger = true;
        }
    }

    public void StartEncounter()
    {
        if(encounterSysRef.currentEncounter != null)
        {
            Debug.LogWarning("Ecounter overlap");
            return;
        }

        PlayMusic("Encounter_1");
        currentWave = 0;
        encounterSysRef.currentEncounter = this;
        int temp = 0;
        foreach(Wave wave in waves)
        {
            foreach(Wave.EnemySpawn spawn in wave.spawns)
            {
                temp++;
            }
        }

        // Activate each barrier that is associated with this encounter
        ActivateBarriers();

        currentEncounterEnemies = temp;
        waves[currentWave].SpawnWave(EnemyHolder);
    }


    public void EndEncounter()
    {
        encounterSysRef.currentEncounter = null;
        // Deactivate each barrier that is associated with this encounter
        DeactivateBarriers();
        PlayMusic("Level_1");
    }

    public void EnemyKilled()
    {
        currentEncounterEnemies--;
        LevelStats.enemiesKilled++;
        waves[currentWave].EnemyKilled();
        if(currentEncounterEnemies == 0)
        {
            EndEncounter();
        }
    }

    public void StartNextWave()
    {
        currentWave++;
        if(currentWave < totalWaves)
        {
            Debug.Log("next Wave started" + currentWave);

            waves[currentWave].SpawnWave(EnemyHolder);
        }
        else
        {
            Debug.Log("End of Encounter");
            currentWave = 0;
            EndEncounter();
        }
    }




    public void IncrementTotalWaves()
    {
        totalWaves++;
    }
    public void DecrementTotalWaves()
    {
        totalWaves--;
    }
    public int GetTotalWaves()
    {
        return totalWaves;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            StartEncounter();
            encounterTrigger.enabled = false;
        }
    }

    private void ActivateBarriers()
    {
        foreach(GameObject barrier in barriers)
        {
            barrier.SetActive(true);
        }
    }

    public void DeactivateBarriers()
    {
        foreach(GameObject barrier in barriers)
        {
            barrier.SetActive(false);
        }               
    }

    private void PlayMusic(string musicName)
    {
        if(AudioManager.instance != null)
        {
            AudioManager.instance.PlayMusic(musicName);
        }        
    }

    private void PlaySound(string soundName)
    {
        if(AudioManager.instance != null)
        {
            AudioManager.instance.PlayMusic(soundName);
        }        
    }
}

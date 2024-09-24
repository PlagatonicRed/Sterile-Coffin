using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Encounter : MonoBehaviour
{
    [Header("Wave Settings")] 
    public List<GameObject> exitBlockers;
    
    [Space] [Space] [Space]
    [Range(1, 3)]
    public int totalWaves;
    
    [Header("Wave 1 Spawn Points")]
    public List<EncounterEnemySpawnPoint> spawnPoints1;
    
    [Header("Wave 2 Spawn Points")]
    public List<EncounterEnemySpawnPoint> spawnPoints2;
    
    [Header("Wave 3 Spawn Points")]
    public List<EncounterEnemySpawnPoint> spawnPoints3;
    
    private List<EncounterEnemySpawnPoint> spawnPoints;
    
    [Space] [Space] [Space]
    public float enemySpawnDelay = .02f;
    public float timeBetweenWaves = 2f;
    
    [Space] [Space] [Space]
    public bool hasMiniBoss = false;
    public GameObject miniBossPrefab;
    public Transform miniBossSpawnPoint;
    
    [Header("Debug (don't touch)")]
    [SerializeField]
    private int currentWave = 1;
    [SerializeField]
    private int enemiesLeft;
    
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(SpawnWave(currentWave));
        }
    }

    IEnumerator SpawnWave(int waveNumber)
    {
        switch (waveNumber)
        {
            case 1:
                spawnPoints = spawnPoints1;
                enemiesLeft = 0;
                break;
            
            case 2:
                spawnPoints = spawnPoints2;
                enemiesLeft = 0;
                break;
            
            case 3:
                spawnPoints = spawnPoints3;
                enemiesLeft = 0;
                break;
        }
        
        for (int i = 0; i < spawnPoints.Count; i++)
        {
            EncounterEnemySpawnPoint eesp = spawnPoints[i];
            eesp.SpawnEnemy(waveNumber);
            if (waveNumber == 1) eesp.SetEncounter(this);
            yield return new WaitForSeconds(enemySpawnDelay);

        }
    }

    public void IncreaseEnemyCount()
    {
        enemiesLeft++;
    }
    
    public void DecreaseEnemyCount()
    {
        enemiesLeft--;

        if (enemiesLeft == 0)
        {
            currentWave++;
        }
    }

    IEnumerator NextWave()
    {
        yield return new WaitForSeconds(timeBetweenWaves);
        StartCoroutine(SpawnWave(currentWave));
    }
}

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
    
    private List<EncounterEnemySpawnPoint> _spawnPoints;
    
    [Space] [Space] [Space]
    public float enemySpawnDelay = .02f;
    public float timeBetweenWaves = 2f;
    
    [Header("Debug (don't touch)")]
    [SerializeField]
    private int currentWave = 1;
    
    [SerializeField]
    private int enemiesLeft;

    [SerializeField] 
    private Transform player;

    private void Start()
    {
        ToggleBlockers(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ToggleBlockers(true);
            StartCoroutine(SpawnWave(currentWave));
            player = other.transform;
        }
    }

    IEnumerator SpawnWave(int waveNumber)
    {
        switch (waveNumber)
        {
            case 1:
                _spawnPoints = spawnPoints1;
                enemiesLeft = 0;
                break;
            
            case 2:
                _spawnPoints = spawnPoints2;
                enemiesLeft = 0;
                break;
            
            case 3:
                _spawnPoints = spawnPoints3;
                enemiesLeft = 0;
                break;
        }
        
        for (int i = 0; i < _spawnPoints.Count; i++)
        {
            EncounterEnemySpawnPoint eesp = _spawnPoints[i];
            eesp.SpawnEnemy(waveNumber);
            eesp.SetEncounter(this);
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
            StartCoroutine(NextWave());
        }
    }

    private IEnumerator NextWave()
    {
        currentWave++;
        if (currentWave > totalWaves)
        {
            AllDone();
            yield break;
        }
        
        yield return new WaitForSeconds(timeBetweenWaves);
        
        StartCoroutine(SpawnWave(currentWave));
    }

    private void ToggleBlockers(bool state)
    {
        for (int i = 0; i < exitBlockers.Count; i++)
        {
            exitBlockers[i].SetActive(state);
        }
    }
    
    private void AllDone()
    {
        ToggleBlockers(false);
    }
}

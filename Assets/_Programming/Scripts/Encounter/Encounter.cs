using System;
using System.Collections;
using System.Collections.Generic;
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

    private IEnumerator SpawnWave(int waveNumber)
    {
        yield return new WaitForSeconds(timeBetweenWaves);
    }
}

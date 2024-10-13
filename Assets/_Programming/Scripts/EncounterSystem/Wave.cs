using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wave : MonoBehaviour
{
    [System.Serializable]
    public struct EnemySpawn
    {
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
    
        public GameObject enemyPrefab;
    }

    [SerializeField]
    public EnemySpawn[] spawns;

    [SerializeField]
    private float initialSpawnDelay = 1;

    [HideInInspector]
    public Encounter encounterRef;



    static int currentWaveEnemies = 0;

    public void SpawnWave(Transform parent)
    {
        currentWaveEnemies = 0;
        foreach (EnemySpawn spawner in spawns)
        {
            GameObject enemy = Instantiate(spawner.enemyPrefab, parent);
            {
                enemy.transform.position = spawner.position;
                enemy.transform.rotation = spawner.rotation;
                currentWaveEnemies++;
            }
        }
    }

    public void EnemyKilled()
    {
        currentWaveEnemies--;
        if(currentWaveEnemies == 0)
        {
            encounterRef.StartNextWave();
        }
    }

    

}

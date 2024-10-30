using System;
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
    private float initialSpawnDelay = 0;

    [HideInInspector]
    public Encounter encounterRef;



    static int currentWaveEnemies = 0;

    public void SpawnWaveDelay(Transform parent)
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

    private void Update()
    {
        Debug.Log(currentWaveEnemies);
    }

    public void SpawnWave(Transform parent)
    {
        InvokeLambda(() =>
        {
            SpawnWaveDelay(parent);
        }, initialSpawnDelay);
    }
    private void InvokeLambda(Action action, float delay)
    {
        StartCoroutine(InvokeWithLambdaCoroutine(action, delay));
    }

    private System.Collections.IEnumerator InvokeWithLambdaCoroutine(Action action, float delay)
    {
        yield return new WaitForSeconds(delay);
        action();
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

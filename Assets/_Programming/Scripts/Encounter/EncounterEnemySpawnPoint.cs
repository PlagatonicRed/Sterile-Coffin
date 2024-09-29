using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EncounterEnemySpawnPoint : MonoBehaviour
{
    [Header("Enemies")] 
    public GameObject wave1Enemy;
    public GameObject wave2Enemy;
    public GameObject wave3Enemy;
    

    [Header("Encounter")] 
    public Encounter encounter;
    
    public void SpawnEnemy(int number)
    {
        switch (number)
        {
            case 1:
                Spawn(wave1Enemy);
                break;
            
            case 2:
                Spawn(wave2Enemy);
                break;
            
            case 3:
                Spawn(wave3Enemy);
                break;
        }
    }

    private void Spawn(GameObject enemy)
    {
        GameObject go = Instantiate(enemy, transform.position, Quaternion.identity);
        go.GetComponent<BasicEnemy>()._spawnPoint = this;
        IncreaseEnemyCount();
    }
    
    private void IncreaseEnemyCount()
    {
        encounter.IncreaseEnemyCount();
    }

    public void DecreaseEnemyCount()
    {
        encounter.DecreaseEnemyCount();
    }
}

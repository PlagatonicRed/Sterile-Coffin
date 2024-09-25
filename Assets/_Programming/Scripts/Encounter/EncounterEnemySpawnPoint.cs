using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EncounterEnemySpawnPoint : MonoBehaviour
{
    [Header("Enemies")] 
    public GameObject wave1Enemy;
    public GameObject wave2Enemy;
    public GameObject wave3Enemy;
    

    [Header("Debug")] 
    [SerializeField] 
    private Encounter encounter;

    public void SetEncounter(Encounter enc)
    {
        encounter = enc;
    }
    
    public void SpawnEnemy(int number)
    {
        switch (number)
        {
            case 1:
                SpawnEnemy(wave1Enemy);
                break;
            
            case 2:
                SpawnEnemy(wave2Enemy);
                break;
            
            case 3:
                SpawnEnemy(wave3Enemy);
                break;
        }
    }

    private void SpawnEnemy(GameObject enemy)
    {
        GameObject go = Instantiate(enemy, transform.position, Quaternion.identity);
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

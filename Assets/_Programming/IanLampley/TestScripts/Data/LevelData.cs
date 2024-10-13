using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LevelData
{
    public int enemiesKilled;
    public string levelName;
    
    public LevelData()
    {
        enemiesKilled = LevelStats.enemiesKilled;
    }
    
}

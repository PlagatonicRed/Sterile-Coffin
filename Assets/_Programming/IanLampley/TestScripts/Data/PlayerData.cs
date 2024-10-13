using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerData
{
    public float[] respawnLocation;
    public float[] respawnRotation;

    public int enemiesKilled;



    public PlayerData()
    {
        Checkpoint checkpoint = CheckpointSystem.currentCheckpoint;

        enemiesKilled = LevelStats.enemiesKilled;

        respawnLocation = new float[3];
        respawnRotation = new float[4];

        respawnLocation[0] = checkpoint.spawnPoint.position.x;
        respawnLocation[1] = checkpoint.spawnPoint.position.y;
        respawnLocation[2] = checkpoint.spawnPoint.position.z;

        respawnRotation[0] = checkpoint.spawnPoint.rotation.x;
        respawnRotation[1] = checkpoint.spawnPoint.rotation.y;
        respawnRotation[2] = checkpoint.spawnPoint.rotation.z;
        respawnRotation[3] = checkpoint.spawnPoint.rotation.w;
        
    }
}

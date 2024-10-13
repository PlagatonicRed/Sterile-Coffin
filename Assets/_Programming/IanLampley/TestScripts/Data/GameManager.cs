using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameManager
{
    
    public static void SavePlayer()
    {
        SaveSystem.SavePlayer();
    }

    public static void LoadPlayer(Player player)
    {
        player.GetComponent<CharacterController>().enabled = false;

        PlayerData data = SaveSystem.LoadPlayer();
        player.transform.position = new Vector3(data.respawnLocation[0], data.respawnLocation[1], data.respawnLocation[2]);
        player.transform.rotation = new Quaternion(data.respawnRotation[0],data.respawnRotation[1],data.respawnRotation[2],data.respawnRotation[3]);

        player.health.RefillHealth();
        player.GetComponent<CharacterController>().enabled = true;
        
        // revert enemies killed
        LevelStats.enemiesKilled = data.enemiesKilled;
    }
}

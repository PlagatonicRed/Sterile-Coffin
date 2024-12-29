using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameManager
{
    
    public static void SavePlayer()
    {
        SaveSystem.SavePlayer();
    }

    public static void LoadPlayer(Player player)
    {
        PlayerData data = SaveSystem.LoadPlayer();
        player.GetComponent<CharacterController>().enabled = false;


        player.transform.position = new Vector3(data.respawnLocation[0], data.respawnLocation[1], data.respawnLocation[2]);
        player.transform.rotation = new Quaternion(data.respawnRotation[0],data.respawnRotation[1],data.respawnRotation[2],data.respawnRotation[3]);

        Debug.Log(player.transform.position);
        player.health.RefillHealth();
        player.GetComponent<CharacterController>().enabled = true;
        
        // revert enemies killed
        LevelStats.enemiesKilled = data.enemiesKilled;
    }
    
    public static void LoadLevel()
    {
        PlayerData data = SaveSystem.LoadPlayer();
        Scene scene = SceneManager.GetActiveScene();
        if(scene.name != data.levelName)
        {
            SceneManager.LoadScene(data.levelName);
            AudioManager.instance.PlayMusic("Level_1");
        }
    }
}

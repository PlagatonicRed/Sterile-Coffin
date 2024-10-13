using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class CheckpointSystem
{

    [HideInInspector]
    public static Checkpoint currentCheckpoint;


    public static void UpdateCheckpoint(Checkpoint checkpoint)
    {
        currentCheckpoint = checkpoint;
        GameManager.SavePlayer();
    }

    
}

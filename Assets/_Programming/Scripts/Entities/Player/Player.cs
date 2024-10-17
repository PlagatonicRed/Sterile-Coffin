using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
* This class defines the player
* 
* Inherits from Entity
*/
public class Player : Entity
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    }

    public override void OnDeath()
    {
        foreach(Enemy enemy in FindObjectsOfType<Enemy>())
        {
            Destroy(enemy.gameObject);
        }
        if(FindObjectOfType<EncounterSystem>().currentEncounter != null)
        {
            Encounter currentEncounter = FindObjectOfType<EncounterSystem>().currentEncounter;
            currentEncounter.DeactivateBarriers();
            currentEncounter.encounterTrigger.enabled = true;
            FindObjectOfType<EncounterSystem>().currentEncounter = null;

        }
        
        if(AudioManager.instance != null)
        {
            AudioManager.instance.PlayMusic("Level_1");
        }    

        GameManager.LoadPlayer(this);

    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelLoad : MonoBehaviour
{

    [Tooltip("Enter scene name")]
    public string levelName;

    private Button button;

    public void LoadLevelByName()
    {
        SceneManager.LoadScene(levelName);
        if(levelName == "MainMenu")
        {
            AudioManager.instance.PlayMusic("Menu_Music");
        }
        else
        {
            AudioManager.instance.PlayMusic("Level_1");
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        //button = GetComponent<Button>();
    }

    // Update is called once per frame
    void Update()
    {
        //button.onClick.AddListener(() => loadLevelByName());
    }
}

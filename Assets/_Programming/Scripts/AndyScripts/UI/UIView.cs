using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIView : MonoBehaviour
{
    [Tooltip("Main menu to pull up")]
    public GameObject mainMenu;

    [Tooltip("In game UI")]
    public GameObject inGameUI;

    public bool inMenu = false;

    // Start is called before the first frame update
    void Start()
    {
        mainMenu.SetActive(false);
        inGameUI.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!inMenu)
            {
                Time.timeScale = 0;
                mainMenu.SetActive(true);
                inGameUI.SetActive(false);
                inMenu = true;
            }
            else
            {
                Time.timeScale = 1;
                mainMenu.SetActive(false);
                inGameUI.SetActive(true);
                inMenu = false;
            }
        }
    }
}

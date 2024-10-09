using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIView : MonoBehaviour
{
    [Tooltip("Main menu to pull up")]
    public GameObject mainMenu;

    private bool inMenu = false;

    // Start is called before the first frame update
    void Start()
    {
        mainMenu.SetActive(false);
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
                inMenu = true;
            }
            else
            {
                Time.timeScale = 1;
                mainMenu.SetActive(false);
                inMenu = false;
            }
        }
    }
}

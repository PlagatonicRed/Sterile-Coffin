using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIView : MonoBehaviour
{
    [Tooltip("Main menu to pull up")]
    public GameObject mainMenu;

    [Tooltip("In game UI")]
    public GameObject inGameUI;

    [Tooltip("Back button")]
    public Button backButton;

    public bool inMenu = false;

    public GameObject settingsPage;

    public GameObject pausePage;


    // Start is called before the first frame update
    void Start()
    {
        mainMenu.SetActive(false);
        inGameUI.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (!inMenu)
            {
                Time.timeScale = 0;
                mainMenu.SetActive(true);
                inGameUI.SetActive(false);
                inMenu = true;
                Cursor.lockState = CursorLockMode.Confined;
            }
            else
            {
                Resume();
            }
        }

        backButton.onClick.AddListener(() => Resume());
    }

    void setDefault()
    {
        settingsPage.SetActive(false);
        pausePage.SetActive(true);

        mainMenu.SetActive(false);
        inGameUI.SetActive(true);
        inMenu = false;

        Cursor.lockState = CursorLockMode.Locked;
    }
    void Resume()
    {
        Time.timeScale = 1;

        setDefault();
    }
}

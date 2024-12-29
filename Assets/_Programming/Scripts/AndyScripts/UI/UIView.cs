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

    [Tooltip("Intro text UI")]
    public GameObject introText;

    [Tooltip("Back button")]
    public Button backButton;

    public bool inMenu = false;

    public GameObject settingsPage;

    public GameObject pausePage;


    // Start is called before the first frame update
    void Start()
    {
        if(introText)
        {
            introText.SetActive(true);
            inGameUI.SetActive(false);

        }
        else
        {
            inGameUI.SetActive(true);
        }
        if (TryGetComponent<LoadContinueSave>(out LoadContinueSave check))
        {
            if(check.loadSave)
            {
                Debug.Log("Coninuted");
                inGameUI.SetActive(true);
            }

        }
        mainMenu.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        if (introText)
        {
            if (introText.activeInHierarchy)
            {
                if (introText.GetComponent<IntroTextScript>().getStage() == 2 && Input.GetKeyDown(KeyCode.Space))
                {
                    introText.SetActive(false);
                    setDefault();
                }
            }
        }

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

        if (introText)
        {
            if (introText.activeInHierarchy)
            {
                settingsPage.SetActive(false);
                pausePage.SetActive(true);

                mainMenu.SetActive(false);
                inMenu = false;
                Cursor.lockState = CursorLockMode.Locked;
            }
            else
            {
                setDefault();
            }
        }
        else
        {
            setDefault();
        }
    }
}

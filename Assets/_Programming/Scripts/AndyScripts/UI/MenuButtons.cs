using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuButtons : MonoBehaviour
{

    [Tooltip("The screen this button is on")]
    public GameObject currentScreen;

    [Tooltip("The button that clicking does an action")]
    private Button button;

    [Tooltip("The screen to open")]
    public GameObject openScreen;

    void openNewScreen()
    {
        openScreen.SetActive(true);
        currentScreen.SetActive(false);
    }

    // Start is called before the first frame update
    void Start()
    {
        button = GetComponent<Button>();
        openScreen.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        button.onClick.AddListener(()=> openNewScreen());
        if(Time.timeScale == 0)
        {
            Time.timeScale = 1;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuButtons : MonoBehaviour
{
    [Tooltip("The button that clicking does an action")]
    public Button button;

    [Tooltip("The screen to open")]
    public GameObject openScreen;

    void openNewScreen()
    {
        openScreen.SetActive(true);
        this.gameObject.SetActive(false);
    }

    // Start is called before the first frame update
    void Start()
    {
        openScreen.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        button.onClick.AddListener(()=> openNewScreen());
    }
}

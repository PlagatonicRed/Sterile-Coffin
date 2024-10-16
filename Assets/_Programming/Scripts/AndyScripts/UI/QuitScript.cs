using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuitScript : MonoBehaviour
{

    private Button button;

    public void ExitGame()
    {
        Debug.Log("Quit Pressed");
        Application.Quit();
        UnityEditor.EditorApplication.isPlaying = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        //button = GetComponent<Button>();
    }

    // Update is called once per frame
    void Update()
    {
        //button.onClick.AddListener(() => ExitGame());
    }
}

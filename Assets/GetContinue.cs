using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GetContinue : MonoBehaviour
{
    private LoadContinueSave loadContinueSave;

    private Button button;

    private void Start()
    {
        button = GetComponent<Button>();
        loadContinueSave = FindObjectOfType<LoadContinueSave>();

        button.onClick.AddListener(() => loadContinueSave.SetContinueActive());
    }
}

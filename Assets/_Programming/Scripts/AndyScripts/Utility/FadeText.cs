using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FadeText : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI prompt;

    [SerializeField]
    private float fadeTime = 1;

    private bool fade = false;

    private void Start()
    {
        if(!prompt)
        {
            prompt = GetComponent<TextMeshProUGUI>();
        }
        else 
        {
            Debug.LogError("FadeText cannot find TextMeshPro object");
        }
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F))
        {
            fade = true;
        }

        if(fade)
        {
            Color temp = prompt.color;
            if(temp.a - Time.deltaTime/fadeTime <= 0)
            {
                Destroy(gameObject);
            }
            temp.a -= Time.deltaTime/fadeTime;
            prompt.color = temp;
        }
        else
        {
            Color temp = prompt.color;
            if(temp.a + Time.deltaTime/fadeTime >= 1)
            {
                return;
            }
            temp.a += Time.deltaTime;
            prompt.color = temp;
        }
    }
}

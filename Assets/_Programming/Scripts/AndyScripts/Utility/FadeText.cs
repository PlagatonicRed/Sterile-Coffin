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

    public void setFade()
    {
        fade = true;
    }

    public bool getFade()
    {
        return fade;
    }

    private void Start()
    {
        if(!prompt)
        {
            prompt = GetComponent<TextMeshProUGUI>();
        }
        else 
        {
            Debug.LogWarning("FadeText cannot find TextMeshPro object", this);
            Destroy(this);
        }
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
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
    }
}

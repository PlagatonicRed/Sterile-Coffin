using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroTextScript : MonoBehaviour
{

    [Tooltip("Intro text 1")]
    public GameObject introText1;

    [Tooltip("Intro text 2")]
    public GameObject introText2;

    [Tooltip("Intro text 3")]
    public GameObject introText3;

    [Tooltip("Continue prompt")]
    public GameObject continuePrompt;

    private int stage = 0;

    private float timeWaiting = 0.0f;

    private float timeToWait = 0.5f;

    private List<GameObject> texts;

    public int getStage()
    {
        return stage;
    }

    // Start is called before the first frame update
    void Start()
    {
        introText1.SetActive(false);
        introText2.SetActive(false);
        introText3.SetActive(false);
        continuePrompt.SetActive(false);
    }

    void Awake()
    {
        if (TryGetComponent<LoadContinueSave>(out LoadContinueSave check))
        {
            if(check.loadSave)
            {
                Destroy(gameObject);

            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (stage == 0)
        {
            if (introText1.activeInHierarchy)
            {
                if (timeWaiting >= timeToWait)
                {
                    continuePrompt.SetActive(true);
                }
                else
                {
                    timeWaiting += Time.deltaTime;
                }

                if (Input.GetKeyDown(KeyCode.Space))
                {
                    stage += 1;
                    timeWaiting = 0f;
                    continuePrompt.SetActive(false);
                }
            }
            else
            {
                introText1.SetActive(true);
            }
        }
        else if (stage == 1)
        {
            if (introText2.activeInHierarchy)
            {
                if (timeWaiting >= timeToWait)
                {
                    continuePrompt.SetActive(true);
                }
                else
                {
                    timeWaiting += Time.deltaTime;
                }

                if (Input.GetKeyDown(KeyCode.Space))
                {
                    stage = 2;
                    timeWaiting = 0f;
                    continuePrompt.SetActive(false);
                }
            }
            else
            {
                introText2.SetActive(true);
            }
        }
        else if (stage == 2)
        {
            if (introText3.activeInHierarchy)
            {
                if (timeWaiting >= timeToWait)
                {
                    continuePrompt.SetActive(true);
                }
                else
                {
                    timeWaiting += Time.deltaTime;
                }

                if (Input.GetKeyDown(KeyCode.Space))
                {
                    stage = 3;
                    timeWaiting = 0f;
                    continuePrompt.SetActive(false);
                }
            }
            else
            {
                introText3.SetActive(true);
            }
        }

    }
}

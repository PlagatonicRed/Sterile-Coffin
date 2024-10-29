using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DashBarScript : MonoBehaviour
{
    public GameObject dashBar;

    public GameObject player;

    private Slider slider;

    // Start is called before the first frame update
    void Start()
    {
        slider = dashBar.GetComponent<Slider>();
        slider.maxValue = 1;
        slider.value = 1;
    }

    // Update is called once per frame
    void Update()
    {
        slider.value = 1 - player.GetComponent<PlayerMovement>().getDashCooldown();
    }
}

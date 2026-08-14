using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LaserWarningSystem : MonoBehaviour
{
    public GameObject LaserWarningText;
    public bool LaserTracking;

    // Start is called before the first frame update
    void Start()
    {
        LaserWarningText = GameObject.Find("LaserWarning");
        LaserTracking = false;
        LaserWarningText.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (LaserTracking == true)
        {
            LaserWarningText.SetActive(true);
        }
        if(LaserTracking == false)
        {
            LaserWarningText.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "LaserRF")
        {
            LaserTracking = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "LaserRF")
        {
            LaserTracking = false;
        }
    }
}

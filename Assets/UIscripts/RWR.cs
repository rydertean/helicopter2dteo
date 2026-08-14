using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RWR : MonoBehaviour
{
    public GameObject RadarWarningText;
    public bool MissileWithin;
    // Start is called before the first frame update
    void Start()
    {
        RadarWarningText = GameObject.Find("RadarWarning");
        MissileWithin = false;
        RadarWarningText.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (MissileWithin == true)
        {
            RadarWarningText.SetActive(true);
        }
        if(MissileWithin == false)
        {
            RadarWarningText.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "ESAM")
        {
            MissileWithin = true;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "ESAM")
        {
            MissileWithin = false;
        }
    }
}

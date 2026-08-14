using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class healthtext : MonoBehaviour
{
    public Text text;
    public GameObject helicopter;
    private HelicopterFunctions HelicopterFunctions;
    // Start is called before the first frame update
    void Start()
    {
        helicopter = GameObject.Find("DAH-42Z");
        HelicopterFunctions = helicopter.GetComponent<HelicopterFunctions>(); 
    }

    // Update is called once per frame
    void Update()
    {
        if(HelicopterFunctions.Health > 1)
        {
            text.text = "DURABILITY: " + HelicopterFunctions.Health;
        }
    }
}

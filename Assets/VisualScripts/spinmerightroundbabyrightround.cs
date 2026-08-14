using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spinmerightroundbabyrightround : MonoBehaviour
{

    public float rotationSpeed = 50f;

    public GameObject Helicopter;
    private HelicopterFunctions HelicopterFunctions;


    // Start is called before the first frame update
    void Start()
    {
        Helicopter = GameObject.Find("DAH-42Z");
        HelicopterFunctions = Helicopter.GetComponent<HelicopterFunctions>();
    }

    // Update is called once per frame
    void Update()
    {
        if(HelicopterFunctions.GameActive == true)
        {
            transform.Rotate(eulers: Vector3.forward*rotationSpeed*Time.deltaTime);
        }
    }
}

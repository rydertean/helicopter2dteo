using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    public float rotationSpeed;
    public float moveSpeed;
    private Vector2 moveDirection;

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
            moveSpeed = 25;
            rotationSpeed = 200;
                ProcessInputs();
            if (Input.GetKey("q")) {
                transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
            }
            if (Input.GetKey("e")) {
                transform.Rotate(Vector3.back * rotationSpeed * Time.deltaTime);
            }
        }
    }

    void ProcessInputs()
    {
        if(HelicopterFunctions.GameActive == true)
        {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        moveDirection = new Vector2(moveX, moveY).normalized;            
        }

    }
}

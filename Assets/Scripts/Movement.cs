using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Movement : MonoBehaviour
{
    public float moveSpeed;

    public Rigidbody2D rb;

    private Vector2 moveDirection;
    public float rotationSpeed;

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
        if(HelicopterFunctions.GameActive == false)
        {
            moveSpeed = 0;
            rotationSpeed = 0;
        }
    }

    void FixedUpdate()
    {
//        if(HelicopterFunctions.GameActive == true)
//        {
            Move();
//        }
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

    void Move()
    {
        rb.velocity = new Vector2(moveDirection.x * moveSpeed, moveDirection.y * moveSpeed);
    }
}

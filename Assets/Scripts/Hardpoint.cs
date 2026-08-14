using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hardpoint : MonoBehaviour
{
    public GameObject HP;

    // Start is called before the first frame update
    void Start()
    {
        Instantiate(HP, transform.position, transform.rotation, transform.parent);
    }

    // Update is called once per frame
    void Update()
    {

    }
    // repp test
}

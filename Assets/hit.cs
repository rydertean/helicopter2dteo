using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hit : MonoBehaviour
{
    public float amountoftimeshit;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Projectile")
        {
            print("test");
            amountoftimeshit += 1;
        }
    }
    private void OnParticleCollision(GameObject other)
    {
        if(other.gameObject.tag == "explosion")
        {
            print("kaboom rico, kaboom");
            amountoftimeshit += 1;
        }
    }
}

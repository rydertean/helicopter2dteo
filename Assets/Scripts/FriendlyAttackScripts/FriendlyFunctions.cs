using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriendlyFunctions : MonoBehaviour
{
    public float Health;
    public bool wall = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Health <= 0)
        {
            Destroy(gameObject);
        }   
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "ESAM")
        {
            Health -= 300f;
        }
        if (collision.gameObject.tag == "EBullet")
        {
            Health --;
        }
        if(collision.gameObject.tag == "LASER")
        {
            Health -= 25f;
        }
        if (collision.gameObject.tag == "SABOT")
        {
            Health -= 500;
        }
        if (collision.gameObject.tag == "FLAK")
        {
            Health -= 10f;
        }
        if(collision.gameObject.tag == "406")
        {
            Health -= 10000f;
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "beam")
        {
            Health -= 0.5f;
        }
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "beam")
        {
            Health -= 0.5f;
        }
    }
        private void OnTriggerEnter2D(Collider2D other)
    {
        if(wall == true)
        {
            if (other.gameObject.tag == "ESAM")
            {
                Health -= 300f;
            }
            if (other.gameObject.tag == "EBullet")
            {
                Health --;
            }
            if(other.gameObject.tag == "LASER")
            {
                Health -= 25f;
            }
            if (other.gameObject.tag == "SABOT")
            {
                Health -= 500;
            }
            if (other.gameObject.tag == "FLAK")
            {
                Health -= 10f;
            }
            if(other.gameObject.tag == "406")
            {
                Health -= 10000f;
            }            
        }

    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRadarFunctions : MonoBehaviour
{
    private EnemyBaseFunctions EnemyBaseFunctions;
    public GameObject EnemyBase;
    public float Health;
    // Start is called before the first frame update
    void Start()
    {
        EnemyBase = GameObject.Find("EnemyBase");
        EnemyBaseFunctions = EnemyBase.GetComponent<EnemyBaseFunctions>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Health <= 0)
        {
            Destroy(gameObject);
            EnemyBaseFunctions.RadarCount -= 1f;
            EnemyBaseFunctions.EnemyDetectionLevel += 10f;
        }
        if(EnemyBaseFunctions.EnemyDetectionLevel <= 0)
        {
            EnemyBaseFunctions.EnemyDetectionLevel = 0;
        }
    }

    public void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            EnemyBaseFunctions.EnemyDetectionLevel += 1f;
        }
    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            EnemyBaseFunctions.EnemyDetectionLevel -= 0.1f;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "ARM99")
        {
            Health -= 500f;
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.tag == "AG22")
        {
            Health -= 2000f;
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.tag == "AAM100")
        {
            Health -= 250f;
            Destroy(collision.gameObject);
        }
        if(collision.gameObject.tag == "AG21")
        {
            Health -= 500;
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.tag == "127mm HEAT Rocket")
        {
            Health -= 200f;
            Destroy(collision.gameObject);
        }
        if(collision.gameObject.tag == "HVAP")
        {
            Health -= 10f;
            Destroy(collision.gameObject);
        }
        if(collision.gameObject.tag == "APDS")
        {
            Health -= 20f;
        }
    }
}

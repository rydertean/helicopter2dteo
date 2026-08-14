using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundMissileFunctions : MonoBehaviour
{
    public Transform Enemy;

    public float speed = 20f;
    public float turnRate = 1f;
    public float MissileBurnTime;
    public float MissileTime;
    public float MissileTime2;
    public float SpeedLose;
    public float MissileHealth = 20f;

    public bool MissileLock = false;
    
    public GameObject Explosion;

    private Rigidbody2D rb;

    public GameObject Helicopter;
    private HelicopterFunctions HelicopterFunctions;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        MissileLock = false;
//        Enemy = GameObject.FindGameObjectWithTag("EnemyG").transform;

        Helicopter = GameObject.Find("DAH-42Z");
        HelicopterFunctions = Helicopter.GetComponent<HelicopterFunctions>();
    }

    // Update is called once per frame
    void Update()
    {
            if(HelicopterFunctions.GameActive == true)
        {
        if(MissileLock == false)
        {
            transform.position += transform.up * 1;
        }
        MissileBurnTime += Time.deltaTime;
        if (MissileBurnTime > MissileTime2)
        {
            speed -= SpeedLose;
        }
        if (MissileBurnTime > MissileTime)
        {
            Destroy(gameObject);
            Enemy = GameObject.FindGameObjectWithTag("Player").transform;
        }
        if(MissileHealth < 1)
        {
            Destroy(gameObject);
            Enemy = GameObject.FindGameObjectWithTag("Player").transform;
        }
        }
    }

    void FixedUpdate()
    {
        if(HelicopterFunctions.GameActive == true)
        {
        if(MissileLock == true)
        {
            Vector2 direction = (Vector2)Enemy.position - rb.position;

            direction.Normalize();

            float rotateAmount = Vector3.Cross(direction, transform.up).z;

            rb.angularVelocity = -rotateAmount * turnRate;

            rb.velocity = transform.up * speed;            
        }
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Projectile")
        {
            Destroy(gameObject);
            Instantiate(Explosion, transform.position, transform.rotation);
        }
        if (collision.gameObject.tag == "EnemyG")
        {
            Instantiate(Explosion, transform.position, transform.rotation);
            Enemy = GameObject.FindGameObjectWithTag("Player").transform;
            MissileHealth -= 10f;
        }
        if (collision.gameObject.tag == "Enemy")
        {
            Instantiate(Explosion, transform.position, transform.rotation);
            Enemy = GameObject.FindGameObjectWithTag("Player").transform;
            MissileHealth -= 10f;
        }
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "EnemyG")
        {
//            Enemy = GameObject.FindGameObjectWithTag("EnemyG").transform;
            Enemy = other.gameObject.transform;
            MissileLock = true;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "EnemyG")
        {
            MissileLock = false;
        }
    }
    private void OnParticleCollision(GameObject other)
    {
        if(other.gameObject.tag == "explosion")
        {
            Destroy(gameObject);
        }
    }
}

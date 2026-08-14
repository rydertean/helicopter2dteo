using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMissileFunctions : MonoBehaviour
{

    public Transform Enemy;

    public float speed = 20f;
    public float turnRate = 1f;
    public float MissileBurnTime;
    public float MissileTime;
    public float MissileTime2;
    public float SpeedLose;

    private Rigidbody2D rb;

    public GameObject Explosion;

    public GameObject Helicopter;
    private HelicopterFunctions HelicopterFunctions;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Enemy = GameObject.FindGameObjectWithTag("Player").transform;

        Helicopter = GameObject.Find("DAH-42Z");
        HelicopterFunctions = Helicopter.GetComponent<HelicopterFunctions>();
    }

    // Update is called once per frame
    void Update()
    {
        if(HelicopterFunctions.GameActive == true)
        {
        MissileBurnTime += Time.deltaTime;
        if (MissileBurnTime > MissileTime2)
        {
            speed -= SpeedLose;
        }
        if (MissileBurnTime > MissileTime)
        {
            Enemy = GameObject.FindGameObjectWithTag("Player").transform;
            Instantiate(Explosion, transform.position, transform.rotation);
            Destroy(gameObject);
        }
        }
    }

    void FixedUpdate()
    {
        if(HelicopterFunctions.GameActive == true)
        {
        Vector2 direction = (Vector2)Enemy.position - rb.position;

        direction.Normalize();

        float rotateAmount = Vector3.Cross(direction, transform.up).z;

        rb.angularVelocity = -rotateAmount * turnRate;

        rb.velocity = transform.up * speed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Projectile")
        {
            Destroy(gameObject);
            Instantiate(Explosion, transform.position, transform.rotation);
        }
        if (collision.gameObject.tag == "Player")
        {
            Destroy(gameObject);
            Instantiate(Explosion, transform.position, transform.rotation);
        }
        if (collision.gameObject.tag == "friend")
        {
            Destroy(gameObject);
            Instantiate(Explosion, transform.position, transform.rotation);
        }
    }
    public void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            Enemy = other.gameObject.transform;
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            Enemy = other.gameObject.transform;
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayerJammer")
        {
            turnRate -= turnRate;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeatMissileFunctions : MonoBehaviour
{

    public Transform Enemy;

    public float speed = 20f;
    public float turnRate = 1f;
    public float MissileBurnTime;
    public float MissileTime;
    public float MissileTime2;
    public float SpeedLose;

    public GameObject Explosion;

    private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Enemy = GameObject.FindGameObjectWithTag("Enemy").transform;
    }

    // Update is called once per frame
    void Update()
    {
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
    }

    void FixedUpdate()
    {
        Vector2 direction = (Vector2)Enemy.position - rb.position;

        direction.Normalize();

        float rotateAmount = Vector3.Cross(direction, transform.up).z;

        rb.angularVelocity = -rotateAmount * turnRate;

        rb.velocity = transform.up * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Projectile")
        {
            Destroy(gameObject);
        }
    }
}

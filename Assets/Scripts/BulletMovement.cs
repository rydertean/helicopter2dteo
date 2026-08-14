using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    public float BulletSpeed;
    public float BulletLifespan;
     // Start is called before the first frame update
    void Start()
    {
        BulletSpeed = Random.Range(1, 9);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.up * BulletSpeed;
        BulletLifespan += Time.deltaTime;
        if (BulletLifespan > 0.5f)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            Destroy(gameObject);
        }
    }
}

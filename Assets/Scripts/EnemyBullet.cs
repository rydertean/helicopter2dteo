using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float BulletSpeed;
    public float BulletLifespan;
    public float BulletLifeTime = 2f;
    public GameObject Explosion;
    public bool Flak;
    public bool APSBullet;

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
        transform.position += transform.up * BulletSpeed;
        BulletLifespan += Time.deltaTime;
        if (BulletLifespan > BulletLifeTime)
        {
            Destroy(gameObject);
        }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            Destroy(gameObject);
            print("Hit");
            if(Flak == true)
            {
                Instantiate(Explosion, transform.position, transform.rotation);
            }
        }
        if(APSBullet == true && Flak == true)
        {
            if(collision.gameObject.tag == "AG22")
            {
                Instantiate(Explosion, transform.position, transform.rotation);
            }
            if(collision.gameObject.tag == "AG21")
            {
                Instantiate(Explosion, transform.position, transform.rotation);
            }
        }
        if(collision.gameObject.tag == "friend")
        {
            Destroy(gameObject);
            print("Hit");
            if(Flak == true)
            {
                Instantiate(Explosion, transform.position, transform.rotation);
            }
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriendBullet : MonoBehaviour 
{
    public float BulletSpeed;
    public float BulletLifespan;
    public float BulletLifeTime = 2f;
    public GameObject Explosion;
    public bool Flak;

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
        if(collision.gameObject.tag == "EnemyG")
        {
            Destroy(gameObject);
            print("Hit");
            if(Flak == true)
            {
                Instantiate(Explosion, transform.position, transform.rotation);
            }
        }
        if(collision.gameObject.tag == "Enemy")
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

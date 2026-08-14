using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketFunctions : MonoBehaviour
{
    public float RocketSpeed;
    public float RocketFuse;

    public GameObject Explosion;

    // Start is called before the first frame update
    void Start()
    {
        RocketSpeed = Random.Range(1, 1.5f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.up * RocketSpeed;
        RocketFuse += Time.deltaTime;
        if (RocketFuse > 1.5f)
        {
            RocketSpeed -= 0.005f;
        }
        if (RocketFuse > 3)
        {
            Instantiate(Explosion, transform.position, transform.rotation);
            Destroy(gameObject);
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            Instantiate(Explosion, transform.position, transform.rotation);
        }
        if(collision.gameObject.tag == "EnemyG")
        {
            Instantiate(Explosion, transform.position, transform.rotation);
        }
    }
}

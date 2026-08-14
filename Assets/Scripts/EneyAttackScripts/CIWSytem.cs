using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CIWSytem : MonoBehaviour
{
    public GameObject Bullet;
    public float Ammo;
    public Transform Tango;
    public bool EnemyLock;
    public float TimeToFire;

    public Transform Shoot;

    public GameObject Helicopter;
    private HelicopterFunctions HelicopterFunctions;
    // Start is called before the first frame update
    void Start()
    {
        Tango = GameObject.FindGameObjectWithTag("Player").transform;

        EnemyLock = false;

        Helicopter = GameObject.Find("DAH-42Z");
        HelicopterFunctions = Helicopter.GetComponent<HelicopterFunctions>();
    }

    // Update is called once per frame
    void Update()
    {
        if(HelicopterFunctions.GameActive == true)
        {
        if (EnemyLock == true)
        {
            Vector2 direction = Tango.position - transform.position;
            transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);
            if(Ammo > 0)
            {           
                TimeToFire += Time.deltaTime;
                Instantiate(Bullet, Shoot.position, Shoot.rotation);
                Ammo--;                
            }

        }
        /* if (TimeToFire > 4f && Ammo < 1)
        {
            Instantiate(Bullet, transform.position, transform.rotation);
            Ammo--;
        } */
        }
    }

    public void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            EnemyLock = true;
            Tango = other.gameObject.transform;
        }
        if(other.gameObject.tag == "friend")
        {
            EnemyLock = true;
            Tango = other.gameObject.transform;    
        }
    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            EnemyLock = false;
            Tango = other.gameObject.transform;
        }
        if(other.gameObject.tag == "friend")
        {
            EnemyLock = false;
            Tango = other.gameObject.transform;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class APSEnemyShip : MonoBehaviour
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
//        Tango = GameObject.FindGameObjectWithTag("AG22").transform;
        EnemyLock = false;

        Helicopter = GameObject.Find("DAH-42Z");
        HelicopterFunctions = Helicopter.GetComponent<HelicopterFunctions>();
    }

    // Update is called once per frame
    void Update()
    {
            if(HelicopterFunctions.GameActive == true)
        {
        if (EnemyLock == true && Ammo > 1)
        {
            Vector2 direction = Tango.position - transform.position;
            transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);
            TimeToFire += Time.deltaTime;
            Instantiate(Bullet, Shoot.position, Shoot.rotation);
            Ammo--;
        }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "AG22")
        {
            Tango = other.gameObject.transform;
            EnemyLock = true;
        }
                if(other.gameObject.tag == "AG21")
        {
            Tango = other.gameObject.transform;
            EnemyLock = true;
        }

    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "AG22")
        {
            EnemyLock = false;
        }
                if(other.gameObject.tag == "AG21")
        {
            Tango = other.gameObject.transform;
            EnemyLock = false;
        }
    }
}

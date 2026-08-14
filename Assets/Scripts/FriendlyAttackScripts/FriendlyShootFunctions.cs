using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriendlyShootFunctions : MonoBehaviour
{
    public GameObject SAM;
    public float Ammo;
    public Transform Enemies;
    public bool EnemyLock;
    public float TimeToFire;
    public float RPM;
    public float ROF;

    public Transform Shoot;

    public GameObject Helicopter;
    private HelicopterFunctions HelicopterFunctions;
    // Start is called before the first frame update
    void Start()
    {
        Enemies = GameObject.FindGameObjectWithTag("EnemyG").transform;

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
            Vector2 direction = Enemies.position - transform.position;
            transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);
            TimeToFire += Time.deltaTime;
        }
        if (TimeToFire > ROF && Ammo > 0 && EnemyLock == true)
        {
            Instantiate(SAM, Shoot.position, Shoot.rotation);
            Ammo--;
            TimeToFire -= RPM;
        }
        }
    }

    public void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.tag == "EnemyG")
        {
            EnemyLock = true;
            Enemies = other.gameObject.transform;
        }
        if (other.gameObject.tag == "Enemy")
        {
            EnemyLock = true;
            Enemies = other.gameObject.transform;
        }
    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "EnemyG")
        {
            EnemyLock = false;
            Enemies = other.gameObject.transform;
        }
        if (other.gameObject.tag == "Enemy")
        {
            EnemyLock = false;
            Enemies = other.gameObject.transform;
        }
    }
}

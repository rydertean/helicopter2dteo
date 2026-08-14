using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SAMSystem : MonoBehaviour
{
    public GameObject SAM;
    public float Missiles;
    public Transform Player;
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
//        Player = GameObject.FindGameObjectWithTag("Player").transform;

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
            Vector2 direction = Player.position - transform.position;
            transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);
            TimeToFire += Time.deltaTime;
        }
        if (TimeToFire > ROF && Missiles > 0 && EnemyLock == true)
        {
            Instantiate(SAM, Shoot.position, Shoot.rotation);
            Missiles--;
            TimeToFire -= RPM;
        }
        }
    }

    public void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            EnemyLock = true;
            Player = other.gameObject.transform;
        }
        if (other.gameObject.tag == "friend")
        {
            EnemyLock = true;
            Player = other.gameObject.transform;
        }
    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            EnemyLock = false;
            Player = other.gameObject.transform;
        }
        if (other.gameObject.tag == "friend")
        {
            EnemyLock = false;
            Player = other.gameObject.transform;
        }
    }
}

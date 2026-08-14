using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunShipAndromedaFunctions : MonoBehaviour
{
    public float Health;
    public float DeathPoints;
    public bool APCTrue;
    public bool OnDeathExplosion;
    public bool IsVehicle;
    public bool IsBase;
    public GameObject Infantry;
    public GameObject DeathSprite;
    public GameObject Explosion;
    public GameObject GameManager;
    private GamePoints GamePoints;

    //ENGINES
    public GameObject RightEngine1;
    public GameObject RightEngine2;
    public GameObject RightEngine3;
    public GameObject RightEngine4;

    public GameObject LeftEngine1;
    public GameObject LeftEngine2;
    public GameObject LeftEngine3;
    public GameObject LeftEngine4;

    // BOSS VARs
    public GameObject[] EngineCount;
    private EnemyFunctions EnemyFunctions;

    // Start is called before the first frame update
    void Start()
    {
        GameManager = GameObject.Find("GameManager");
        GamePoints = GameManager.GetComponent<GamePoints>();

        RightEngine1 = GameObject.Find("RightEngine1");
        RightEngine2 = GameObject.Find("RightEngine2");
        RightEngine3 = GameObject.Find("RightEngine3");
        RightEngine4 = GameObject.Find("RightEngine4");

        LeftEngine1 = GameObject.Find("LeftEngine1");
        LeftEngine2 = GameObject.Find("LeftEngine2");
        LeftEngine3 = GameObject.Find("LeftEngine3");
        LeftEngine4 = GameObject.Find("LeftEngine4");
    }

    // Update is called once per frame
    void Update()
    {
        if (Health < 1)
        {
            if(IsVehicle == true)
            {
                Instantiate(DeathSprite, transform.position, transform.rotation);
            }
            if(APCTrue == true)
            {
                Instantiate(Infantry, transform.position, transform.rotation, transform.parent);
            }
            if(OnDeathExplosion == true)
            {
                Instantiate(Explosion, transform.position, transform.rotation);       
            }

            GamePoints.Points += DeathPoints;
            Destroy(gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
                if (collision.gameObject.tag == "ARM99")
            {
                Health -= 375f;
                Destroy(collision.gameObject);
            }
                if (collision.gameObject.tag == "AG22")
            {
                Health -= 800f;
                Destroy(collision.gameObject);
            }
                if (collision.gameObject.tag == "AAM100")
            {
                Health -= 500f;
                Destroy(collision.gameObject);
            }
                if(collision.gameObject.tag == "AG21")
            {
                Health -= 600f;
                Destroy(collision.gameObject);
            }
                if (collision.gameObject.tag == "HEAT")
            {
                Health -= 200f;
                Destroy(collision.gameObject);
            }
                if(collision.gameObject.tag == "HVAP")
            {
                Health -= 10f;
                Destroy(collision.gameObject);
            }
                if(collision.gameObject.tag == "APDS")
            {
                Health -= 20f;
            }
                if(collision.gameObject.tag == "Tracer")
            {
                Health -= 5f;
            }
            if(collision.gameObject.tag == "7.62-ALLY")
            {
                Health --;
            }
            if(collision.gameObject.tag == "APDS-ALLY")
            {
                Health -= 500f;
            }
        if(collision.gameObject.tag == "AG-22B")
        {
            Health -= 160000f;
        }
    }
    private void OnParticleCollision(GameObject other)
    {
        if(other.gameObject.tag == "explosion")
        {
            if(IsVehicle == true)
            {
                Health -= 1f;
            }
            if(IsVehicle == false)
            {
                Health -= 10f;
            }
        if(other.gameObject.tag == "Biggest-Explosion")
        {
            Health -= 2000f;
        }
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFunctions : MonoBehaviour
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

    private bool SquadDeparted = true;


    // Start is called before the first frame update
    void Start()
    {
        GameManager = GameObject.Find("GameManager");
        GamePoints = GameManager.GetComponent<GamePoints>();
        if(APCTrue == true)
        {
            SquadDeparted = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Health < 1)
        {

            if(SquadDeparted == false)
            {
                if(APCTrue == true)
                {
                    Instantiate(Infantry, transform.position, transform.rotation, transform.parent);
                }
            }
            if(OnDeathExplosion == true)
            {
                Instantiate(Explosion, transform.position, transform.rotation);       
            }
            if(IsVehicle == true)
            {
                Instantiate(DeathSprite, transform.position, transform.rotation);
            }
            GamePoints.Points += DeathPoints;
//            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if(APCTrue == true)
        {
            if(other.gameObject.tag == "apcend")
            {
                Instantiate(Infantry, transform.position, transform.rotation, transform.parent);
                SquadDeparted = true;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "ARM99")
        {
            Health -= 500f;
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.tag == "AG22")
        {
            Health -= 2000f;
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.tag == "AAM100")
        {
            Health -= 250f;
            Destroy(collision.gameObject);
        }
        if(collision.gameObject.tag == "AG21")
        {
            Health -= 500;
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
            Health -= 500000f;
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
        }
        if(other.gameObject.tag == "Biggest-Explosion")
        {
            Health -= 2000f;
        }
    }
}

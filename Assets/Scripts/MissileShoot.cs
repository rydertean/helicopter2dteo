using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissileShoot : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject Rocket;
    
    public float RocketAmmo;
    public GameObject Helicopter;
    public WeaponSelect WeaponSelect;
    public Transform Hardpoint;
    public bool Jammed;
    private HelicopterFunctions HelicopterFunctions;

    public float MissileReload;
    public float MissileTimer;
    public float MissileSetTime;

//    public bool radarLocked;

    // Start is called before the first frame update
    void Start()
    {
        Hardpoint = transform.parent;
        Helicopter = GameObject.Find("DAH-42Z");
        WeaponSelect = Helicopter.GetComponent<WeaponSelect>(); 
        HelicopterFunctions = Helicopter.GetComponent<HelicopterFunctions>();
        MissileTimer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        MissileTimer += Time.deltaTime;
        if(MissileTimer > MissileSetTime)
        {
            MissileTimer = MissileSetTime;
        }
        if(HelicopterFunctions.GameActive == true)
        {
        if (RocketAmmo > 0 && Jammed == false && MissileTimer >= MissileReload)
        {
            if (WeaponSelect.SelectedWeapon == Hardpoint)
            {
                if(Input.GetMouseButtonDown(1))
                {
                    Instantiate(Rocket, transform.position, transform.rotation);
                    RocketAmmo--;
                    print("shot");
                    MissileTimer = 0;

                }
            }
        }
        }
        if (RocketAmmo < 1)
        {
            Destroy(gameObject);
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Jammer")
        {
            Jammed = true;
            print("lalalal");
        } else 
        {
            Jammed = false;
            print("work");
        }
/*        if(other.gameObject.tag == "Enemy")
        {
            radarLocked = true;
        }
        else
        {
            radarLocked = false;
        }*/
    }
}

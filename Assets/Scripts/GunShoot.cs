using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunShoot : MonoBehaviour
{
    public GameObject bullet;
    public GameObject tracer;
    public WeaponSelect weaponSelect;
    public GameObject muzzle;

    public float GunAmmo;
    public float AmmoType;

    public GameObject Helicopter;
    private HelicopterFunctions HelicopterFunctions;

    // Start is called before the first frame update
    void Start()
    {
        AmmoType = 1;
        Helicopter = GameObject.Find("DAH-42Z");
        HelicopterFunctions = Helicopter.GetComponent<HelicopterFunctions>();
    }

    // Update is called once per frame
    void Update()
    {
        if(HelicopterFunctions.GameActive == true)
        {
        if (GunAmmo > 0)
        {
            if (Input.GetMouseButton(0))
            {
                AmmoType = Random.Range(1, 3);
                muzzle.SetActive(true);
                if(AmmoType == 1)
                {
                Instantiate(bullet, transform.position, transform.rotation);
                }
                if(AmmoType == 2)
                {
                Instantiate(tracer, transform.position, transform.rotation);
                }
            GunAmmo--;
            }
            else
            {
                muzzle.SetActive(false);
            }

            if(GunAmmo < 1)
            {
                muzzle.SetActive(false);
            }
        }
        }
    }
}

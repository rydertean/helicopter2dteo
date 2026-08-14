using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketShoot : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject Rocket;
    public GameObject Helicopter;
    public WeaponSelect WeaponSelect;
    public Transform Hardpoint;
    public float RocketAmmo;

    private HelicopterFunctions HelicopterFunctions;

    // Start is called before the first frame update
    void Start()
    {
        Hardpoint = transform.parent;
        Helicopter = GameObject.Find("DAH-42Z");
        WeaponSelect = Helicopter.GetComponent<WeaponSelect>();
        HelicopterFunctions = Helicopter.GetComponent<HelicopterFunctions>();
    }

    // Update is called once per frame
    void Update()
    {
        if(HelicopterFunctions.GameActive == true)
        {
            if (RocketAmmo > 0)
        {
            if (WeaponSelect.SelectedWeapon == Hardpoint)
            {
                if (Input.GetKeyDown("space"))
                {
                    Instantiate(Rocket, transform.position, transform.rotation);
                    RocketAmmo--;
                }
            }

        }
        }

        if (RocketAmmo < 1)
        {
            Destroy(gameObject);
        }
    }
}

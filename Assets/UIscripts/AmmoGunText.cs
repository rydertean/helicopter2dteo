using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AmmoGunText : MonoBehaviour
{
    public Text text;
    public GameObject Gun;
    private GunShoot GunShoot;
    // Start is called before the first frame update
    void Start()
    {
        Gun = GameObject.Find("Exitpoint");
        GunShoot = Gun.GetComponent<GunShoot>(); 
    }

    // Update is called once per frame
    void Update()
    {
        if(GunShoot.GunAmmo > -1f)
        {
            text.text = "Gun: " + GunShoot.GunAmmo;
        }
        if(GunShoot.GunAmmo < 1)
        {
            text.text = "Gun: Out of Ammo";
        }
    }
}


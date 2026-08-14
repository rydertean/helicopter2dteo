using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponSelect : MonoBehaviour
{

    public Transform SelectedWeapon1;
    public Transform SelectedWeapon2;
    public Transform SelectedWeapon3;
    public Transform SelectedWeapon;
    public GameObject HardpointSprite0;
    public GameObject HardpointSprite1;
    public GameObject HardpointSprite2;
    public GameObject HardpointSprite3;

    public GameObject Helicopter;
    private HelicopterFunctions HelicopterFunctions;


    // Start is called before the first frame update
    void Start()
    {
        SelectedWeapon1 = transform.Find("HardPoint 1");
        SelectedWeapon2 = transform.Find("HardPoint 2");
        SelectedWeapon3 = transform.Find("HardPoint 3");
        HardpointSprite0 = GameObject.Find("Hardpoint0");
        HardpointSprite1 = GameObject.Find("Hardpoint1");
        HardpointSprite2 = GameObject.Find("Hardpoint2");
        HardpointSprite3 = GameObject.Find("Hardpoint3");
            HardpointSprite0.SetActive(true);
            HardpointSprite1.SetActive(false);
            HardpointSprite2.SetActive(false);
            HardpointSprite3.SetActive(false);   

        Helicopter = GameObject.Find("DAH-42Z");
        HelicopterFunctions = Helicopter.GetComponent<HelicopterFunctions>(); 
    }

    // Update is called once per frame
    void Update()
    {
        if(HelicopterFunctions.GameActive == true)
        {
                if(Input.GetKey("1"))
        {
            SelectedWeapon = SelectedWeapon1;
            HardpointSprite0.SetActive(false);
            HardpointSprite1.SetActive(true);
            HardpointSprite2.SetActive(false);
            HardpointSprite3.SetActive(false);
        }
        else if (Input.GetKey("2"))
        {
            SelectedWeapon = SelectedWeapon2;
            HardpointSprite0.SetActive(false);
            HardpointSprite1.SetActive(false);
            HardpointSprite2.SetActive(true);
            HardpointSprite3.SetActive(false);
        }
        else if (Input.GetKey("3"))
        {
            SelectedWeapon = SelectedWeapon3;
            HardpointSprite0.SetActive(false);
            HardpointSprite1.SetActive(false);
            HardpointSprite2.SetActive(false);
            HardpointSprite3.SetActive(true);
        }
        }

    }
}

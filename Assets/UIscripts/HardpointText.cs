using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HardpointText : MonoBehaviour
{
    public Text text;
    public GameObject Missile;
    private WeaponSelect WeaponSelect;

    public GameObject Helicopter;
    private HelicopterFunctions HelicopterFunctions;
    // Start is called before the first frame update
    void Start()
    {
        Missile = GameObject.Find("DAH-42Z");
        WeaponSelect = Missile.GetComponent<WeaponSelect>(); 
        Helicopter = GameObject.Find("DAH-42Z");
        HelicopterFunctions = Helicopter.GetComponent<HelicopterFunctions>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Missile == true)
        {
            text.text = "Selected:" + WeaponSelect.SelectedWeapon;
        }
    }
}

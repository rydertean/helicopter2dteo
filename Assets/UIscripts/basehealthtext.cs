using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class basehealthtext : MonoBehaviour
{
    public Text text;
    public GameObject Base;
    private FriendlyFunctions FriendlyFunctions;

    // Start is called before the first frame update
    void Start()
    {
        Base = GameObject.Find("Base");
        FriendlyFunctions = Base.GetComponent<FriendlyFunctions>();
    }

    // Update is called once per frame
    void Update()
    {
        text.text = "BASE HEALTH: " + FriendlyFunctions.Health;
    }
}

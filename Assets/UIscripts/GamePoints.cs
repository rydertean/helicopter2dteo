using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class GamePoints : MonoBehaviour
{
    public float Points;
    public float PointsRequired;

    public bool gameactive;

    public TextMeshProUGUI text;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if(Points > PointsRequired)
        {
            print("u win");
        }
        if(gameactive == true)
        {
            text.text = "Points = " + Points + "/" + PointsRequired;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;


public class GameTime : MonoBehaviour
{
    public float GTime;
    public TextMeshProUGUI text;
    private GamePoints GamePoints;
    public GameObject GameManager;
    // lose function will help with not making the time set to 30 sefconds all time time, lose function will be set to true, but once points required is achieved, lose function will be set to false
    public bool LoseFunction;

    public GameObject Helicopter;
    private HelicopterFunctions HelicopterFunctions;

    // Start is called before the first frame update
    void Start()
    {
        GamePoints = GameManager.GetComponent<GamePoints>();
        LoseFunction = true;

        Helicopter = GameObject.Find("DAH-42Z");
        HelicopterFunctions = Helicopter.GetComponent<HelicopterFunctions>(); 
    }

    // Update is called once per frame
    void Update()
    {
        if(HelicopterFunctions.GameActive == true)
        {
            GTime -= Time.deltaTime;
            text.text = "Time: " + GTime;            
        }

        if(1 >= GTime)
        {
            if(GamePoints.Points >= GamePoints.PointsRequired)
            {
                print("u won");
            }
            if(GamePoints.PointsRequired > GamePoints.Points)
            {
                print("u lost");
            }
        }
        if(GamePoints.Points >= GamePoints.PointsRequired)
        {
            if(LoseFunction == true)
            {
                GTime = 30;
            }
            LoseFunction = false;
        }
    }
}
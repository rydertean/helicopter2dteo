using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class DialougeTrigger : MonoBehaviour
{
    public TextMeshProUGUI Title;
    public TextMeshProUGUI Dialouge;

    public GameObject TitleGM;
    public GameObject DialougeGM;

    public bool Chatter;
    public bool Resuply;
    public bool tempText;
    public bool LevelFinish;
    public bool PointsVictoryCondition;

    public float TextCount;
    public float TextTimer;
    public float ResuplyAmmount;
    public float TextLimit;
    
    public string Name;
    public string LevelSelect;
    public string Text;
    public string wintext;

    public GameObject Gun;
    private GunShoot GunShoot;

    private GamePoints GamePoints;
    public GameObject GameManager;

    // Start is called before the first frame update
    void Start()
    {
        tempText = false;
        Chatter = false;
        DialougeGM.SetActive(false);
        TitleGM.SetActive(false);
        TextCount = 0f;
        Gun = GameObject.Find("Exitpoint");
        GunShoot = Gun.GetComponent<GunShoot>(); 

        GamePoints = GameManager.GetComponent<GamePoints>();
    }

    // Update is called once per frame
    void Update()
    {
        if(TextCount == 1 && Chatter == true)
        {
            Title.text = Name;
            Dialouge.text = "<<"  + Text +  ">>";
            DialougeGM.SetActive(true);
            TitleGM.SetActive(true);
            TextTimer += Time.deltaTime;
        }
        if(TextTimer >= TextLimit)
        {
        Chatter = false;
        DialougeGM.SetActive(false);
        TitleGM.SetActive(false);
        TextTimer -= 10f;
        if(tempText == true)
        {
            Destroy(gameObject);
        }
        }
        if(LevelFinish == true)
        {
            if(TextTimer >= 5)
            {
                SceneManager.LoadScene(LevelSelect);
            }
        }
    if(PointsVictoryCondition == true)
    {
        if(GamePoints.Points >= GamePoints.PointsRequired)
        {
            Title.text = Name;
            Dialouge.text = "<<"  + wintext +  ">>";
            DialougeGM.SetActive(true);
            TitleGM.SetActive(true);
            TextTimer += Time.deltaTime; 
            if(TextTimer >= 10)
            {
                SceneManager.LoadScene(LevelSelect);
            }       
        }        
    }

    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            Chatter = true;
            TextCount = 1f;
            print("trigger works");
            if(Resuply == true)
                {
                    GunShoot.GunAmmo += ResuplyAmmount;
                }
        }
    }
}

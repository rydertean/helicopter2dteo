using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HelicopterFunctions : MonoBehaviour
{
    public float Health;
    public string CurrentLevel;
    public bool IsPlayer;
    public bool GameActive;
    public bool isplayerdead;
    public GameObject PauseMenu;
    public GameObject DeathMenu;

    // Start is called before the first frame update
    void Start()
    {
        PauseMenu = GameObject.Find("PauseScreen");
        DeathMenu = GameObject.Find("DeathScreen");
        GameActive = true;
        PauseMenu.SetActive(false);
        DeathMenu.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
       if(Health < 0)
        {
/*                Destroy(gameObject);
                SceneManager.LoadScene(CurrentLevel);  */
            isplayerdead = true;              
        }
        if(Input.GetKeyDown("escape"))
        {
            if(isplayerdead == false)
            {
                if(GameActive == true)
                {
                    PauseMenu.SetActive(true);
                    GameActive = false;                
                }
                else if(GameActive == false)
                {
                    PauseMenu.SetActive(false);
                    GameActive = true;
                }                
            }

        }
        if(isplayerdead == true)
        {
            DeathMenu.SetActive(true);
            GameActive = false;
        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        /*        if (collision.gameObject.tag == "Projectile")
                {
                    SceneManager.LoadScene(0);
                    print("does wok???");
                } */
        if (collision.gameObject.layer == 12)
        {
            SceneManager.LoadScene(0);
            print("work");
        }
        if (collision.gameObject.tag == "ESAM")
        {
            Health -= 100f;
        }
        if (collision.gameObject.tag == "EBullet")
        {
            Health --;
        }
        if(collision.gameObject.tag == "EBullet1")
        {
            Health -= 25f;
        }
        if (collision.gameObject.tag == "SABOT")
        {
            Health -= 200f;
        }
        if (collision.gameObject.tag == "FLAK")
        {
            Health -= 50f;
        }
        if(collision.gameObject.tag == "406")
        {
            Health -= 10000f;
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "beam")
        {
            Health -= 0.1f;
        }
    }
}
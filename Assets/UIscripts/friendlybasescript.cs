using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class friendlybasescript : MonoBehaviour
{
    public float BaseHealth;
    public float BaseEnemyDamage;
    public float BaseEnemyGDamage;

    public Text text;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(1 >= BaseHealth)
        {
            
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Enemy")
        {
            BaseHealth -= BaseEnemyDamage;
        }
        if(other.gameObject.tag == "EnemyG")
        {
            BaseHealth -= BaseEnemyGDamage;
        }
    }
}

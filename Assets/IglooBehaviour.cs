using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IglooBehaviour : MonoBehaviour
{

    private float health;
    private float lastAttacked;
    private float maxHealth;

    [SerializeField] private HealthBar healthBar;
    [SerializeField] private StatManager statManager;



    // Start is called before the first frame update
    void Start()
    {
        maxHealth = statManager.getIglooMaxHealth();
        DontDestroyOnLoad(this);
        health = maxHealth;
        healthBar.updateHealthBar(maxHealth, health);
    }

    public float getHealth()
    {
        return health;
    }

    // Update is called once per frame
    void Update()
    {
        if(SceneManager.GetActiveScene().name != "GameOver"){
            maxHealth = statManager.getIglooMaxHealth();
            if (health < maxHealth)
            {
                health += 0.05f;
                healthBar.updateHealthBar(maxHealth, health);
            }
        }
        
        
    }

    public void takeDamage(int dmg)
    {


        health -= dmg;
        healthBar.updateHealthBar(maxHealth, health);
        
        if (health <= 0)
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                transform.GetChild(i).gameObject.SetActive(false);
            }

            GetComponent<Renderer>().enabled = false;

            

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

}

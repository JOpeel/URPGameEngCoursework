using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDamage : MonoBehaviour
{
    private float maxHealth;
    private float health;
    private GameObject igloo;
    [SerializeField] private HealthBar healthBar;
    [SerializeField] private StatManager statManager;

    // Start is called before the first frame update
    void Start()
    {
        maxHealth = statManager.getPlayerMaxHealth();
        igloo = GameObject.Find("Igloo");
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        maxHealth = statManager.getPlayerMaxHealth();
        if (health < maxHealth)
        {
            health += 0.02f;
            healthBar.updateHealthBar(maxHealth, health);
        }
        
        
    }

    public float getHealth()
    {
        return health;
    }
    public void takeDamage(int dmg)
    {
        health -= dmg;

        if (health <= 0)
        {
            for (int i = 0; i < igloo.transform.childCount; i++)
            {
                igloo.transform.GetChild(i).gameObject.SetActive(false);
            }

            igloo.GetComponent<Renderer>().enabled = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}

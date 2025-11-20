using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnerBehaviour : MonoBehaviour
{
    private bool spawnerEnabled = true;
    private float spawnerCooldown = 10f;
    public GameObject enemy;
    public GameObject bossEnemy;
    [SerializeField] private List<GameObject> enemies;
    private int noOfEnemiesToSpawn;
    private int enemyNumber = 0;
    public EnemyManager enemyManager;
    public Transform spawnPoint;

    private int health;
    

    // Start is called before the first frame update
    void Start()
    {
        enemies = new List<GameObject>();
        spawnPoint = transform;
    }

    // Update is called once per frame
    void Update()
    {
        spawnerCooldown -= Time.deltaTime;

        if(spawnerEnabled && spawnerCooldown <= 0 && enemyNumber < noOfEnemiesToSpawn)
        {
            
            spawnerCooldown = 10f;
            spawnEnemy(enemyNumber);
            enemyNumber += 1;
        }
    }

    private void spawnEnemy(int i)
    {
        if (Random.Range(0, 20) == 19)
        {
            enemies.Add(Instantiate(bossEnemy, spawnPoint.position, spawnPoint.rotation));
            health = 6;
        }
        else
        {
            enemies.Add(Instantiate(enemy, spawnPoint.position, spawnPoint.rotation));
            health = 2;
        }
       
        

        enemies[i].GetComponent<EnemyBehaviour>().enabled = true;
        enemies[i].GetComponent<EnemyBehaviour>().agent.enabled = true;
        enemies[i].GetComponent<EnemyBehaviour>().health = health;


        enemies[i].SetActive(true);


        for (var p = enemies[i].transform.childCount - 1; p >= 0; p--)
        {
            if (enemies[i].transform.GetChild(p).gameObject.tag == "Snowball")
            {
                
                Object.Destroy(enemies[i].transform.GetChild(p).gameObject);
                
            }

        }

    }

    public void setNoOfEnemiesToSpawn(int number)
    {
        noOfEnemiesToSpawn = number;
        enemyNumber = 0;
        enemies.Clear();
    }

   
}

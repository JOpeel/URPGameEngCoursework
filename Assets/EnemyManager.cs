using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    private int waveNo = 1;
    public EnemyBehaviour enemyBehaviour;
    private bool waveOver;
    [SerializeField] private Round round;
    [SerializeField] private List<SpawnerBehaviour> spawners;
    private int NoOfEnemiesKilledThisRound;
    private int NoOfEnemiesSpawnedThisRound;
    private int NoOfSpawners;
    public List<GameObject> deadenemies;

    // Start is called before the first frame update
    void Start()
    {
        foreach(SpawnerBehaviour spawner in spawners)
        {
            spawner.setNoOfEnemiesToSpawn(waveNo * 2);
            NoOfSpawners += 1;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        NoOfEnemiesSpawnedThisRound = waveNo * 2 * NoOfSpawners;
        checkEnemiesDead();
        if (waveOver == true)
        {
            ResetEnemyKilled();
            waveNo += 1;
            round.setRound(waveNo);
            foreach (SpawnerBehaviour spawner in spawners)
            {
                spawner.setNoOfEnemiesToSpawn(waveNo * 2);
            }
            waveOver = false;
        }
    }

    void checkEnemiesDead()
    {
        if(NoOfEnemiesKilledThisRound == NoOfEnemiesSpawnedThisRound)
        {
            waveOver = true;
        }
    }

    public void AddEnemyKilled()
    {
        NoOfEnemiesKilledThisRound += 1;
    }

    private void ResetEnemyKilled()
    {
        NoOfEnemiesKilledThisRound = 0;
    }

    public void cleanUpDeadEnemies(GameObject deadenemy)
    {
        deadenemies.Add(deadenemy);

        if (deadenemies.Count > 100)
        {
            Object.Destroy(deadenemies[0]);
            deadenemies.RemoveAt(0);
        }
    }
}

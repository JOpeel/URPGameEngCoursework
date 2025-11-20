using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Burst;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class EnemyBehaviour : MonoBehaviour
{

    private Vector3 currentPosition;

    public NavMeshAgent agent;
    [SerializeField] NavMeshObstacle obstacle;

    public GameObject iglooTarget;
    public GameObject player;

    public IglooBehaviour igloo;
    public HandleDamage dmgHandler;

    public int debugint = 0;
        
    public float attackCooldown;
    public float attackCooldownRemaining;

    public LayerMask whatIsGround, whatIsTarget, WhatIsPlayer, whatIsBoss;

    
    bool alreadyAttacked;

    public float sightRange, attackRange;
    public bool iglooInAttackRange, playerInSightRange, playerInAttackRange, bossInSightRange;

    public int health = 2;
    
    [SerializeField] private AudioSource spatialaudio;

    private float repathCooldown;

    private bool dead = true;

    private enum whoToDmg {player, igloo};

    [SerializeField] private EnemyManager manager;


    private void Awake()
    {
        dead = false;
        
        iglooTarget = GameObject.Find("Igloo");
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.Find("Player");
        attackCooldownRemaining = attackCooldown;
    }

    private void Update()
    {
        if(attackCooldownRemaining > 0)
        {
            attackCooldownRemaining -= Time.deltaTime;
        }
        
        
        
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, WhatIsPlayer);
        bossInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsBoss);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, WhatIsPlayer);
        iglooInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsTarget);

        

        if (dead == true)
        {
            die();

        } else if (playerInAttackRange) {
            transform.LookAt(player.transform);
            if (attackCooldownRemaining <= 0f)
            {
                attackCooldownRemaining = attackCooldown;
                attackTarget(player);
            }
            

        } else if (playerInSightRange && !playerInAttackRange)
        {
            chaseTarget(player);
        }
        else if (iglooInAttackRange)
        {
            transform.LookAt(igloo.transform);

            if  (attackCooldownRemaining <= 0f) {
                attackCooldownRemaining = attackCooldown;
                attackTarget(iglooTarget);
                
            }
                

        } else if (bossInSightRange)
        {
            
            chaseTarget(Physics.OverlapSphere(transform.position, sightRange, whatIsBoss)[0].gameObject);
            bossInSightRange = false;
        }
        else if (!iglooInAttackRange)
        { chaseTarget(iglooTarget); }
        
            

    }
    private void die()
    {
        dead = true;
        if (gameObject.layer == 10)
        {
            
            gameObject.layer = 0;
        }
        if (gameObject.tag == "Boss"){
            gameObject.tag = "BigCorpse";
            
        }
        else
        {
            gameObject.tag = "Corpse";
        }
            
        
        
        spatialaudio.mute = true;
        manager.AddEnemyKilled();
        agent.enabled = false;
        currentPosition = transform.position;
        transform.Rotate(90, 0, 0);
        transform.position = currentPosition - new Vector3(0, 1f, 0);
        enabled = false;
        
        manager.cleanUpDeadEnemies(gameObject);


    }

    public bool isDead()
    {
        return dead;
    }
    private void OnCollisionEnter(Collision collision)
    {

        if(collision.gameObject.layer == 8)
        {
                   
            takeDamage(1);
            


          
        } else if (collision.gameObject.tag == "Corpse")
        {
            GameObject.Destroy(collision.gameObject);
        }

    }
    private void chaseTarget(GameObject target)
    {
        
        agent.SetDestination(target.transform.position);

        if (target.tag == "Boss")   
        {
            agent.stoppingDistance = 5;
            transform.rotation = target.transform.rotation;
        }
        else
        {
            agent.stoppingDistance = 1;
            transform.LookAt(target.transform);
        }
        

    }
    private void attackTarget(GameObject target)
    {
        
        agent.SetDestination(transform.position);
        transform.LookAt(target.transform);


        doDamage(target);
        
    }
    private void doDamage(GameObject target)
    {
        dmgHandler.takeDamage(target, 1);
    }

    public void takeDamage(int dmg)
    {
        health -= dmg;
        if(health <= 0)
        {

            dead = true;        
            
        }
        
         
    }
}

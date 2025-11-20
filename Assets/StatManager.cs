using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatManager : MonoBehaviour
{
    [SerializeField] private float playerMaxHealth;
    [SerializeField] private float iglooMaxHealth;
    [SerializeField] private float snowCollectSpeed;
    [SerializeField] private float maxSnow;
    [SerializeField] private float footstepDepth;

    [SerializeField] private LeaveFootsteps player;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public float getPlayerMaxHealth()
    {
        return playerMaxHealth;
    }

    public float getSnowCollectSpeed()
    {
        return snowCollectSpeed;
    }

    public float getIglooMaxHealth()
    {
        return iglooMaxHealth;
    }

    public float getMaxSnow()
    {
        return maxSnow;
    }

    public float getFootstepDepth()
    {
        return footstepDepth;
    }

    public void addPlayerMaxHealth() { if(player.hats > 0)
        {
            playerMaxHealth += 2;
            
        }
    }
            
    public void addSnowCollectSpeed() {
        if(player.hats > 0)
        {
            snowCollectSpeed += 1;
            
        }
     }

    public void addIglooMaxHealth() {
        if(player.hats > 0)
        {
            iglooMaxHealth += 10;
            
        }
    }
        

    public void addMaxSnow() { 
        
        if(player.hats > 0)
        {
            maxSnow += 300;
            
        }
        
    
    }


    public void addFootstepDepth() { 
        
        if(player.hats > 0)
        {

            footstepDepth += 2;
            
        }
    }


}

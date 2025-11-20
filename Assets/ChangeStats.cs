using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeStats : MonoBehaviour
{
    [SerializeField] private StatManager stats;
    [SerializeField] private LeaveFootsteps player;

    // Start is called before the first frame update
    void Start()
    {
        

        
    }

    // Update is called once per frame
    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Alpha1)) && (player.hats > 0))
        {
            stats.addPlayerMaxHealth();
            player.hats -= 1;
        }

        if ((Input.GetKeyDown(KeyCode.Alpha2)) && (player.hats > 0))
        {
            stats.addFootstepDepth();
            player.hats -= 1;
        }

        if ((Input.GetKeyDown(KeyCode.Alpha3)) && (player.hats > 0))
        {
            stats.addSnowCollectSpeed();
            player.hats -= 1;
        }

        if ((Input.GetKeyDown(KeyCode.Alpha4)) && (player.hats > 0))
        {
            stats.addIglooMaxHealth();
            player.hats -= 1;
        }

        if ((Input.GetKeyDown(KeyCode.Alpha5)) && (player.hats > 0))
        {
            stats.addMaxSnow();
            player.hats -= 1;
        }
    }
}

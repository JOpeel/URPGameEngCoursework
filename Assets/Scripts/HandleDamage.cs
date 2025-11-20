using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandleDamage : MonoBehaviour
{
    public IglooBehaviour igloo;
    public PlayerDamage player;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void takeDamage(GameObject whoToDmg, int dmg)
    {
        if (whoToDmg.name == "Player")
        {
            player.takeDamage(dmg);
        } else if(whoToDmg.name == "Igloo")
        {
            igloo.takeDamage(dmg);
        }
    }
}

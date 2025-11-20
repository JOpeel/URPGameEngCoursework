using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LeaveFootsteps : MonoBehaviour
{
    private List<GameObject> footsteps;
    public GameObject footstep;
    public Transform player;
    private Vector3 spawnpoint;
    private Vector3 transformdown;

    public int hats = 0;    

   

    private RaycastHit hitData;


    [SerializeField] private PlayerMovement movement;

    [SerializeField] private StatManager statManager;

    private float snowCollectSpeed;
    private float maxSnow;
    

    public float Snow = 0;
    

    // Update is called once per frame
    void Update()
    {
        maxSnow = statManager.getMaxSnow();
        snowCollectSpeed = statManager.getSnowCollectSpeed();
        spawnpoint = new Vector3(transform.position.x, 0.15f, transform.position.z);
        

        if (movement.getIsGrounded()) { 

            checkCorpse();

            if (movement.movementDirection != Vector3.zero)
            {
               
                footsteps.Add(Instantiate(footstep, spawnpoint, player.rotation));
                footsteps.Last().gameObject.SetActive(true);


            } else if (movement.movementDirection == Vector3.zero)
            {

                if (!checkNoSnow())
                {
                    
                    footsteps.Add(Instantiate(footstep, spawnpoint, player.rotation));
                    footsteps.Last().gameObject.SetActive(true);
                }
            }
        }
        Debug.Log(player.transform.localPosition.y);
        if (!checkNoSnow() && (movement.getIsGrounded()))
        {
            for(int i = 0; i < snowCollectSpeed; i++) {
                if (Snow < maxSnow)
                {
                    Snow += 0.5f;
                    
                }

            }
            
        }
        

        
     
    }

    private void Start()
    {
        maxSnow = statManager.getMaxSnow();
        snowCollectSpeed = statManager.getSnowCollectSpeed();
        transformdown.x = 0;
        transformdown.y = -1;
        transformdown.z = 0;

        footsteps = new List<GameObject>();


    }



    private bool checkNoSnow()
    {
        Ray ray = new Ray(transform.localPosition, -transform.up);

        


         if(Physics.Raycast(ray, out hitData)) { 
         
            if(hitData.collider.tag == "Footstep" || hitData.collider.tag == "Rock")
            {
                
                return true;
            }
            
         }

        return false;
    }

    private bool checkCorpse()
    {
        
        Ray ray = new Ray(transform.position, -transform.up);




        if (Physics.Raycast(ray, out hitData))
        {
            if (hitData.collider.tag == "Corpse")
            {
               
                Snow += 300;
                if (Snow > maxSnow)
                {
                    Snow = maxSnow;
                }
                Destroy(hitData.collider.gameObject);
                return true;
            } else if (hitData.collider.tag == "BigCorpse")
            {
                Snow += 1000;
                hats += 1;
                if(Snow > maxSnow)
                {
                    Snow = maxSnow;
                }
                Destroy(hitData.collider.gameObject);
                return true;
            }

        }

        return false;
    }


}

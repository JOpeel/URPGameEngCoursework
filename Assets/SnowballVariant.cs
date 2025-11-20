using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Snowball : MonoBehaviour
{
    private Rigidbody rb;
    private bool targetHit;
    private GameObject manager;


    private void Start()
    {

        manager = GameObject.Find("SnowballManager");
        rb = GetComponent<Rigidbody>();
        manager.GetComponent<MeltSnowballs>().addSnowball(gameObject);

    }

    private void OnCollisionEnter(Collision collision)
    {

        if (targetHit)
        {
            return;
        }
        else
        {
            if (collision.gameObject.name != "Floor")
            {
                targetHit = true;
            }

        }

        rb.isKinematic = true;

        transform.SetParent(collision.transform);
        /*if 
        collision.gameObject.GetComponent<EnemyBehaviour>().takeDamage(1);*/

    }

    public void thisDestroy()
    {
        GameObject.Destroy(this.gameObject);
    }
}

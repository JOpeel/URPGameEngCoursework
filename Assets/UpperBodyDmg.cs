using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpperBodyDmg : MonoBehaviour
{
    [SerializeField] private GameObject belongsto;
    private void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.layer == 8)
        {

            belongsto.GetComponent<EnemyBehaviour>().takeDamage(1);
           

        }

    }
}

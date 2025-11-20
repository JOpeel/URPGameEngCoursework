using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cloneEnemy : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void clone()
    {
        GameObject.Instantiate(gameObject, transform);

    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MeltSnowballs : MonoBehaviour
{
    public List<GameObject> snowballs;

    public void addSnowball(GameObject item)
    {
        snowballs.Add(item);
        if (snowballs.Count > 100)
        {
            Object.Destroy(snowballs[0]);
            snowballs.RemoveAt(0);
            //Debug.Log(snowballs.Count);
        }
    }

    


}

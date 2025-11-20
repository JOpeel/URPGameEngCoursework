using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class whatIsText : MonoBehaviour
{

    public IglooBehaviour igloobhvr;
    public GameObject igloo;
    public TMP_Text text;

    // Start is called before the first frame update
    void Start()
        
    {
        igloo = GameObject.Find("Igloo");
        igloobhvr = igloo.GetComponent<IglooBehaviour>();


        if (igloobhvr.getHealth() <= 0)
        {
            text.SetText("Your igloo was destroyed!");
        }
        else
        {
            text.SetText("Your player died!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

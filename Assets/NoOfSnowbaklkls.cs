using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NoOfSnowballs : MonoBehaviour
{

    private int numberOfSnowballs;
    public LeaveFootsteps snowScript;
    [SerializeField] private TMP_Text text;
    // Start is called before the first frame update
    void Start()
    {
        numberOfSnowballs = 0;
    }

    // Update is called once per frame
    void Update()
    {
        numberOfSnowballs = (int)(snowScript.Snow / 100);
        text.text = numberOfSnowballs.ToString();
    }
}

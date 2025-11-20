using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class footprintDepthText : MonoBehaviour
{
    [SerializeField] private StatManager statManager;
    [SerializeField] private TMP_Text text;
    // Start is called before the first frame update
    void Start()
    {
        text.text = statManager.getFootstepDepth().ToString();
    }

    // Update is called once per frame
    void Update()
    {
        text.text = statManager.getFootstepDepth().ToString();
    }
}